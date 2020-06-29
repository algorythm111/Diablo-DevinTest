using EM.Entities;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.Helpers
{
    public static class DbContextHelper
    {
        public static DbSet<T> ConfigureMockDbSet<T>(IQueryable<T> data) where T : class
        {
            DbSet<T> dbset = Substitute.For<DbSet<T>, IQueryable<T>>();
            ((IQueryable<T>)dbset).Provider.Returns(data.Provider);
            ((IQueryable<T>)dbset).Expression.Returns(data.Expression);
            ((IQueryable<T>)dbset).ElementType.Returns(data.ElementType);
            ((IQueryable<T>)dbset).GetEnumerator().Returns(data.GetEnumerator());
            return dbset;
        }

        public static void ConfigureMockDbSet<T>(Expression<Func<IOracleContext, DbSet<T>>> dbSetSelector, IOracleContext ctx, IEnumerable<T> data) where T : class
        {
            var mockedDbSet = ConfigureMockDbSet(data.AsQueryable());
            var del = dbSetSelector.Compile();
            del.Invoke(ctx).Returns(mockedDbSet);
            del.Invoke(ctx).AsNoTracking().Returns(mockedDbSet);
        }
    }
}
