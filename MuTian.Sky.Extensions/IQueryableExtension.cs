using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Extensions
{
    public static class IQueryableExtension
    {
        public static IQueryable<TModel> WhereIf<TModel>(this IQueryable<TModel> query, bool isValid, Expression<Func<TModel, bool>> predicate) => isValid ? query.Where(predicate) : query;
    }
}
