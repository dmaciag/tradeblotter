using Microsoft.AspNetCore.Http.Connections;
using TradeBlotter.Api.Hubs;
using TradeBlotter.Api.Interfaces;
using TradeBlotter.Api.Repositories;
using TradeBlotter.Api.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddScoped<ITradeRepository, TradeRepository>();
builder.Services.AddScoped<ITradeService, TradeService>();
builder.Services.AddTransient<ISqlDbService, SqlDbService>();
builder.Services.AddTransient<IPositionService, PositionService>();
builder.Services.AddSignalR();
builder.Services.AddOpenApi();

var app = builder.Build();

app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);

        if (context.Response.HasStarted)
        {
            throw;
        }

        context.Response.Clear();
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new { message = $"An exception occurred. Reason: {ex.Message}" });
    }
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "TradeBlotter API v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapHub<PositionHub>("/hubs/positions", options => options.Transports = HttpTransportType.WebSockets);
app.MapHub<TradeHub>("/hubs/trades", options => options.Transports = HttpTransportType.WebSockets);

app.Run();
