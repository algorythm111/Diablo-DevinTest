using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.Repositories.Models
{
    public class PagingParams<TEntity, TOrderBy>
    {
        public IEnumerable<TEntity> Data { get; }
        public Expression<Func<TEntity, TOrderBy>> OrderBy { get; }
        public int PageSize { get; }
        public int PageNum { get; }
        public bool OrderDescending { get; }
        public bool CountRequired { get; }
        public int? Count { get; set; }

        public PagingParams(IEnumerable<TEntity> data, Expression<Func<TEntity, TOrderBy>> orderBy,
            int pageSize, int pageNum, bool orderDescending = false, bool countRequired = false)
        {
            Data = data;
            OrderBy = orderBy;
            PageSize = pageSize;
            PageNum = pageNum;
            OrderDescending = orderDescending;
            CountRequired = countRequired;
        }

        public IOrderedQueryable<TEntity> OrderByQuery(IQueryable<TEntity> query)
        {
            return OrderDescending ? query.OrderByDescending(OrderBy) : query.OrderBy(OrderBy);
        }
    }
}
