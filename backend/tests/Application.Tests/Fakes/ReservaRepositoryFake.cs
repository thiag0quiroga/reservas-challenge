using Reservas.Domain.Entities;
using Reservas.Domain.Repositories;
using Reservas.Domain.ValueObjects;

namespace Reservas.Application.Tests.Fakes;

public sealed class ReservaRepositoryFake : IReservaRepository
{
    private readonly List<Reserva> _reservas = new();

    public Task GuardarAsync(Reserva reserva)
    {
        _reservas.Add(reserva);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<Reserva>> ObtenerPorFechaAsync(FechaReserva fecha)
    {
        var result = _reservas
            .Where(r => r.Fecha.Equals(fecha));

        return Task.FromResult(result);
    }

    public Task<Reserva?> ObtenerPorIdAsync(Guid id)
    {
        return Task.FromResult(
            _reservas.FirstOrDefault(r => r.Id == id)
        );
    }

    public IReadOnlyCollection<Reserva> Data => _reservas;
}
