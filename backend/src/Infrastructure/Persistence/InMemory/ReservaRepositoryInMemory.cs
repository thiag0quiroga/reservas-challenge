using Reservas.Domain.Entities;
using Reservas.Domain.Repositories;
using Reservas.Domain.ValueObjects;

namespace Reservas.Infrastructure;

public sealed class ReservaRepositoryInMemory : IReservaRepository
{
    private static readonly List<Reserva> _reservas = new();

    public Task GuardarAsync(Reserva reserva)
    {
        _reservas.Add(reserva);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<Reserva>> ObtenerPorFechaAsync(FechaReserva fecha)
    {
        var result = _reservas
            .Where(r => r.Fecha.Equals(fecha))
            .AsEnumerable();

        return Task.FromResult(result);
    }

    public Task<Reserva?> ObtenerPorIdAsync(Guid id)
    {
        var reserva = _reservas.FirstOrDefault(r => r.Id == id);
        return Task.FromResult(reserva);
    }
}
