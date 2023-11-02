using DYXAccSystem.Common;
using MuTian.Sky.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
