using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Contracts.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.Restaurants.Commands.UpdateRestaurants
{
    internal class UpdateRestaurantCommandHandler : IRequestHandler<UpdateRestaurantCommand, bool>
    {
        private readonly IRestaurantRepository _restaurantRepository;
        private readonly IMapper _mapper;
        public UpdateRestaurantCommandHandler(IRestaurantRepository restaurantRepository , IMapper mapper)
        {
            _restaurantRepository = restaurantRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
        {
            var restaurant = await _restaurantRepository.GetByIdAsync(request.Id);
            if (restaurant == null) return false;

            _mapper.Map(request, restaurant);
            await _restaurantRepository.Save();
            return true;
        }
    }
}
