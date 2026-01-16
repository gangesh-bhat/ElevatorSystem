using ElevatorSystem.Domain;
using ElevatorSystem.Services;
using ElevatorSystem.Services.Interfaces;
using ElevatorSystem.Services.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;

var builder = Host.CreateApplicationBuilder(args);

// Bind configuration
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
builder.Services.Configure<ElevatorSettings>(builder.Configuration.GetSection("ElevatorSettings"));

builder.Services.AddSingleton<ILoggingService, ConsoleLoggingService>();
//builder.Services.AddSingleton<IElevatorServiceFactory, ElevatorServiceFactory>();
builder.Services.AddSingleton<IRequestService, RequestService>();

// Scheduler strategy from config
builder.Services.AddSingleton<IScheduler>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<ElevatorSettings>>().Value;
    return settings.SchedulerStrategy switch
    {
        "Hybrid" => new HybridScheduler(settings),
        "RoundRobin" => new RoundRobinScheduler(),
        _ => new NearestElevatorScheduler()
    };
});

// Elevators list built from config
builder.Services.AddSingleton<IList<Elevator>>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<ElevatorSettings>>().Value;
    return Enumerable.Range(1, settings.NoOfElevators)
        .Select(id => new Elevator(id, settings))
        .ToList();
});

// SchedulerService reusable anywhere
builder.Services.AddSingleton<ISchedulerService>(sp =>
{
    var scheduler = sp.GetRequiredService<IScheduler>();
    var elevators = sp.GetRequiredService<IList<Elevator>>();
    return new SchedulerService(scheduler, elevators);
});

// ElevatorGroup depends on ISchedulerService + elevators + factory
builder.Services.AddSingleton<ElevatorGroup>(sp =>
{
    var elevators = sp.GetRequiredService<IList<Elevator>>();
    var schedulerService = sp.GetRequiredService<ISchedulerService>();
    var request = sp.GetRequiredService<IRequestService>();
    return new ElevatorGroup(elevators, schedulerService, request);
});

builder.Services.AddSingleton<ElevatorSimulation>();

var app = builder.Build();

// Run simulation
var simulation = app.Services.GetRequiredService<ElevatorSimulation>();

await simulation.RunAsync();