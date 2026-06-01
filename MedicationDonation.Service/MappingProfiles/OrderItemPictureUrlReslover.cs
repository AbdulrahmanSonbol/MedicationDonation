using AutoMapper;
using Domain.Entities.OrderModule;
using Microsoft.Extensions.Configuration;
using Shared.DataTransferObject.OrderDTOs;

namespace Service.MappingProfiles
{
    public class OrderItemPictureUrlReslover : IValueResolver<OrderItem, OrderItemDTO, string>
    {
        private readonly IConfiguration _configuration;

        public OrderItemPictureUrlReslover(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string Resolve(OrderItem source, OrderItemDTO destination, string destMember, ResolutionContext context)
        {
            if (source.Product == null || string.IsNullOrEmpty(source.Product.PictureUrl))
                return string.Empty;

            if(source.Product.PictureUrl.StartsWith("http"))
                return source.Product.PictureUrl;

            var BaseUrl = _configuration.GetSection("URLs")["ApiUrl"];

            if (string.IsNullOrEmpty(BaseUrl))
                return string.Empty;

            return $"{BaseUrl}{source.Product.PictureUrl}";


        }
    }
}