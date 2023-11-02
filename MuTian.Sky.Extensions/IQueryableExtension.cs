using System.Linq.Expressions;

namespace MuTian.Sky.Extensions
{
    public static class IQueryableExtension
    {
        public static IQueryable<TModel> WhereIf<TModel>(this IQueryable<TModel> query, bool isValid, Expression<Func<TModel, bool>> predicate) => isValid ? query.Where(predicate) : query;
    }
}
