using Reservas.Domain.Exceptions;
using Reservas.Domain.Repositories;
using Reservas.Domain.Services;

namespace Reservas.Application.Reservas.Confirmar;

public sealed class ConfirmarReservaHandler
{
    private readonly IReservaRepository _repository;
    private readonly IDisponibilidadMesasService _disponibilidad;

    public ConfirmarReservaHandler(
        IReservaRepository repository,
        IDisponibilidadMesasService disponibilidad)
    {
        _repository = repository;
        _disponibilidad = disponibilidad;
    }

    public async Task<ConfirmarReservaResult> HandleAsync(ConfirmarReservaCommand command)
    {
        var reserva = await _repository.ObtenerPorIdAsync(command.ReservaId);

        if (reserva is null)
            throw new DomainException("La reserva no existe");

        reserva.Confirmar(_disponibilidad);

        await _repository.GuardarAsync(reserva);

        return new ConfirmarReservaResult(reserva.Id);
    }
}
