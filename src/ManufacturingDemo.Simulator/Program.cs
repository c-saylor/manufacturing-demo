using ManufacturingDemo.Simulator;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<SimulatorOptions>(builder.Configuration.GetSection("Simulator"));

builder.Services.AddHttpClient<ManufacturingApiClient>((services, client) =>
{
    var settings = services.GetRequiredService<IOptions<SimulatorOptions>>().Value;
    client.BaseAddress = new Uri(settings.ApiBaseUrl);
});

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();