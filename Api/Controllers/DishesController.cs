using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Features.Dishes.Commands.CreateDish;
using Application.Features.Dishes.Commands.DeleteAllDishes;
using Application.Features.Dishes.Dtos;
using Application.Features.Dishes.Queries.GetDishById;
using Application.Features.Dishes.Queries.GetDishesForRestaurant;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/restaurant/{restaurantId}/dishes")]
    public class DishesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public DishesController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CreateDish([FromRoute]Guid restaurantId , CreateDishCommand createDishCommand)
        {
            var createDishCommandWithRestaurantId = createDishCommand with { RestaurantId = restaurantId };
            var isCreated = await _mediator.Send(createDishCommandWithRestaurantId);
            if (!isCreated.IsSuccess)
            {
                return NotFound();
            }
            return CreatedAtAction(nameof(GetDishById), new { restaurantId = restaurantId, dishId = isCreated.DishId }, null);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllForRestaurant([FromRoute] Guid restaurantId)
        {
            var dishes = await _mediator.Send(new GetDishesForRestaurantQuery(restaurantId));
            return Ok(dishes);
        }
        [HttpGet("{dishId}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DishDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDishById([FromRoute] Guid restaurantId, [FromRoute] Guid dishId)
        {
            var dish = await _mediator.Send(new GetDishByIdQuery(restaurantId, dishId));
            if (dish == null)
            {
                return NotFound();
            }
            return Ok(dish);
        }
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAllDishes([FromRoute] Guid restaurantId)
        {
            var isDeleted = await _mediator.Send(new DeleteAllDishesCommand(restaurantId));
            if (!isDeleted)
            {
                return NotFound();
            }
            return NoContent();
        }

    }
}
