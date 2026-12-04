using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MovieApi.ServiceContracts;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace MovieApi
{
    public class HttpResponseExceptionFilter : IActionFilter
    {
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Latin1Supplement),
            WriteIndented = true
        };

        public void OnActionExecuting(ActionExecutingContext context) { }

        public async void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Exception is HttpResponseException httpResponseException)
            {
                context.HttpContext.Response.StatusCode = httpResponseException.StatusCode;
                context.HttpContext.Response.ContentType = "application/problem+json; charset=utf-8";

                ProblemDetails problemDetails = new()
                {
                    Status = httpResponseException.StatusCode,
                    Detail = httpResponseException.Detail
                };

                await context.HttpContext.Response.WriteAsync(JsonSerializer.Serialize(problemDetails, _jsonOptions));

                context.ExceptionHandled = true;
            }
        }
    }
}
