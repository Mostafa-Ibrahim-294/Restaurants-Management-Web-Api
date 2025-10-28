using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Features.Dishes.Dtos;
using MediatR;

namespace Application.Features.Dishes.Queries.GetDishById
{
    public record GetDishByIdQuery(Guid restaurantId, Guid dishId) : IRequest<DishDto?>;
}
