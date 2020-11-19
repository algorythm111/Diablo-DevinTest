using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Linq.Expressions;
using NewRelic.Api.Agent;

namespace EM.Utilities.Extensions
{
    public static class LinqExtensions
    {
        [Transaction]
        public static void ForEach<T>(this IEnumerable<T> source, Action<T> action)
        {
            foreach (var item in source)
            {
                action(item);
            }
        }

        /// <summary>
        /// Extension to truncate a table, need to double check on pluralized table names
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="table"></param>
        [Transaction]
        public static void Truncate<TEntity>(this Table<TEntity> table) where TEntity : class
        {
            var rowType = table.GetType().GetGenericArguments()[0];
            ;
            var tableName = table.Context.Mapping.GetTable(rowType).TableName;
            var sqlCommand = $"TRUNCATE TABLE {tableName}";
            table.Context.ExecuteCommand(sqlCommand);
        }

        [Transaction]
        public static IQueryable<T> Sort<T>(this IQueryable<T> source, string sortCol, bool descending = false)
        {
            var type = typeof(T);
            var property = type.GetProperty(sortCol);
            var parameter = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var orderByExp = Expression.Lambda(propertyAccess, parameter);
            if (descending)
            {
                MethodCallExpression descExp = Expression.Call(typeof(Queryable), "OrderByDescending", new Type[] { type, property.PropertyType }, source.Expression, Expression.Quote(orderByExp));
                return source.Provider.CreateQuery<T>(descExp);
            }
            MethodCallExpression resultExp = Expression.Call(typeof(Queryable), "OrderBy", new Type[] { type, property.PropertyType }, source.Expression, Expression.Quote(orderByExp));
            return source.Provider.CreateQuery<T>(resultExp);
        }

        /// <summary>
        /// Sorts the elements of a sequence in ascending (default) or descensing order according to the
        /// specified property name.
        /// </summary>
        /// <typeparam name="T">The type of the elements of <paramref name="source"/>.</typeparam>
        /// <param name="source">The sequence of objects to sort.</param>
        /// <param name="propertyName">A <see cref="string"/> representing the <c>CASE-INSENSITIVE</c> name of
        /// the property to sort the sequence on.</param>
        /// <param name="descending">Optional property instructs the sort expression to use descending order.
        /// The default value is <c>false</c> (order by ascending).</param>
        /// <exception cref="NullReferenceException">The property name specified by <paramref name="propertyName"/>
        /// doesn't exist on the type <typeparamref name="T"/>.</exception>
        /// <returns>An <see cref="IQueryable{T}"/> whose elements are sorted according to the specified
        /// <paramref name="propertyName"/>.</returns>
        [Transaction]
        public static IQueryable<T> SortBy<T>(this IQueryable<T> source, string propertyName, bool descending = false)
        {
            const string orderBy           = "OrderBy";
            const string orderByDescending = "OrderByDescending";

            var type = typeof(T);
            var property = type.GetProperties()
                .FirstOrDefault(p => p.Name.Equals(propertyName, StringComparison.InvariantCultureIgnoreCase));
            
            if (property == null) {
                throw new NullReferenceException($"The property '{propertyName}' was not found " +
                                                 $"on type '{type.Name}'");
            }

            var paramater      = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(paramater, property);
            var sortExpression = Expression.Call(typeof(Queryable),
                descending ? orderByDescending : orderBy, new[] {type, property.PropertyType},
                source.Expression, Expression.Lambda(propertyAccess, paramater));

            return source.Provider.CreateQuery<T>(sortExpression);
        }
    }
}