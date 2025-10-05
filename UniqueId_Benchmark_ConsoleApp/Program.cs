using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UniqueId_Benchmark_ConsoleApp.Data;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddDbContext<AppDbContext>(opt =>
        {
            opt.UseSqlServer(context.Configuration.GetConnectionString("Database"));
        });
        services.AddTransient<BenchmarkClass>();
        services.AddSingleton<ISnowFlakeService, SnowflakeServices>();
    }).Build();

var config = DefaultConfig.Instance
    .WithOptions(ConfigOptions.DisableOptimizationsValidator);
BenchmarkRunner.Run<BenchmarkClass>(config);

//await new BenchmarkClass().SnowFlake();

