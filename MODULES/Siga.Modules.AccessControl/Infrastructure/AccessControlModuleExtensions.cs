using Microsoft.Extensions.DependencyInjection;
using Siga.Modules.AccessControl.Application.Interfaces;
using Siga.Modules.AccessControl.Infrastructure.Persistence;
using Siga.Modules.AccessControl.Infrastructure.Repositories;
using Siga.Modules.AccessControl.Infrastructure.Services;
using Siga.Shared.Kernel.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Siga.Modules.AccessControl.Infrastructure;

public static class AccessControlModuleExtensions
{
    public static IServiceCollection AddAccessControlModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AccessControlDbContext>(options =>
            options.UseOracle(configuration.GetConnectionString("Oracle")));

        services.AddScoped<IRepository<Domain.Entities.User>, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IAuthenticationService, SoapAuthenticationService>();
        services.AddScoped<IUserDeactivationService, UserDeactivationService>();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Application.Commands.CreateUserCommand).Assembly));

        return services;
    }
}
