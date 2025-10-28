using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Features.Restaurants.Dtos;
using Domain.Entites;
using MediatR;

namespace Application.Features.Restaurants.Queries.GetRestaurantById
{
    public record GetRestaurantByIdQuery(Guid Id) : IRequest<RestaurantDto?>;
}
