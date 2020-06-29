using EM.Entities;
using EM.Utilities.Extensions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace EM.Tests
{
    static class OracleContextTestingExtensions
    {
        public static IOracleContext WithMockData<T>(this IOracleContext db, Func<IOracleContext, DbSet<T>> exp, params T[] items)
            where T : class
        {
            return db.WithMockData(exp, items.ToList());
        }

        public static IOracleContext WithMockData<T>(this IOracleContext db, Func<IOracleContext, DbSet<T>> exp, ICollection<T> data)
            where T : class
        {
            DbSet<T> dbSet = CreateMockDbSet(data);
            exp(db).Returns(dbSet);
            return db;
        }

        public static IOracleContext WithMockDataNoTracking<T>(this IOracleContext db, Func<IOracleContext, DbSet<T>> exp, ICollection<T> data)
            where T : class
        {
            DbSet<T> dbSet = CreateMockDbSet(data);
            exp(db).Returns(dbSet);
            exp(db).AsNoTracking().Returns(dbSet);
            return db;
        }

        public static IOracleContext WithMockSequence(this IOracleContext db, string sequencename, decimal start = 1)
        {
            ISequence seq = CreateMockSequence(sequencename, start);
            db.GetSequence(sequencename).Returns(seq);
            return db;
        }

        public static ISequence CreateMockSequence(string name, decimal start)
        {
            decimal value = start;
            ISequence seq = Substitute.For<ISequence>();
            seq.Name.Returns(name);
            seq.GetNextVal().Returns(_ => value++);
            return seq;
        }

        /// <summary>
        /// Mocks a DbSet using a collection. DISCLAIMER: You must mock all the DbSets, navigation properties, and object properties you intend to use.
        /// Navigation properties will not be set automagically like a real EF context. Remember, YOU ARE TESTING USING LINQ TO OBJECTS!
        /// 
        /// <para>Mocked methods: Add(), AddRange(), Remove(), RemoveRange()</para>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        public static DbSet<T> CreateMockDbSet<T>(ICollection<T> data)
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
