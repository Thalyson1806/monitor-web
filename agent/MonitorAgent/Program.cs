using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MonitorAgent;
using MonitorAgent.Models;
using MonitorAgent.Services;
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File("logs/agent-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7)
    .CreateLogger();

try
{
    Log.Information("Starting MonitorAgent");

    var builder = Host.CreateApplicationBuilder(args);
    builder.Services.AddSerilog();

    builder.Services.Configure<AgentConfig>(builder.Configuration.GetSection("Agent"));

    builder.Services.AddHttpClient<ApiClient>((sp, client) =>
    {
        var config = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<AgentConfig>>().Value;
        client.BaseAddress = new Uri(config.ApiBaseUrl);
        client.Timeout = TimeSpan.FromSeconds(30);
    });

    builder.Services.AddSingleton<MetricsCollector>();
    builder.Services.AddScoped<RegistrationService>();
    builder.Services.AddHostedService<Worker>();

#if WINDOWS
    builder.Services.AddWindowsService(opts => opts.ServiceName = "MonitorAgent");
#elif LINUX
    builder.Services.UseSystemd();
#endif

    var host = builder.Build();
    await host.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "MonitorAgent terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}
