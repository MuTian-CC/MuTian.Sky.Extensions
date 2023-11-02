using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Extensions.Test
{
   

    public class DecimalExtensionTest
    {
        [Fact]
        public void DecimalToStringTest()
        {
            decimal money = 123123.3123m;
            string moneyStr = money.ToString(2);
            Assert.Equal(123123.31m, decimal.Parse(moneyStr));
        }

        [Fact]
        public void ScaleTest()
        {
            decimal money = 123123.3623m;
            var m1 = money.Scale(2, true);
            Assert.Equal(123123.36m, m1);
            var m2 = money.Scale(1, true);
            Assert.Equal(123123.4m, m2);
            var m3 = money.Scale(1);
            Assert.NotEqual(123123.4m, m3);
        }
    }
}
