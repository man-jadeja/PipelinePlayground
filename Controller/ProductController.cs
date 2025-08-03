using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiddlewareAndFilterDemo.Controller.Filters;

namespace MiddlewareAndFilterDemo.Controller
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [ServiceFilter(typeof(StopwatchFilter))]
    [ServiceFilter(typeof(StopwatchResultFilter))]
    public class ProductController : ControllerBase
    {
        [HttpGet("getallproducts")]
        public ActionResult<List<string>> Index()
        {
            Thread.Sleep(2000);
            var products = new List<string>
            {
                "Product 1",
                "Product 2",
                "Product 3"
            };

            return products;
        }
    }
}
