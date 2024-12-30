using System;
using System.Linq.Expressions;

namespace EM.Entities.Repositories.Models
{
    public class PagingParams<TEntity, TOrderBy>
    {
        public int PageNum { get; }
        public int PageSize { get; }
        public Expression<Func<TEntity, TOrderBy>> OrderBy { get; }
        public bool OrderByDescending { get; }
        public bool CountRequired { get; }

        public PagingParams(int pageNum, int pageSize, Expression<Func<TEntity, TOrderBy>> orderBy, bool orderByDescending, bool countRequired)
        {
            PageNum = pageNum;
            PageSize = pageSize;
            OrderBy = orderBy;
            OrderByDescending = orderByDescending;
            CountRequired = countRequired;
        }
    }
}
