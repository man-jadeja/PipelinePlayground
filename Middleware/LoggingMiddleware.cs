namespace MiddlewareAndFilterDemo.Middleware
{
    public class LoggingMiddleware(RequestDelegate _next)
    {
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                httpContext.Response.Headers.Add("before-header", "Before : It's added sucessfully!");
                httpContext.Response.Headers.Add("after-header", "Before : It's added sucessfully!");

                await _next(httpContext);
            }
            catch { }
        }
    }
}
