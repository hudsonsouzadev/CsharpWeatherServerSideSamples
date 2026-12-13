using Api;

var builder = WebApplication.CreateBuilder(args);

builder.AddWebServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerApp();
} 

else if (app.Environment.IsProduction())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseHttpsRedirection();
app.UseRouting();
app.UseCors(CorsConfigurations.DefaultPolicy);
app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();

app.Run();
