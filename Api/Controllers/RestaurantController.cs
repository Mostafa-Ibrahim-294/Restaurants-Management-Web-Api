using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common;
using Application.Features.Restaurants.Commands.CreateRestaurants;
using Application.Features.Restaurants.Commands.DeleteRestaurantById;
using Application.Features.Restaurants.Commands.UpdateRestaurants;
using Application.Features.Restaurants.Dtos;
using Application.Features.Restaurants.Queries.GetAllRestaurants;
using Application.Features.Restaurants.Queries.GetRestaurantById;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RestaurantController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RestaurantController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateRestaurant([FromBody] CreateRestaurantCommand command)
        {
            var restaurantId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetRestaurantById), new { id = restaurantId }, null);
        }
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RestaurantDto))]
        public async Task<IActionResult> GetRestaurantById([FromRoute]Guid id)
        {
            var restaurant = await _mediator.Send(new GetRestaurantByIdQuery(id));
            if (restaurant == null) return NotFound();
            return Ok(restaurant);
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PageResult<RestaurantDto>))]
        [Authorize(policy: PolicyConstants.HasNationality)]
        public async Task<IActionResult> GetAllRestaurants([FromQuery]GetAllRestaurantsQuery getAllRestaurantsQuery)
        {
            var restaurants = await _mediator.Send(getAllRestaurantsQuery);
            return Ok(restaurants);
        }
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteRestaurant([FromRoute] Guid id)
        {
            var isDeleted = await _mediator.Send(new DeleteRestaurantByIdCommand(id));
            if (!isDeleted) return NotFound();
            return NoContent();
        }
        [HttpPatch("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateRestaurant([FromRoute] Guid id , UpdateRestaurantCommand updateRestaurantCommand)
        {
            updateRestaurantCommand = updateRestaurantCommand with { Id = id };
            var isUpdated = await _mediator.Send(updateRestaurantCommand);
            if (!isUpdated) return NotFound();
            return NoContent();
        }
    }
}
