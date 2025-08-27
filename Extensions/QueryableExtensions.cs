using System.Linq.Expressions;
using System.Reflection;
using testowy.Enums;

namespace testowy.Extensions
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> OrderByPropertyName<T>(this IQueryable<T> source, string propertyName, SortDirection direction)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                return source;
            
            var flags = BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance;
            var propertyInfo = typeof(T).GetProperty(propertyName, flags) 
                                ?? typeof(T).GetProperty("Id", flags);

            if (propertyInfo is null)
                return source;
                

            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, propertyName);
            var lambda = Expression.Lambda(property, parameter);

            var methodName = direction == SortDirection.Descending ? "OrderByDescending" : "OrderBy";

            var resultExpression = Expression.Call(
                typeof(Queryable), 
                methodName, 
                new Type[] { typeof(T), property.Type }, 
                source.Expression, Expression.Quote(lambda)
            );

            return source.Provider.CreateQuery<T>(resultExpression);
        }
    }
}
