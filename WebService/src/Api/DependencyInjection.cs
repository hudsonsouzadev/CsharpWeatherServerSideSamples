namespace Api
{
    public static class DependencyInjection
    {
        public static WebApplicationBuilder AddWebServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddControllers();
            builder.Services.AddSwaggerConfiguration();
            builder.Services.AddCorsPolicyConfiguration(builder.Configuration);
            builder.Services.AddRateLimitConfiguration();

            return builder;
        }

    }

}
