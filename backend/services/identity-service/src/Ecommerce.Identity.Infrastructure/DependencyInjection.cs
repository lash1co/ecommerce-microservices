using Ecommerce.Identity.Application.Abstractions;
using Ecommerce.Identity.Infrastructure.Authentication;
using Ecommerce.Identity.Infrastructure.Outbox;
using Ecommerce.Identity.Infrastructure.Persistence;
using Ecommerce.BuildingBlocks.Messaging;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.Identity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<AdminUserOptions>(configuration.GetSection(AdminUserOptions.SectionName));
        services.Configure<OutboxOptions>(configuration.GetSection(OutboxOptions.SectionName));
        services.AddRabbitMqMessaging(configuration);

        services.AddDbContext<IdentityServiceDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("IdentityDatabase")));

        services
            .AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
            })
            .AddEntityFrameworkStores<IdentityServiceDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IUserAccountService, UserAccountService>();
        services.AddSingleton<JwtTokenFactory>();
        services.AddHostedService<OutboxPublisherWorker>();

        return services;
    }
}
