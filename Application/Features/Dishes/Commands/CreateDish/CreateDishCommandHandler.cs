using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Contracts.Repositories;
using AutoMapper;
using Domain.Entites;
using MediatR;

namespace Application.Features.Dishes.Commands.CreateDish
{
    internal class CreateDishCommandHandler : IRequestHandler<CreateDishCommand , (bool IsSuccess, Guid DishId)>
    {
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly IDishRepository _dishRepository;
        private readonly IMapper _mapper;
        public CreateDishCommandHandler(IRestaurantRepository restaurantRepository , IDishRepository dishRepository, IMapper mapper)
        {
            _restaurantRepository = restaurantRepository;
            _dishRepository = dishRepository;
            _mapper = mapper;
        }
        public async Task<(bool IsSuccess, Guid DishId)> Handle(CreateDishCommand request, CancellationToken cancellationToken)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(request.RestaurantId);
            if (restaurant == null)
            {
                return (false, Guid.Empty);
            }
            var dishEntity = _mapper.Map<Dish>(request);
            var id = await _dishRepository.AddAsync(dishEntity);
            return (true, id);
        }
    }
}
