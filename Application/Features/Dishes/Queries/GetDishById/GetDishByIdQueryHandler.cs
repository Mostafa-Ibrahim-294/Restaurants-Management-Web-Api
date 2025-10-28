using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Contracts.Repositories;
using Application.Features.Dishes.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Dishes.Queries.GetDishById
{
    internal class GetDishByIdQueryHandler : IRequestHandler<GetDishByIdQuery, DishDto?>
    {
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly IMapper _mapper;
        private readonly IDishRepository _dishRepository;
        public GetDishByIdQueryHandler(IRestaurantRepository restaurantRepository, IMapper mapper, IDishRepository dishRepository)
        {
            _restaurantRepository = restaurantRepository;
            _mapper = mapper;
            _dishRepository = dishRepository;
        }
        public async Task<DishDto?> Handle(GetDishByIdQuery request, CancellationToken cancellationToken)
        {
            
            var restaurant = await _restaurantRepository.GetByIdAsync(request.restaurantId);
            if (restaurant == null)
            {
                return null;
            }
            var dish = restaurant.Dishes?.FirstOrDefault(d => d.Id == request.dishId);
            if (dish == null)
            {
                return null;
            }
            return _mapper.Map<DishDto>(dish);
        }
    }
}
