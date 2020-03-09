using System;

namespace EM.Entities.DataAccess
{
    public class BaseDal : IDisposable
    {
        protected IOracleContext _context;

        public BaseDal(IOracleContext context)
        {
            _context = context;
        }

        private bool disposed;
        private void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
