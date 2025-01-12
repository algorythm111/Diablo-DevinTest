using Datadog.Trace.Annotations;
using EM.Entities.Extensions;
using EM.Entities.Repositories.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace EM.Entities.Repositories
{
    public abstract class BaseRepository : IDisposable
    {
        protected IOracleContext context;

        protected BaseRepository(IOracleContext dbContext)
        {
            context = dbContext;
        }


        private bool disposed;

        [Trace]
        private void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    context.Dispose();
                }
            }
            disposed = true;
        }

        [Trace]
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        [Trace]
        public bool ReadyState()
        {
            if (context.Database.Connection.State != System.Data.ConnectionState.Open)
            {
                context = new OracleContext();
                context.Database.Connection.Open();
            }
            return context.Database.Connection.State == System.Data.ConnectionState.Open;
        }

        [Trace]
        public bool EntityAddedOrHasChanges<T>(T entity)
        {
            //call before save context to determine if there are changes, this will include Added and Modified states
            var hasChanges = context.ChangeTracker.Entries().ToList().Where(x => x.Entity.GetType() == entity.GetType()).Any(e => e.State != EntityState.Unchanged);

            return hasChanges;
        }

        [Trace]
        public List<TEntity> GetPagedData<TEntity, TOrderBy>(IEnumerable<TEntity> data, PagingParams<TEntity, TOrderBy> pagingParams, out int? count)
        {
            var queryableData = data.AsQueryable();

            count = (pagingParams.CountRequired) ? queryableData.Count() : (int?)null;

            //Materialize the queryable data
            var pagedData = queryableData
                .OrderBy(pagingParams.OrderBy, pagingParams.OrderByDescending)
                .Skip(pagingParams.PageSize * (pagingParams.PageNum - 1))
                .Take(pagingParams.PageSize)
                .ToList();

            return pagedData;
        }
    }
}
