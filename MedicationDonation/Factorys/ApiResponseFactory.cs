using Microsoft.AspNetCore.Mvc;

namespace MedicationDonationWeb.Factorys
{
    public static class ApiResponseFactory
    {
        public static IActionResult GenerateApiValidationResponse(ActionContext actionContext)
        {
            var Errors = actionContext.ModelState
                    .Where(E => E.Value.Errors.Count > 0)
                    .ToDictionary(X => X.Key, X => X.Value.Errors
                    .Select(X => X.ErrorMessage).ToArray());

            var problem = new ProblemDetails()
            {
                Title = "Validtion error.",
                Detail = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest,
                Extensions = { { "Errors", Errors } },
            };

            return new BadRequestObjectResult(problem);
        }
    }
}
