using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace EnvironmentVariables.Framework
{
    public class EnvVarsMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly EnvVarsOptions _options;
        private readonly IEnvVarsService _envVarsService;
        private readonly IAuthorizationService _authorizationService;

        public EnvVarsMiddleware(
            RequestDelegate next, 
            IOptions<EnvVarsOptions> options,
            IEnvVarsService envVarsService,
            IAuthorizationService authorizationService = null)
        {
            _next = next;
            _options = options.Value;
            _envVarsService = envVarsService;
            _authorizationService = authorizationService;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.StartsWithSegments(_options.Path))
            {
                await HandleEnvVarsRequest(context);
                return;
            }

            await _next(context);
        }

        private async Task HandleEnvVarsRequest(HttpContext context)
        {
            try
            {
                // Check authorization if required
                if (_options.RequireAuthorization && _authorizationService != null)
                {
                    var authResult = await _authorizationService.AuthorizeAsync(
                        context.User, 
                        _options.AuthorizationPolicy);
                    
                    if (!authResult.Succeeded)
                    {
                        context.Response.StatusCode = 401;
                        await context.Response.WriteAsync("Unauthorized");
                        return;
                    }
                }

                var envVars = _envVarsService.GetEnvironmentVariables();
                var jsonOptions = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var response = new
                {
                    timestamp = DateTime.UtcNow,
                    environmentVariables = envVars,
                    count = envVars.Count
                };

                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(response, jsonOptions));
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync($"Error retrieving environment variables: {ex.Message}");
            }
        }
    }
}