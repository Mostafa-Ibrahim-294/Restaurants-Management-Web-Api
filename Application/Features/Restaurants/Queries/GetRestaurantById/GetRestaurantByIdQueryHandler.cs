using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Contracts.Repositories;
using Application.Features.Restaurants.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Restaurants.Queries.GetRestaurantById
{
    internal class GetRestaurantByIdQueryHandler : IRequestHandler<GetRestaurantByIdQuery , RestaurantDto?>
    {
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly IMapper _mapper;

        public GetRestaurantByIdQueryHandler(IRestaurantRepository restaurantRepository, IMapper mapper)
        {
            _restaurantRepository = restaurantRepository;
            _mapper = mapper;
        }

        public async Task<RestaurantDto?> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(request.Id);
            return _mapper.Map<RestaurantDto>(restaurant);
        }
    }
}
