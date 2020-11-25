using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using LinqKit;
using NewRelic.Api.Agent;

namespace EM.Utilities.Extensions
{
    /// <summary>
    /// Defines extensions on the <see cref="IQueryable"/> and <see cref="IQueryable{TSource}"/> types.
    /// </summary>
    public static class QueryableExtensions
    {
        public static readonly string EqualsMethodName            = "Equals";
        public static readonly string OrderByAscendingMethodName  = "OrderBy";
        public static readonly string OrderByDescendingMethodName = "OrderByDescending";
        public static readonly string WhereMethodName             = "Where";

        #region public methods

        /// <summary>
        /// Filters a sequence of elements based on the specified filters dictionary.
        /// </summary>
        /// <typeparam name="TSource">The type of the elements of <paramref name="source"/>.</typeparam>
        /// <param name="source">An <see cref="IQueryable{T}"/> to filter.</param>
        /// <param name="filters">A collection of key value pairs where the keys are names of properties defined
        /// on the <typeparamref name="TSource"/> type and values are a collection of one or more values to
        /// include in the associated property's filter expression.</param>
        /// <returns>An <see cref="IQueryable{T}"/> that contains elements from the <paramref name="source"/>
        /// sequence that satisfy the filter condition.</returns>
        /// <remarks>
        /// Allows a sequence of elements to be filtered by a dictionary where the keys are the names of
        /// any <typeparamref name="TSource"/> property and the values of those keys are a list of values
        /// that the property can equate to in order to be included in the result set.
        /// <example>
        /// Given a Dictionary like the following:
        /// 
        ///     { "Property1", ["value1", "value2"] },
        ///     { "Property2", [1, 2] },
        ///     { "Property3", ["value1"] }
        /// 
        /// this method essentially transalates that a psuedo T-SQL WHERE clause like the following:
        /// 
        ///     ...
        ///     WHERE (Property1 = 'value1' OR Property1 = 'value2') AND
        ///           (Property2 = 1 OR Property2 = 2) AND
        ///           (Property3 = 'value1')
        ///     ...
        /// </example>
        /// </remarks>
        [Transaction]
        public static IQueryable<TSource> FilterBy<TSource>(this IQueryable<TSource> source, 
            IDictionary<string, List<object>> filters)
        {
            if (filters == null || !filters.Any()) {
                return source;
            }

            Type elementType = typeof(TSource);
            Expression<Func<TSource, bool>> propertyEqualsExressions = PredicateBuilder.True<TSource>();
            PropertyInfo[] elementTypeProperties = elementType.GetProperties(BindingFlags.Instance | BindingFlags.Public);

            //
            // TODO nested foreach loops be simplified into one or more LINQ queries but does it aid in readability?
            //
            foreach (var propertyName in filters.Keys.Where(key => !string.IsNullOrWhiteSpace(key))) {
                PropertyInfo property = elementTypeProperties
                    .FirstOrDefault(p => p.Name.Equals(propertyName, StringComparison.OrdinalIgnoreCase));

                if (property == null || filters[propertyName] == null || !filters[propertyName].Any()) { continue; }

                Expression<Func<TSource, bool>> orEqualsExpression = PredicateBuilder.False<TSource>();

                foreach (var propertyValue in filters[propertyName]) {
                    var currentEqualsExpression = GetPropertyEqualsExpression<TSource>(property, propertyValue);
                    if (currentEqualsExpression == null) {
                        continue;
                    }
                    orEqualsExpression = orEqualsExpression.Or(currentEqualsExpression);
                }

                propertyEqualsExressions = propertyEqualsExressions.And(orEqualsExpression);
            }

            return source.AsExpandable().Provider.CreateQuery<TSource>(
                Expression.Call(
                    typeof(Queryable),
                    WhereMethodName,
                    new[] {elementType},
                    source.Expression,
                    Expression.Quote(propertyEqualsExressions)));
        }

        /// <summary>
        /// Sorts the elements of a queryable sequence by the specified property name in ascending order (by default).
        /// </summary>
        /// <typeparam name="TSource">The type of the elements in <paramref name="source"/>.</typeparam>
        /// <param name="source">A queryable sequence of elements to order.</param>
        /// <param name="propertyName">A <see cref="string"/> representing the name of the property defined on type
        /// <typeparamref name="TSource"/> to order by.</param>
        /// <param name="sortDescending">An optional <see cref="bool"/> value that can be used to force sorting in
        /// descending order. The default sort order is 'ascending' or <c>true</c>.</param>
        /// <returns>An <see cref="IOrderedQueryable{TSource}"/> whose elements are sorted according to the property
        /// specified by <paramref name="propertyName"/>.</returns>
        [Transaction]
        public static IOrderedQueryable<TSource> OrderByProperty<TSource>(this IQueryable<TSource> source,
            string propertyName, bool sortDescending = false)
        {
            return (IOrderedQueryable<TSource>)GetOrderByExpression(source, propertyName, sortDescending);
        }

        /// <summary>
        /// Sorts the elements of a queryable sequence by the specified property name in descending order.
        /// </summary>
        /// <typeparam name="TSource">The type of the elements in <paramref name="source"/>.</typeparam>
        /// <param name="source">A queryable sequence of elements to order.</param>
        /// <param name="propertyName">A <see cref="string"/> representing the name of the property defined on type
        /// <typeparamref name="TSource"/> to order by.</param>
        /// <returns>An <see cref="IOrderedQueryable{TSource}"/> whose elements are sorted according to the property
        /// specified by <paramref name="propertyName"/>.</returns>
        [Transaction]
        public static IOrderedQueryable<TSource> OrderByPropertyDescending<TSource>(this IQueryable<TSource> source,
            string propertyName)
        {
            return (IOrderedQueryable<TSource>)GetOrderByExpression(source, propertyName, true);
        }

        #endregion

        #region private methods

        [Trace]
        private static MethodInfo GetEqualsMethod(PropertyInfo property)
        {
            if (property == null) {
                return null;
            }

            Type[] methodParameterTypes = property.PropertyType == typeof(string)
                ? new[] {property.PropertyType, typeof(StringComparison)}
                : new[] {property.PropertyType};

            return property.PropertyType.GetMethod(EqualsMethodName, methodParameterTypes);
        }

        [Trace]
        private static IQueryable<T> GetOrderByExpression<T>(IQueryable<T> source, string propertyName,
            bool sortDescending = false)
        {
            if (string.IsNullOrWhiteSpace(propertyName)) {
                return source;
            }

            Type                elementType                = typeof(T);
            ParameterExpression elementParameterExpression = Expression.Parameter(elementType, "e");
            MemberExpression    elementPropertyExpression  = Expression.Property(elementParameterExpression, propertyName);

            return source.Provider.CreateQuery<T>(
                Expression.Call(
                    typeof(Queryable),
                    sortDescending ? OrderByDescendingMethodName : OrderByAscendingMethodName,
                    new[] {elementType, elementPropertyExpression.Type},
                    source.Expression,
                    Expression.Lambda(Expression.Property(elementParameterExpression, propertyName), elementParameterExpression)
                )
            );
        }

        [Trace]
        private static Expression<Func<T, bool>> GetPropertyEqualsExpression<T>(PropertyInfo property,
            object value, StringComparison stringComparisonMethod = StringComparison.InvariantCultureIgnoreCase)
        {
            Type       elementType = typeof(T);
            MethodInfo propertyEqualsMethod;

            if (!TryGetEqualsMethod(property, out propertyEqualsMethod)) {
                return null;
            }

            var convertedValue = Convert.ChangeType(value, property.PropertyType);

            var equalsMethodArgumentTypes = property.PropertyType == typeof(string) 
                ? new Expression[] {Expression.Constant(convertedValue), Expression.Constant(stringComparisonMethod)} 
                : new Expression[] {Expression.Constant(convertedValue)};

            ParameterExpression elementTypeParameterExpression = Expression.Parameter(elementType, "e");

            return Expression.Lambda<Func<T, bool>>(
                Expression.Call(Expression.Property(elementTypeParameterExpression, property.Name),
                    propertyEqualsMethod, equalsMethodArgumentTypes), elementTypeParameterExpression);
        }

        [Trace]
        private static bool TryGetEqualsMethod(PropertyInfo property, out MethodInfo method)
        {
            try {
                method = GetEqualsMethod(property);
                return method != null;
            } catch {
                method = null;
                return false;
            }
        }

        #endregion
    }
}