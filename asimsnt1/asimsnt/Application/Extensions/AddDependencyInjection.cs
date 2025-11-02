using asimnt.Application.onverters;

namespace asimnt.Application.Extensions;


public static class AddDependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddUserService();

        return services;
    }
}
