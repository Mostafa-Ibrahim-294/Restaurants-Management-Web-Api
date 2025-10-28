using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Contracts.Repositories;
using Application.Features.Dishes.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Dishes.Queries.GetDishesForRestaurant
{
    internal class GetDishesForRestaurantQueryHandler : IRequestHandler<GetDishesForRestaurantQuery, IEnumerable<DishDto>>
    {
        private readonly IMapper _mapper;
        private readonly IRestaurantRepository _restaurantRepository;
        public GetDishesForRestaurantQueryHandler(IMapper mapper, IRestaurantRepository restaurantRepository)
        {
            _mapper = mapper;
            _restaurantRepository = restaurantRepository;
        }
        public async Task<IEnumerable<DishDto>> Handle(GetDishesForRestaurantQuery request, CancellationToken cancellationToken)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(request.RestaurantId);
            if (restaurant == null || restaurant.Dishes == null)
            {
                return Enumerable.Empty<DishDto>();
            }
            return _mapper.Map<IEnumerable<DishDto>>(restaurant.Dishes);
        }
    }
}
