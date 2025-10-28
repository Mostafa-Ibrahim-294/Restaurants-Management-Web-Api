using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Features.Restaurants.Commands.CreateRestaurants
{
    public class CreateRestaurantCommandValidator : AbstractValidator<CreateRestaurantCommand>
    {
        public CreateRestaurantCommandValidator()
        {
            RuleFor(x => x.Name)
                .Length(3, 100).WithMessage("Name must be between 3 and 100 characters.");

            RuleFor(x => x.ContactEmail)
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.ContactNumber)
                .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Invalid contact number format.");
        }
    }
}
