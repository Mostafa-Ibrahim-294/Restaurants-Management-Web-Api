using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Contracts.Repositories;
using AutoMapper;
using Domain.Entites;
using MediatR;

namespace Application.Features.Restaurants.Commands.CreateRestaurants
{
    internal class CreateRestaurantCommandHandler : IRequestHandler<CreateRestaurantCommand, Guid>
    {
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly IMapper _mapper;
        public CreateRestaurantCommandHandler(IRestaurantRepository restaurantRepository , IMapper mapper)
        {
            _restaurantRepository = restaurantRepository;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
        {
            var restaurant = _mapper.Map<Restaurant>(request);
            return await _restaurantRepository.AddAsync(restaurant);
        }
    }
}
