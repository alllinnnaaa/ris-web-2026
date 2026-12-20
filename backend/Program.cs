
using backend.Data;
using backend.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Подключение PostgreSQL через локальные User Secrets
var connectionString = builder.Configuration
    .GetConnectionString("Default");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Сервис заявок работает с базой данных
builder.Services.AddScoped<ITicketService, TicketService>();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var error = context.ModelState
            .FirstOrDefault(x => x.Value?.Errors.Count > 0);

        var message = error.Value?.Errors.First().ErrorMessage
            ?? "Некорректные данные запроса";

        return new BadRequestObjectResult(new
        {
            error = message,
            field = error.Key
        });
    };
});

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var logger = context.RequestServices
            .GetRequiredService<ILogger<Program>>();

        var exception = context.Features
            .Get<IExceptionHandlerFeature>()?.Error;

        logger.LogError(
            exception,
            "Unhandled API error; path={Path}; error={ErrorType}",
            context.Request.Path,
            exception?.GetType().Name ?? "Unknown"
        );

        context.Response.StatusCode = 500;

        await context.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = 500,
                Title = "Внутренняя ошибка сервера",
                Detail = "Не удалось выполнить запрос. Повторите попытку позже."
            }
        );
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => Results.Ok("ok"));

app.MapGet("/info", (
    IWebHostEnvironment env,
    ITicketService service) => Results.Ok(new
    {
        app = "Energy anomalies API",
        environment = env.EnvironmentName,
        version = "ЛР 10",
        service = service.Name
    }));

app.MapControllers();

app.Run();
