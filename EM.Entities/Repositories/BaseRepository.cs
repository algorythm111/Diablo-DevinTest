using System;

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

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        } 

        public bool ReadyState()
        {
            if (context.Database.Connection.State != System.Data.ConnectionState.Open)
            {
                context = new OracleContext();
                context.Database.Connection.Open();
            }
            return context.Database.Connection.State == System.Data.ConnectionState.Open;
        }



    }
}
