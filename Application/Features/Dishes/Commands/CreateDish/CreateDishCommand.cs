using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace Application.Features.Dishes.Commands.CreateDish
{
    public record CreateDishCommand(Guid RestaurantId,string Name, string Description, decimal Price, int? KiloCalories) : IRequest<(bool IsSuccess, Guid DishId)>;
}
