using asimnt.Domain.Repositories;
using asimnt.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace asimnt.Infrastructure.Extentions;

public static class InfrastructureConfigurations
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}
