using System.Reflection;
using DockerApp.src.Common.Behaviors;
using DockerApp.src.Configrations;
using DockerApp.src.Filters;
using DockerApp.src.Middlewares;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using DockerApp.src.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace DockerApp;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
        builder.Host.ConfigureContainer<ContainerBuilder>(container =>
        {
            container.RegisterModule<ApplicationModule>();
        });
        builder.Services.AddAuthentication();
        builder.Services.AddAuthorization();
        builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddMediatR(options =>
        {
            options.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

            options.AddOpenBehavior(typeof(TransactionBehavior<,>));

        });

        builder.Services.AddControllersWithViews(options =>
        {
            options.Filters.Add<UserInfoFilter>();
            options.Filters.Add<CancellationTokenFilter>();
        });
        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<Context>();
            await db.Database.MigrateAsync();
            await DatabaseSeeder.SeedAsync(db);
        }
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        // app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();
        app.UseMiddleware<GlobalErrorHandlerMiddleware>();
        // app.UseMiddleware<TransactionMiddleware>();
        // app.UseMiddleware<TimeOutMiddleware>();


        app.MapControllers();

        app.Run();
    }
}