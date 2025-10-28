using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common;
using Application.Contracts.Repositories;
using Application.Features.Restaurants.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Restaurants.Queries.GetAllRestaurants
{
    internal class GetAllRestaurantsQueryHandler : IRequestHandler<GetAllRestaurantsQuery, PageResult<RestaurantDto>>
    {
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly IMapper _mapper;
        public GetAllRestaurantsQueryHandler(IRestaurantRepository restaurantRepository, IMapper mapper)
        {
            _restaurantRepository = restaurantRepository;
            _mapper = mapper;
        }
        public async Task<PageResult<RestaurantDto>> Handle(GetAllRestaurantsQuery request, CancellationToken cancellationToken)
        {
            var restaurantsWithTotalCount = await _restaurantRepository.GetAllMatchedRestaurants(request.searchFilter , request.pageSize , request.pageNumber , request.sortBy , request.sortDirection);
            var restaurants = _mapper.Map<List<RestaurantDto>>(restaurantsWithTotalCount.Item1);
            int totalCount = restaurantsWithTotalCount.totalCount;
            return new PageResult<RestaurantDto>(restaurants, totalCount, request.pageSize, request.pageNumber);
            
        }

    }
}
