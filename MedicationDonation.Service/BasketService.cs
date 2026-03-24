using AutoMapper;
using Domain.Contracts;
using Domain.Entities.Enums.BasketModule;
using Service.Exceptions;
using ServiceAbstraction;
using Shared.DataTransferObject.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketService(
            IBasketRepository basketRepository,
            IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }


        public async Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO basket)
        {
            var CustomerBasket = _mapper.Map<CustomerBasket>(basket);

            var CreatedOrUpdatedBasket = await _basketRepository.CreateOrUpdateBasketAsync(CustomerBasket);

            return _mapper.Map<BasketDTO>(CreatedOrUpdatedBasket!);
        }
        
        public async Task<bool> DeleteBasketAsync(string id) => await _basketRepository.DeleteBasketAsync(id);


        public async Task<BasketDTO> GetBasketAsync(string id)
        {
            var Basket = await _basketRepository.GetBasketAsync(id);

            if (Basket is null)
                throw new BasketNotFoundException(id);

            return _mapper.Map<BasketDTO>(Basket!);
        }
    }
}
