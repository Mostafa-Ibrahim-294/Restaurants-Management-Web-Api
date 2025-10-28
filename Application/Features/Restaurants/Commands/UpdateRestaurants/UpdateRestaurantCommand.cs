using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace Application.Features.Restaurants.Commands.UpdateRestaurants
{
    public record UpdateRestaurantCommand(Guid Id, string Name, string Description, bool HasDelivery)
        : IRequest<bool>;
}
