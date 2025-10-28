using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace Application.Features.User.Commands.UpdateUser
{
    public record UpdateUserCommand(DateOnly? DateOfBirth, string? Nationality) : IRequest;
}
