using DYXAccSystem.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Extensions.Test
{
    public class DataTableExtensionTest
    {
        [Fact]
        public void DataTableToEntitysTest() { 
            DataTable dt = new DataTable();
            dt.Columns.Add("Id",typeof(int));   
            dt.Columns.Add("Name",typeof(string));
            dt.Rows.Add(new object[] { 1, "张三" });
            dt.Rows.Add(new object[] { 2, "李四" });
            var users = dt.DataTableToEntitys<User>();
            Assert.True(users.Count == 2);
        }
    }
}
