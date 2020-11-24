using System;
using System.Data.Entity;
using System.Linq;
using NewRelic.Api.Agent;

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

        [Transaction]
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        [Transaction]
        public bool ReadyState()
        {
            if (context.Database.Connection.State != System.Data.ConnectionState.Open)
            {
                context = new OracleContext();
                context.Database.Connection.Open();
            }
            return context.Database.Connection.State == System.Data.ConnectionState.Open;
        }

        [Transaction]
        public bool EntityAddedOrHasChanges<T>(T entity)
        {
            //call before save context to determine if there are changes, this will include Added and Modified states
            var hasChanges = context.ChangeTracker.Entries().ToList().Where(x => x.Entity.GetType() == entity.GetType()).Any(e => e.State != EntityState.Unchanged);

            return hasChanges;
        }

    }
}
