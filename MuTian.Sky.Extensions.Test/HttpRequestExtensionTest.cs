using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;

namespace MuTian.Sky.Extensions.Test
{
    public class HttpRequestExtensionTest
    {
        [Fact]
        public async Task GetRequestParamsValuesTest() { 
            HttpClient client = new HttpClient();
            FormUrlEncodedContent formUrlEncodedContent = new FormUrlEncodedContent(new Dictionary<string, string>() {
                {"userName","lisi" },
                {"Id","123" },
                {"sex","1" }
            });
            var res = await client.PostAsync("http://localhost:5000/api/values/TestPost", formUrlEncodedContent);
           
            var strData = await res.Content.ReadAsStringAsync();
            var repData = JsonConvert.DeserializeObject<Dictionary<string, StringValues>>(strData);
            Assert.NotNull(repData);

            JsonContent jsonContent = JsonContent.Create(new User { Id = 1, Name = "123sss" },typeof(User),null, new JsonSerializerOptions() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(UnicodeRanges.All), PropertyNamingPolicy = null });

            res = await client.PostAsync("http://localhost:5000/api/values/TestPost", jsonContent);
            Assert.True(res.IsSuccessStatusCode);
            string data = await res.Content.ReadAsStringAsync();
            Assert.NotNull(data);
        }
    }
}
