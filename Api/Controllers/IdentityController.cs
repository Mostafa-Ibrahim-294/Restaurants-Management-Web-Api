using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Features.User.Commands.AssignUserRole;
using Application.Features.User.Commands.UpdateUser;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/identity")]
    public class IdentityController : ControllerBase
    {
        private readonly IMediator _mediator;
        public IdentityController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPatch("user")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [Authorize]
        public async Task<IActionResult> UpdateUser(UpdateUserCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }
        [HttpPost("assign-role")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> AssignRole(AssignUserRoleCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
