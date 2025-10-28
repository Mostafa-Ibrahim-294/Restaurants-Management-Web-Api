using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace Application.Features.Restaurants.Commands.DeleteRestaurantById
{
    public record DeleteRestaurantByIdCommand(Guid Id) : IRequest<bool>;
}
