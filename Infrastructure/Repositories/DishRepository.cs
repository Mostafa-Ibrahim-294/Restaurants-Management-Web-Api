using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Contracts.Repositories;
using Domain.Entites;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories
{
    internal class DishRepository : IDishRepository
    {
        private readonly AppDbContext _context;
        public DishRepository(AppDbContext context)
        {
            this._context = context;
        }
        public async Task<Guid> AddAsync(Dish entity)
        {

            await _context.Dishes.AddAsync(entity);
            await Save();
            return entity.Id;
        }

        public async Task DeleteAll(IEnumerable<Dish> dishes)
        {
            _context.Dishes.RemoveRange(dishes);
            await Save();
        }

        public Task<(IEnumerable<Dish?>, int totalCount)> GetAllAsync(int pageSize , int pageNumber)
        {
            throw new NotImplementedException();
        }

        public async Task<Dish?> GetByIdAsync(Guid id)
        {
            return await _context.Dishes.FindAsync(id);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }

        public void Update(Dish entity)
        {
            throw new NotImplementedException();
        }
    }
}
