using MuTian.Sky.Common;
using System.Data;

namespace DYXAccSystem.Common.Extensions
{
    public static class DataTableExtension
    {
        public static List<T> DataTableToEntitys<T>(this DataTable dataTable) where T : class, new()
        {
            return dataTable.Rows.Count > 0 ?
                dataTable.AsEnumerable().Select(c => DataReflectionHelper.ReflectFillingData<T>(c, dataTable)).ToList()
                : new List<T>();
        }
    }
}
