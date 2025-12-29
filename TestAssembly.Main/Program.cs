using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TestAssembly.Main.Attributes;
using TestAssembly.Main.Enums;
using TestAssembly.Main.Services;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((ctx, services) =>
    {
        services.AddSingleton<ServicesHandler>();

        var servicesHandler = new ServicesHandler();
        servicesHandler.AddServicesAsync(services);
    })
    .Build();

var scope = host.Services.CreateScope();

var testScoped = scope.ServiceProvider.GetRequiredService<TestService>();
var testSingleton = scope.ServiceProvider.GetRequiredService<TestServiceSingleton>();
var taka = scope.ServiceProvider.GetRequiredService<TakaService>();

await host.RunAsync();

class ServicesHandler
{
    public async void AddServicesAsync(IServiceCollection services)
    {
        var assembly = Assembly.GetAssembly(typeof(Program))
            ?? throw new Exception("Assembly for Program not found");

        foreach (var type in assembly.GetTypes())
        {
            var name = type.Name;
            var attr = type.GetCustomAttribute<ServiceAttribute>();

            if (attr is null) continue;

            switch (attr.ServiceType)
            {
                case ServiceType.Scoped:
                    {
                        services.AddScoped(type);
                        Console.WriteLine($"{name} injected as scoped");
                        break;
                    }
                    ;
                case ServiceType.Singleton:
                    {
                        services.AddSingleton(type);
                        Console.WriteLine($"{name} injected as singleton");
                        break;
                    }
            }
        }
    }
}