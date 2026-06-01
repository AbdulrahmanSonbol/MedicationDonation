using AutoMapper;
using Domain.Contracts;
using Domain.Entities.MedicationModule;
using Domain.Entities.OrderModule;
using Microsoft.Extensions.Configuration;
using ServiceAbstraction;
using Shared.CommonResult;
using Shared.DataTransferObject.BasketDTOs;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class PaymentService : IPaymentService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public PaymentService(IBasketRepository basketRepository,
            IUnitOfWork unitOfWork,
            IConfiguration configuration,
            IMapper mapper)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _mapper = mapper;
        }

        public async Task<Result<BasketDTO>> CreatePlatementIntentAsync(string BasketId)
        {
            var Basket = await _basketRepository.GetBasketAsync(BasketId);

            if (Basket is null)
                return Error.NotFound("Basket not found", $"Basket With Id {BasketId} not found");

            foreach (var item in Basket.Items)
            {
                var product = await _unitOfWork.GetRepository<Medicine, int>().GetByIdAsync(item.Id);
                if (product is null)
                    return Error.NotFound("Medicine not found", $"Medicine With Id {item.Id} not found");

                item.Price = product.Price;

            }

            var subtotal = Basket.Items.Sum(x => x.Quantity * x.Price);

            if (!Basket.DeliveryMethodId.HasValue) 
                return Error.NotFound("Delivery method not found", $"Delivery method for Basket With Id {BasketId} not found");

            var delivery = await _unitOfWork.GetRepository<DelivryMethod, int>().GetByIdAsync(Basket.DeliveryMethodId.Value);

            Basket.ShippingCost = delivery!.Price;

            var amount = (subtotal + delivery.Price);

            StripeConfiguration.ApiKey = _configuration["StripeOptions:SecretKey"];

            PaymentIntentService paymentIntentService = new PaymentIntentService();
            PaymentIntent paymentIntent;

            if (Basket.PaymentIntentId is null)
            {
                // Create new payment intent
                var options = new PaymentIntentCreateOptions
                {
                    Amount = (long)amount * 100,
                    Currency = "usd",
                    PaymentMethodTypes = new List<string> { "card" }
                };

                paymentIntent = await paymentIntentService.CreateAsync(options);
            }

            else
            {
                var options = new PaymentIntentUpdateOptions
                {
                    Amount = (long)amount * 100
                };

                paymentIntent = await paymentIntentService.UpdateAsync(Basket.PaymentIntentId, options);
            }

            Basket.PaymentIntentId = paymentIntent.Id;
            Basket.ClientSecret = paymentIntent.ClientSecret;

            Basket = await _basketRepository.CreateOrUpdateBasketAsync(Basket);

            return _mapper.Map<BasketDTO>(Basket);
        }
    }
}
