using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using ServiceAbstraction;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Attributes
{
    internal class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInMin; 

        public RedisCacheAttribute(int DurationInMin = 7)
        {
            _durationInMin = DurationInMin;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Get Cache Service from DI container
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();

            // Crate Cache Key based on the request URL and Query string
            var cacheKey = CrateCacheKey(context.HttpContext.Request);

            // Check if Cached Data Exists 
            var cacheValue = await cacheService.GetAsync(cacheKey);

            // If Exists, Return Cached Data and Skip Executing of Endpoint
            if (cacheValue is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = cacheValue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };

                return; 
            }

            // If Not Exists, Execute The Endpoint and store the result in cache if 200 OK
            var ExecutedContext = await next.Invoke();
            if (ExecutedContext.Result is OkObjectResult result)
            {
                await cacheService.SetAsync(cacheKey, result.Value!, TimeSpan.FromMinutes(_durationInMin));
            }
        }

        #region Helper

        private string CrateCacheKey(HttpRequest request )
        {
            StringBuilder Key = new StringBuilder();

            Key.Append(request.Path); // Base URL - api products|

            foreach (var item in request.Query.OrderBy(X => X.Key)) 
            {
                Key.Append($"|{item.Key}-{item.Value}"); // api products|brandId-2|typeId-1

            }

            return Key.ToString();
        }

        #endregion  
    }
}
