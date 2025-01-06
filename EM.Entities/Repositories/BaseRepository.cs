using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.com.netsuite.webservices;
using Superpower.Model;
using Syncfusion.DocIO.DLS;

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
        public List<T> GetPagedData<T>(IEnumerable<T> data, Func<T, object> orderBy, int pageSize, int pageNum, out int totalCount, bool orderDescending = false)
        {
            var queryableData = data.AsQueryable();
            totalCount = data.Count();

            // Retrieve the paged data
            var pagedData = orderDescending ? queryableData.OrderByDescending(orderBy) : queryableData.OrderBy(orderBy);
            return pagedData
                .Skip(pageSize * (pageNum - 1))
                .Take(pageSize)
                .ToList();
        }
    }
}
