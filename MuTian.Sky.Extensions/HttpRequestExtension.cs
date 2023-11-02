using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using System.Text.Unicode;

namespace MuTian.Sky.Extensions
{
    public static class HttpRequestExtension
    {
        public static string GetRequestParamsValues(this HttpRequest request, JsonSerializerOptions options = null)
        {
            string result = string.Empty;
            if (request.HasFormContentType && request.Form.Count > 0)
            {
                result = JsonSerializer.Serialize(request.Form.ToDictionary(c=>c.Key,x=>x.Value), options ?? new JsonSerializerOptions() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(UnicodeRanges.All), PropertyNamingPolicy = null });
            }
            else if (request.HasJsonContentType())
            {
                request.EnableBuffering();
                Stream stream = request.Body;
                var reader = new StreamReader(stream, Encoding.UTF8);
                result = reader.ReadToEndAsync().Result;
                request.Body.Position = 0;
            }
            return result;
        }
    }
}
