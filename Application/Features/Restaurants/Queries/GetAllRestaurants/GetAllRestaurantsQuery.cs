using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common;
using Application.Features.Restaurants.Dtos;
using MediatR;

namespace Application.Features.Restaurants.Queries.GetAllRestaurants
{
    public record GetAllRestaurantsQuery(string? searchFilter , int pageSize , int pageNumber , string? sortBy , SortDirection sortDirection) : IRequest<PageResult<RestaurantDto>>;
}
