using System.Net;
using System.Text;
using System.Text.Json;
using Ecomerce.Exceptions;
using Ecomerce.Helper;

namespace Ecomerce.Middleware
{
    public class GlobalResponseMiddleware
    {
        private readonly RequestDelegate _next;

        public GlobalResponseMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var originalBody = context.Response.Body;

            using var responseMemoryStream = new MemoryStream();
            context.Response.Body = responseMemoryStream;

            
            if (context.Request.Method == "POST" || context.Request.Method == "PUT" || context.Request.Method == "PATCH")
            {
                context.Request.Body.Position = 0;
                using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
                string bodyText = await reader.ReadToEndAsync();

                if (string.IsNullOrWhiteSpace(bodyText) || bodyText.Trim() == "{}" || bodyText.Trim() == "[]")
                {
                    context.Response.StatusCode = 400;
                    context.Response.ContentType = "application/json";

                    var errorResponse = ApiResponse<object>.FailResponse("Request body is required and cannot be empty.");
                    string json = JsonSerializer.Serialize(errorResponse);

                    await originalBody.WriteAsync(Encoding.UTF8.GetBytes(json));
                    return; 
                }

                context.Request.Body.Position = 0; 
            }

            try
            {
                await _next(context);

                responseMemoryStream.Seek(0, SeekOrigin.Begin);
                await responseMemoryStream.CopyToAsync(originalBody);
            }
            catch (ApiException ex)
            {
                await HandleExceptionAsync(context, originalBody, ex.StatusCode, ex.Message);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, originalBody, 500, "Internal Server Error: " + ex.Message);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Stream originalBody, int statusCode, string message)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var errorResponse = ApiResponse<object>.FailResponse(message);
            string json = JsonSerializer.Serialize(errorResponse);

            await originalBody.WriteAsync(Encoding.UTF8.GetBytes(json));
        }
    }
}
