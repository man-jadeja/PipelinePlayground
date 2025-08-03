using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace MiddlewareAndFilterDemo.Controller.Filters
{
    public class StopwatchFilter : IActionFilter
    {
        private Stopwatch _stopwatch;

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch.Stop();
            var elapsedMilliseconds = _stopwatch.ElapsedMilliseconds;
            context.HttpContext.Response.Headers.Add("X-Elapsed-Time", elapsedMilliseconds.ToString());
            Console.WriteLine($"Action {context.ActionDescriptor.DisplayName} took {elapsedMilliseconds} ms.");
        }
    }

    public class StopwatchResultFilter : IResultFilter
    {
        private Stopwatch _stopwatch;

        public void OnResultExecuting(ResultExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();

            // Modify response headers BEFORE result is sent
            if (!context.HttpContext.Response.HasStarted)
            {
                context.HttpContext.Response.Headers.Add("X-Powered-By", "Manharsinh Jadeja");
            }

            if (context.Result is ObjectResult objectResult && objectResult.Value is List<string> list)
            {
                list.Add("Added By Mnaharsinh");
            }
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            try
            {
                _stopwatch.Stop();
                var elapsedMilliseconds = _stopwatch.ElapsedMilliseconds;
                // context.HttpContext.Response.Headers.Add("X-Elapsed-Time-Result", elapsedMilliseconds.ToString());
                Console.WriteLine($"Action {context.ActionDescriptor.DisplayName} took {elapsedMilliseconds} ms.");
            }
            catch(Exception ex)
            {
                // "Headers are read-only, response has already started." (If you set header in OnResultExecuted)
                // This happens only if you try to add headers after the response body has started streaming to the client.
            }
        }
    }
}