using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MuTian.Sky.Extensions.API.Test.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        [HttpPost]
        public string TestPost() {
            return Request.GetRequestParamsValues();
        }
    }
}
