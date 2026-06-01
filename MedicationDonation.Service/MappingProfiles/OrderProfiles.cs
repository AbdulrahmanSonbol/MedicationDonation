using AutoMapper;
using Domain.Entities.OrderModule;
using Shared.DataTransferObject.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.MappingProfiles
{
    public class OrderProfiles : Profile
    {
        public OrderProfiles()
        {
            CreateMap<AddressDTO, OrderAdderess>().ReverseMap();

            CreateMap<OrderItem, OrderItemDTO>()
                .ForMember(D => D.ProductName, O => O.MapFrom(src => src.Product.ProductName));
                //.ForMember(D => D.PictureUrl, O => O.MapFrom<OrderItemPictureUrlReslover>());

            CreateMap<Order, OrderToReturnDTO>()
                .ForMember(D => D.DelivryMethod, O => O.MapFrom(src => src.DelivryMethod.ShortName))
                .ForMember(D => D.OrderStatus, O => O.MapFrom(src => src.OrderStatus.ToString()))
                .ForMember(D => D.Total, O => O.MapFrom(src => src.GetTotal()));

        }
    }
}
