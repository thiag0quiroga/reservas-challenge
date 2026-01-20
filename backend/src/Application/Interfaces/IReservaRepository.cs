using Reservas.Domain.Entities;
using Reservas.Domain.ValueObjects;

namespace Reservas.Application.Interfaces;

public interface IReservaRepository
{
    Task<IEnumerable<Reserva>> ObtenerPorFechaAsync(FechaReserva fecha);
    Task GuardarAsync(Reserva reserva);
}
