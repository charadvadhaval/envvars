using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;

namespace EnvironmentVariables.Framework
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddEnvVars(this IServiceCollection services)
        {
            return services.AddEnvVars(options => { });
        }

        public static IServiceCollection AddEnvVars(
            this IServiceCollection services, 
            Action<EnvVarsOptions> configureOptions)
        {
            services.Configure(configureOptions);
            services.AddSingleton<IEnvVarsService, EnvVarsService>(provider =>
            {
                var options = provider.GetRequiredService<IOptions<EnvVarsOptions>>().Value;
                return new EnvVarsService(options);
            });

            // Add default authorization policy if none exists
            services.AddAuthorizationBuilder()
                .AddPolicy("EnvVarsPolicy", policy => policy.RequireAuthenticatedUser());

            return services;
        }
    }

    public static class ApplicationBuilderExtensions
    {
        public static IApplicationBuilder UseEnvVars(this IApplicationBuilder app)
        {
            return app.UseMiddleware<EnvVarsMiddleware>();
        }
    }
}