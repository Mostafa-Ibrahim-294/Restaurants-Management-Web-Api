using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Features.Restaurants.Queries.GetAllRestaurants
{
    public class GetAllRestaurantsQueryValidator : AbstractValidator<GetAllRestaurantsQuery>
    {
        public GetAllRestaurantsQueryValidator()
        {
            RuleFor(x => x.pageSize)
                .GreaterThan(0).WithMessage("Page size must be greater than 0.")
                .LessThanOrEqualTo(100).WithMessage("Page size must not exceed 100.");
            RuleFor(x => x.pageNumber)
                .GreaterThan(0).WithMessage("Page number must be greater than 0.");
            RuleFor(x => x.sortBy)
                .Must(sortBy => new[] { "Name", "Category" }.Contains(sortBy))
                .When(x => !string.IsNullOrEmpty(x.sortBy))
                .WithMessage("SortBy must be one of the following: Name, Category.");

        }
    }
}
