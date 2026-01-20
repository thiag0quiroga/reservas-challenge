using Reservas.Domain.Exceptions;
using Reservas.Domain.Repositories;

namespace Reservas.Application.Reservas.Cancelar;

public sealed class CancelarReservaHandler
{
    private readonly IReservaRepository _repository;

    public CancelarReservaHandler(IReservaRepository repository)
    {
        _repository = repository;
    }

    public async Task<CancelarReservaResult> HandleAsync(CancelarReservaCommand command)
    {
        var reserva = await _repository.ObtenerPorIdAsync(command.ReservaId);

        if (reserva is null)
            throw new DomainException("La reserva no existe");

        reserva.Cancelar(command.Observacion);

        await _repository.GuardarAsync(reserva);

        return new CancelarReservaResult(reserva.Id);
    }
}
