using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Contracts.Repositories
{
    public interface IRepository<T>  where T : class
    {
        Task<T?> GetByIdAsync(Guid id);
        Task<(IEnumerable<T?> , int totalCount)> GetAllAsync(int pageSize , int pageNumber);
        Task<Guid> AddAsync(T entity);
        void Update(T entity);
        Task Save();
    }
}
