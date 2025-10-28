using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Features.Dishes.Dtos;
using MediatR;

namespace Application.Features.Dishes.Queries.GetDishesForRestaurant
{
    public record GetDishesForRestaurantQuery(Guid RestaurantId) : IRequest<IEnumerable<DishDto>>;
}
