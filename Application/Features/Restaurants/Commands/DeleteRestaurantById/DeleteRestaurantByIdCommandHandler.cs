using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Contracts.Repositories;
using MediatR;

namespace Application.Features.Restaurants.Commands.DeleteRestaurantById
{
    internal class DeleteRestaurantByIdCommandHandler : IRequestHandler<DeleteRestaurantByIdCommand , bool>
    {
        private readonly IRestaurantRepository _restaurantRepository;
        public DeleteRestaurantByIdCommandHandler(IRestaurantRepository restaurantRepository)
        {
            _restaurantRepository = restaurantRepository;
        }
        public async Task<bool> Handle(DeleteRestaurantByIdCommand request, CancellationToken cancellationToken)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(request.Id);
            if (restaurant == null)
            {
                return false;
            }
            else
            {
               await _restaurantRepository.Delete(restaurant);
                return true;
            }

        }
    }
}
