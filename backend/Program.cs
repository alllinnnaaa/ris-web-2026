using backend.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрация сервиса заявок
builder.Services.AddSingleton<ITicketService, TicketService>();

// Обработка ошибок валидации: 400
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

// Безопасная обработка неожиданных ошибок: 500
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

// Проверка работоспособности сервера
app.MapGet("/health", () => Results.Ok("ok"));

// Информация о приложении
app.MapGet("/info", (
    IWebHostEnvironment env,
    ITicketService service) => Results.Ok(new
    {
        app = "Energy anomalies API",
        environment = env.EnvironmentName,
        version = "ЛР8",
        service = service.Name
    }));

app.MapControllers();

app.Run();