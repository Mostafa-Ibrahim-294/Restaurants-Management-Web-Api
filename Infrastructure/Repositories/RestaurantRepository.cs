using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common;
using Application.Contracts.Repositories;
using Domain.Constants;
using Domain.Entites;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RestaurantRepository :  IRestaurantRepository
    {
        private readonly AppDbContext _context;
        public RestaurantRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> AddAsync(Restaurant entity)
        {
            await _context.AddAsync(entity);
            await Save();
            return entity.Id;
        }

        public async Task Delete(Restaurant entity)
        {
            _context.Restaurants.Remove(entity);
            await Save();
        }

        public async Task<(IEnumerable<Restaurant?> , int totalCount)> GetAllAsync(int pageSize , int pageNumber)
        {
            var totalCount = await _context.Restaurants.CountAsync();
            var items = await _context.Restaurants.AsNoTracking()
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Restaurant?> GetByIdAsync(Guid id)
        {
            return await _context.Restaurants.Include(r => r.Dishes)
                                              .FirstOrDefaultAsync(r => r.Id == id);
        }

        public void Update(Restaurant entity)
        {
            throw new NotImplementedException();
        }
        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<(IEnumerable<Restaurant> , int totalCount)> GetAllMatchedRestaurants(string? searchFilter , int pageSize , int pageNumber , string? sortBy , SortDirection sortDirection)
        {
            if (string.IsNullOrWhiteSpace(searchFilter))
            {
                return await GetAllAsync(pageSize , pageNumber);
            }
            var loweredFilter = searchFilter.ToLower();
            var query = _context.Restaurants
                .Where(r => r.Name.ToLower().Contains(loweredFilter));
            var totalCount = await query.CountAsync();
                if (!string.IsNullOrWhiteSpace(sortBy))
                {
                    sortBy = sortBy.ToLower();
                    switch (sortBy)
                    {
                        case SortingCriteria.Name:
                            query = sortDirection == SortDirection.Ascending ? query.OrderBy(r => r.Name) : query.OrderByDescending(r => r.Name);
                            break;
                        case SortingCriteria.Category:
                            query = sortDirection == SortDirection.Ascending ? query.OrderBy(r => r.Category) : query.OrderByDescending(r => r.Category);
                            break;
                    }
                }
            var items = await query.AsNoTracking().Skip(pageSize * (pageNumber - 1)).Take(pageSize).ToListAsync();
            return (items, totalCount);
        }
    }
}
