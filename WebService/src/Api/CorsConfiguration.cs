using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Api
{
    public static class CorsConfigurations
    {
        public const string DefaultPolicy = "Default";

        public static IServiceCollection AddCorsPolicyConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            var allowedOrigins =
                configuration
                .GetSection("Cors:AllowedOrigins")
                .Get<string[]>()
                ?? [];

            allowedOrigins = allowedOrigins
                .Where(origin => !string.IsNullOrWhiteSpace(origin))
                .Select(origin => origin.Trim())
                .ToArray();

            services.AddCors(options =>
            {
                options.AddPolicy(DefaultPolicy, policy =>
                {
                    if (allowedOrigins.Contains("*"))
                    {
                        policy
                            .AllowAnyOrigin()
                            .AllowAnyMethod()
                            .AllowAnyHeader();

                        return;
                    }

                    if (allowedOrigins.Length > 0)
                    {
                        policy
                            .WithOrigins(allowedOrigins)
                            .AllowCredentials()
                            .AllowAnyMethod()
                            .AllowAnyHeader();
                    }
                });
            });

            return services;
        }
    }
}