using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Contracts.Repositories;
using MediatR;

namespace Application.Features.Dishes.Commands.DeleteAllDishes
{
    internal class DeleteAllDishesCommandHandler : IRequestHandler<DeleteAllDishesCommand, bool>
    {
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly IDishRepository _dishRepository;
        public DeleteAllDishesCommandHandler(IRestaurantRepository restaurantRepository, IDishRepository dishRepository)
        {
            _restaurantRepository = restaurantRepository;
            _dishRepository = dishRepository;
        }
        public async Task<bool> Handle(DeleteAllDishesCommand request, CancellationToken cancellationToken)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(request.RestaurantId);
            if (restaurant == null)
            {
                return false;
            }
            await _dishRepository.DeleteAll(restaurant.Dishes);
            return true;
        }
    }
}
