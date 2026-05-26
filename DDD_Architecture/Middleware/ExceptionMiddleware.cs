using DDD_Architecture.Application.Exception;
using System.Text.Json;

namespace DDD_Architecture.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _requestDelegate;

        public ExceptionMiddleware(RequestDelegate requestDelegate)
        {
            _requestDelegate = requestDelegate;
        }

        public async Task InvokeAsync(
            HttpContext context)
        {
            try
            {
                await _requestDelegate(context);
            }
            catch (NotFoundApplicationException ex)
            {
                await HandleException(
                    context,
                    404,
                    ex.Message);
            }
            catch (BadRequestApplicationException ex)
            {
                await HandleException(
                    context,
                    400,
                    ex.Message);
            }
            catch (System.ApplicationException ex)
            {
                await HandleException(
                    context,
                    400,
                    ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);

                await HandleException(
                    context,
                    500,
                    "Unexpected error");
            }
        }

        private async Task HandleException(
            HttpContext context,
            int statusCode,
            string message)
        {
            context.Response.ContentType =
                "application/json";

            context.Response.StatusCode =
                statusCode;

            var response = new
            {
                success = false,
                message = message
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}

