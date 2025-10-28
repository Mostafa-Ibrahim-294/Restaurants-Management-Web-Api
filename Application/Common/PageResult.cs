using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common
{
    public class PageResult<T>
    {
        public PageResult(List<T> items , int totalCount , int pageSize , int pageNumber)
        {
            this.Items = items;
            this.TotalCount = totalCount;
            this.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            this.ItemsFrom = (pageNumber - 1) * pageSize + 1;
            this.ItemsTo = Math.Min(pageNumber * pageSize , totalCount);

        }
        public List<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public int ItemsFrom { get; set; }
        public int ItemsTo { get; set; }
    }
}
