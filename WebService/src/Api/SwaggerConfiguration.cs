using Microsoft.OpenApi;

namespace Api
{
    public static class SwaggerConfigurations
    {
        public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddOpenApi(options =>
            {
                options.ShouldInclude = description =>
                    description.ActionDescriptor.RouteValues.TryGetValue("controller", out var controller)
                    && controller == "WeatherForecast";

                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    document.Info = new OpenApiInfo
                    {
                        Version = "v1",
                        Title = "Weather Forecast API",
                        Description = "Provides weather forecasts."
                    };
                    return Task.CompletedTask;
                });
            });

            return services;
        }

        public static WebApplication UseSwaggerApp(this WebApplication app)
        {
            app.MapOpenApi("/swagger/{documentName}/swagger.json");
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Weather Forecast API v1");
                options.RoutePrefix = "swagger";
            });

            return app;
        }
    }
}
