using FluentValidation;
using Serilog;
using StorePilot.Api.ExceptionHandling;
using StorePilot.Application.Dtos.People;
using StorePilot.Application.Dtos.Products;
using StorePilot.Application.Interfaces;
using StorePilot.Application.Validators.People;
using StorePilot.Application.Validators.Products;
using StorePilot.Infrastructure;
using StorePilot.Infrastructure.Data;
using StorePilot.Infrastructure.Services;
using StorePilot.Infrastructure.Settings;
using StorePilot.Infrastructure.Storage;

try
{
    var builder = WebApplication.CreateBuilder(args);
    var isTesting = builder.Environment.IsEnvironment("Testing");

    var loggerConfiguration = new LoggerConfiguration()
        .MinimumLevel.Information()
        .MinimumLevel.Override(
            "Microsoft",
            Serilog.Events.LogEventLevel.Warning)
        .Enrich.FromLogContext()
        .WriteTo.Console();

    AppDataPaths? appDataPaths = null;

    if (!isTesting)
    {
        appDataPaths = new AppDataPaths();

        loggerConfiguration.WriteTo.File(
            Path.Combine(appDataPaths.LogsDirectory, "storepilot-.log"),
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 30,
            outputTemplate:
                "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} " +
                "[{Level:u3}] {SourceContext} " +
                "{Message:lj}{NewLine}{Exception}");
    }

    Log.Logger = loggerConfiguration.CreateLogger();

    builder.Host.UseSerilog();

    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    builder.Services.AddControllers();
    builder.Services.AddOpenApi();

    if (!isTesting)
    {
        builder.Services.AddSingleton(appDataPaths!);
        builder.Services.AddSingleton<IStoreSettingsService, JsonStoreSettingsService>();

        builder.Services.AddInfrastructure(appDataPaths!.DatabasePath);
    }

    builder.Services.AddScoped<DatabaseInitializer>();

    builder.Services.AddScoped<IValidator<CreatePersonDto>, CreatePersonDtoValidator>();
    builder.Services.AddScoped<IValidator<UpdatePersonDto>, UpdatePersonDtoValidator>();

    builder.Services.AddScoped<IPeopleService, PeopleService>();

    builder.Services.AddScoped<IValidator<CreateProductDto>, CreateProductDtoValidator>();
    builder.Services.AddScoped<IValidator<UpdateProductDto>, UpdateProductDtoValidator>();

    builder.Services.AddScoped<IProductsService, ProductsService>();

    var app = builder.Build();

    app.UseExceptionHandler();

    if (appDataPaths is not null)
    {
        app.Logger.LogInformation(
            "StorePilot application data directory: {RootPath}", 
            appDataPaths.RootPath);
    }

    if (!isTesting)
    {
        await using var scope = app.Services.CreateAsyncScope();

        var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();

        await initializer.InitializeAsync();
    }

    app.UseStaticFiles();

    if (app.Environment.IsDevelopment())
        app.MapOpenApi();

    app.UseHttpMethodOverride();

    app.MapControllers();

    var indexPath = Path.Combine(
        app.Environment.WebRootPath ?? "wwwroot",
        "index.html");

    if (File.Exists(indexPath))
    {
        app.MapFallback(async context =>
        {
            if (context.Request.Method != HttpMethods.Get &&
                context.Request.Method != HttpMethods.Head)
            {
                context.Response.StatusCode =
                    StatusCodes.Status404NotFound;

                return;
            }

            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode =
                    StatusCodes.Status404NotFound;

                return;
            }

            context.Response.ContentType = "text/html";

            await context.Response.SendFileAsync(indexPath);
        });
    }

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "StorePilot terminated unexpectedly.");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}

public partial class Program;
