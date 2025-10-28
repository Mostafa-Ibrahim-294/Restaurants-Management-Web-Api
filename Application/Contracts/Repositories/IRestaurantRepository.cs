using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common;
using Domain.Entites;

namespace Application.Contracts.Repositories
{
    public interface IRestaurantRepository : IRepository<Restaurant>
    {
        Task Delete(Restaurant entity);
        Task<(IEnumerable<Restaurant> , int totalCount)> GetAllMatchedRestaurants(string? searchFilter , int pageSize , int pageNumber , string? sortBy , SortDirection sortDirection);


    }
}
