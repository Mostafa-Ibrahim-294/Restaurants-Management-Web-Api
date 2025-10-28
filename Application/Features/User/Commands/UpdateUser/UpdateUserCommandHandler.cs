using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.User.Commands.UpdateUser
{
    internal class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand>
    {
        private readonly IUserContext _userContext;
        private readonly UserManager<Domain.Entites.User> _userManager;

        public UpdateUserCommandHandler(IUserContext userContext, UserManager<Domain.Entites.User> userManager)
        {
            _userContext = userContext;
            _userManager = userManager;
        }

        public async Task Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var currentUser = _userContext.GetCurrentUser();
            if (currentUser == null)
                throw new UnauthorizedAccessException("User is not authenticated.");

            var userEntity = await _userManager.FindByIdAsync(currentUser.Id.ToString());
            if (userEntity == null)
                throw new InvalidOperationException("User not found.");

            // Update properties
            userEntity.DateOfBirth = request.DateOfBirth;
            userEntity.Nationality = request.Nationality;

            var result = await _userManager.UpdateAsync(userEntity);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to update user: {errors}");
            }
        }
    }
}