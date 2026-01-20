using Microsoft.Extensions.DependencyInjection;
using Reservas.Domain.Repositories;

namespace Reservas.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddSingleton<IReservaRepository, ReservaRepositoryInMemory>();
        return services;
    }
}
