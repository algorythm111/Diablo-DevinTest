using EM.Entities;
using EM.Utilities.Extensions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Dynamic;
using System.Linq;

namespace EM.Tests
{
    static class OracleContextTestingExtensions
    {
        public static IOracleContext WithData<T>(this IOracleContext db, Func<IOracleContext, DbSet<T>> exp, params T[] items)
            where T : class
        {
            return db.WithData(exp, items.ToList());
        }

        public static IOracleContext WithData<T>(this IOracleContext db, Func<IOracleContext, DbSet<T>> exp, ICollection<T> data)
            where T : class
        {
            DbSet<T> dbSet = MockDbSet(data);
            exp(db).Returns(dbSet);
            return db;
        }

        private static DbSet<T> MockDbSet<T>(ICollection<T> data)
            where T : class
        {
            DbSet<T> dbSet = Substitute.For<DbSet<T>, IQueryable<T>>();

            var queryable = dbSet as IQueryable<T>;
            IQueryable<T> qData = data.AsQueryable();
            queryable.Provider.Returns(qData.Provider);
            queryable.Expression.Returns(qData.Expression);
            queryable.ElementType.Returns(qData.ElementType);
            queryable.GetEnumerator().Returns(_ => qData.GetEnumerator());

            dbSet.When(s => s.Add(Arg.Any<T>())).Do(ci => data.Add(ci.Arg<T>()));
            dbSet.When(s => s.AddRange(Arg.Any<IEnumerable<T>>())).Do(ci => data.AddRange(ci.Arg<IEnumerable<T>>()));
            dbSet.Remove(Arg.Any<T>()).Returns(ci =>
            {
                T arg = ci.Arg<T>();
                data.Remove(arg);
                return arg;
            });
            dbSet.RemoveRange(Arg.Any<IEnumerable<T>>()).Returns(ci =>
            {
                List<T> removedItems = new List<T>();
                foreach (T item in ci.Arg<IEnumerable<T>>())
                {
                    if (data.Remove(item))
                    {
                        removedItems.Add(item);
                    }
                }
                return removedItems;
            });

            return dbSet;
        }
    }
}
