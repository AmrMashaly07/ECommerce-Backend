using Application.Abstraction;
using Application.Abstraction.IRepositories;
using Application.Abstraction.Services;
using Infrastructure.Authentication;
using Infrastructure.BackgroundJobs;
using Infrastructure.OptionsSetup;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Interceptors;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Infrastructure;


public static class DependencyInjection
{

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<ConvertDomainEventToOutbuxInterceptors>();
        // Configure EF Core DbContext
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            var interceptor = sp.GetService<ConvertDomainEventToOutbuxInterceptors>();
            options.UseSqlServer(connectionString);
            options.AddInterceptors(interceptor!);
        });


        services.Scan(scan => scan

         .FromAssemblies(
           typeof(DependencyInjection).Assembly
            )
         .AddClasses(publicOnly: true)
         .AsImplementedInterfaces()
         .WithScopedLifetime());

        services.AddQuartz(configure =>
        {
            var jobKey = new JobKey(nameof(ProcessOutboxMessagesJob));
             configure.AddJob<ProcessOutboxMessagesJob>(opts=>opts.WithIdentity(jobKey));
                configure.AddTrigger(trigger => trigger.ForJob(jobKey)
                .WithSimpleSchedule(schedule => schedule.WithInterval(TimeSpan.FromSeconds(20)).RepeatForever()));
          
        });
        services.AddQuartzHostedService();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IJwtProvider, JwtProvider>();
        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, UserContext>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();
       
        services.ConfigureOptions<JwtOptionsSetup>();
        services.ConfigureOptions<JwtBearerOptionsSetup>();
        services.AddScoped<IPaymentService, FakePaymentService>();

        return services;
    }
  
}