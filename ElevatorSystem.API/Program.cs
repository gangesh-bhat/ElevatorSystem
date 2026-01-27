using Asp.Versioning;
using ElevatorSystem.API.Middlewares;
using ElevatorSystem.API.Models;
using ElevatorSystem.API.Services;
using ElevatorSystem.Domain;
using ElevatorSystem.Services;
using ElevatorSystem.Services.Interfaces;
using ElevatorSystem.Services.Logging;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

builder.Services.Configure<ApiKeySettings>(builder.Configuration.GetSection("ApiKeySettings"));
builder.Services.Configure<ElevatorSettings>(builder.Configuration.GetSection("ElevatorSettings"));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        {
               options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

builder.Services.AddSingleton<IRequestService, RequestService>();

// Scheduler strategy from config
builder.Services.AddSingleton<IScheduler>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<ElevatorSettings>>().Value;
    return settings.SchedulerStrategy switch
    {
        "Hybrid" => new HybridScheduler(settings),
        "RoundRobin" => new RoundRobinScheduler(),
        _ => new HybridScheduler(settings)
    };
});

// Elevators list built from config
builder.Services.AddSingleton<IEnumerable<Elevator>>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<ElevatorSettings>>().Value;
    return Enumerable.Range(1, settings.NoOfElevators)
        .Select(id => new Elevator(id, settings))
        .ToList();
});

builder.Services.AddSingleton<ISchedulerService, SchedulerService>();

builder.Services.AddSingleton<ILoggingService, ConsoleLoggingService>();

builder.Services.AddSingleton<IElevatorGroup, ElevatorGroup>();

builder.Services.AddSignalR();

builder.Services.AddSingleton<IElevatorNotifier, ElevatorHubNotifier>();

builder.Services.AddHostedService<ElevatorWorkerService>();

builder.Services.AddTransient<ExceptionMiddleware>();

builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;

    options.ApiVersionReader = ApiVersionReader.Combine(
            new UrlSegmentApiVersionReader());
}).AddApiExplorer(options => {
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Elevator API", Version = "v1" });

    // Add API Key definition
    c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Description = "API Key needed to access the endpoints. Use the value from appsettings.json",
        In = ParameterLocation.Header,
        Name = "X-Api-Key",   // must match your middleware header name
        Type = SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                },
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowElevatorUIClient",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") // Elevator Angular UI
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseCors("AllowElevatorUIClient");

app.UseMiddleware<ApiKeyAuthMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapHub<ElevatorHub>("/elevatorHub");

app.Run();
