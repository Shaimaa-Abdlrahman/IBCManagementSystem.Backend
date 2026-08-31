using Api.Services.ApiKey;
using Api.Utilities;
using System.Net;

namespace Api.Middlewares
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IApiKeyValidation _apiKeyValidation;
        public ApiKeyMiddleware(RequestDelegate next, IApiKeyValidation apiKeyValidation)
        {
            _next = next;
            _apiKeyValidation = apiKeyValidation;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            //Determine Controller
            var isApiKeyEndpoint = IsApiKeyEndpoint(context.Request);

            if (isApiKeyEndpoint)
            {
                if (string.IsNullOrWhiteSpace(context.Request.Headers[Constants.ApiKeyHeaderName]))
                {
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return;
                }

                string? userApiKey = context.Request.Headers[Constants.ApiKeyHeaderName];
                if (!_apiKeyValidation.IsValidApiKey(userApiKey!))
                {
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    return;
                }
            }
            await _next(context);
        }

        private bool IsApiKeyEndpoint(HttpRequest request)
        {
            //  routing template 
            var endpoint = request.HttpContext.GetEndpoint() as RouteEndpoint;
            if (endpoint != null)
            {
                var routePattern = endpoint.RoutePattern.RawText?.ToLower() ?? "";
                if (routePattern.Contains("receipts/"))//Replace receipts with your route
                {
                    return true;
                }
            }
            return false;
        }
    }
}
