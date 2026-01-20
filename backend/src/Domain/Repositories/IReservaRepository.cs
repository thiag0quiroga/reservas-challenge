using Reservas.Domain.Entities;
using Reservas.Domain.ValueObjects;

namespace Reservas.Domain.Repositories;

public interface IReservaRepository
{
    Task<Reserva?> ObtenerPorIdAsync(Guid id);
    Task<IEnumerable<Reserva>> ObtenerPorFechaAsync(FechaReserva fecha);
    Task GuardarAsync(Reserva reserva);
}

