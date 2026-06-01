using AutoMapper;
using Domain.BasketModule;
using Domain.Contracts;
using Domain.Entities.MedicationModule;
using Domain.Entities.OrderModule;
using ServiceAbstraction;
using Shared.CommonResult;
using Shared.DataTransferObject.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class OrderService : IOrderService
    {
        private readonly IMapper _mapper;
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IMapper mapper,
            IBasketRepository basketRepository,
            IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<OrderToReturnDTO>> CreateOrderAsync(OrderDTO orderDTO, string Email)
        {
            var OrderAdderss = _mapper.Map<OrderAdderess>(orderDTO.Address);
            var Basket = await _basketRepository.GetBasketAsync(orderDTO.BasketId);

            if (Basket is null)
                return Error.NotFound("Basket.NotFound", $"The basket With Id {orderDTO.BasketId} is not found.");

            List<OrderItem> OrderItems = new List<OrderItem>();
            
            foreach (var item in Basket.Items)
            {
                var product = await _unitOfWork.GetRepository<Medicine, int>()
                    .GetByIdAsync(item.Id);

                if (product is null)
                    return Error.NotFound("Medicine.NotFound", $"The Medicine with id {item.Id} is not found.");

                OrderItems.Add(CreateOrderItem(item, product));

            }

            var DeliveryMethod = await _unitOfWork.GetRepository<DelivryMethod, int>()
                .GetByIdAsync(orderDTO.DelivryMethodId);

            if (DeliveryMethod is null)
                return Error.NotFound("DeliveryMethod.NotFound", $"The Delivery Method with id {orderDTO.DelivryMethodId} is not found.");

            var Subtotal = OrderItems.Sum(I => I.Price * I.Quantity);


            var Order = new Order
            {
                Adderess = OrderAdderss,
                DelivryMethod = DeliveryMethod,
                Items = OrderItems,
                SubTotal = Subtotal,
                UserEmail = Email,
            };

            await _unitOfWork.GetRepository<Order, Guid>().AddAsync(Order);

            int Result = await _unitOfWork.SaveChangeAsync();

            if (Result == 0)
                return Error.Failure("Order.Failure", "Order Can Not Be Created");

            return _mapper.Map<OrderToReturnDTO>(Order);
        }


        private static OrderItem CreateOrderItem(BasketItem item, Medicine medicine)
        {
            return new OrderItem
            {
                Product = new ProductItemOrdered
                {
                    ProductId = medicine.Id,
                    PictureUrl = medicine.PictureUrl,
                    ProductName = medicine.Name,
                },
                Price = medicine.Price,
                Quantity = item.Quantity
            };
        }
    }
}
