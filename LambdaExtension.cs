using MuTian.Sky.Extensions.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Extensions
{
    //nuget delete MuTian.Sky.Common 1.0.0 -s https://api.nuget.org/v3/index.json -k oy2ionrc7sg6ird2eyrqhx5qhtcmdrdeddrwv3czblbumu
    public static class LambdaExtension
    {
        public static Expression<Func<TModel, Dictionary<object, QueryOrderBy>>>? GetOrderByExpression<TModel>(this Dictionary<string, QueryOrderBy> dic)
            where TModel : class
        {
            if (dic.Count == 0)
            {
                return null;
            }
            ParameterExpression parameter = Expression.Parameter(typeof(TModel), "p");
            Type typeDic = typeof(Dictionary<object, QueryOrderBy>);
            List<ElementInit> listElementInit = new List<ElementInit>();
            MethodInfo addMethod = typeDic.GetMethod("Add");
            foreach (var item in dic)
            {
                ConstantExpression constantExpression = Expression.Constant(item.Key);
                var elementInit =
                Expression.ElementInit(
                        addMethod,
                        constantExpression,
                        Expression.Constant(item.Value)
                );
                listElementInit.Add(elementInit);
            }
            var expressionNew = Expression.New(typeDic);
            var listInitExpression = Expression.ListInit(expressionNew, listElementInit);
            Expression<Func<TModel, Dictionary<object, QueryOrderBy>>> lambdaExpression = Expression.Lambda<Func<TModel, Dictionary<object, QueryOrderBy>>>(listInitExpression, parameter);
            return lambdaExpression;
        }

        public static Dictionary<string, QueryOrderBy> GetExpressionToDic<TModel>(
            this Expression<Func<TModel, Dictionary<object, QueryOrderBy>>> expression)
        {
            if (expression == null)
            {
                return new Dictionary<string, QueryOrderBy>();
            }
            var res = expression.GetExpressionToPair().Reverse().ToList().ToDictionary(x => x.Key, x => x.Value);
            return res;
        }

        public static IEnumerable<KeyValuePair<string, QueryOrderBy>> GetExpressionToPair<TModel>(
                this Expression<Func<TModel, Dictionary<object, QueryOrderBy>>> expression
            )
        {
            foreach (var exp in ((ListInitExpression)expression.Body).Initializers)
            {
                yield return new KeyValuePair<string, QueryOrderBy>(
                        exp.Arguments[0] is ConstantExpression ?
                            (exp.Arguments[0] as ConstantExpression).Value.ToString() :
                            ((exp.Arguments[0] as UnaryExpression).Operand as MemberExpression).Member.Name,
                        (QueryOrderBy)(exp.Arguments[1] is ConstantExpression ?
                            (exp.Arguments[1] as ConstantExpression).Value :
                            Expression.Lambda<Func<QueryOrderBy>>(exp.Arguments[1] as Expression).Compile()())
                    );
            }
        }


        public static IQueryable<TModel> GetIQueryOrderBy<TModel>(
            this IQueryable<TModel> queryable,
            Dictionary<string, QueryOrderBy> orderBySelector)
        {
            string[] orderByKeys = orderBySelector.Select(c => c.Key).ToArray();
            if (orderByKeys == null || orderByKeys.Length == 0)
            {
                return queryable;
            }
            IOrderedQueryable<TModel> queryableOrderBy = null;
            string orderByKey = orderByKeys[orderByKeys.Length - 1];
            queryableOrderBy = orderBySelector[orderByKey] == QueryOrderBy.Desc
                ? queryable.OrderByDescending(orderByKey.GetExpression<TModel>())
                : queryable.OrderBy(orderByKey.GetExpression<TModel>());

            for (int i = orderByKeys.Length - 2; i >= 0; i--)
            {
                queryableOrderBy = orderBySelector[orderByKeys[i]] == QueryOrderBy.Desc
                    ? queryableOrderBy.ThenByDescending(orderByKeys[i].GetExpression<TModel>())
                    : queryableOrderBy.ThenBy(orderByKeys[i].GetExpression<TModel>());
            }
            return queryableOrderBy;
        }

        public static Expression<Func<T, object>> GetExpression<T>(this string propertyName)
        {
            return propertyName.GetExpression<T, object>(typeof(T).GetExpressionParameter());
        }

        public static Expression<Func<TModel, TKey>> GetExpression<TModel, TKey>(this string properyName, ParameterExpression parameterExpression)
        {
            if (typeof(TKey).Name == "Object")
            {
                return Expression.Lambda<Func<TModel, TKey>>(
                        Expression.Convert(Expression.Property(parameterExpression, properyName), typeof(object)),
                        parameterExpression
                    );
            }
            else
            {
                return Expression.Lambda<Func<TModel, TKey>>(Expression.Property(parameterExpression, properyName), parameterExpression);
            }
        }

        public static ParameterExpression GetExpressionParameter(this Type type)
        {
            return Expression.Parameter(type, "p");
        }
    }
}
