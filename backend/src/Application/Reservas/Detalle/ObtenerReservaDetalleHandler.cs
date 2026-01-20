using Reservas.Domain.Exceptions;
using Reservas.Domain.Repositories;

namespace Reservas.Application.Reservas.Detalle;

public sealed class ObtenerReservaDetalleHandler
{
    private readonly IReservaRepository _repository;

    public ObtenerReservaDetalleHandler(IReservaRepository repository)
    {
        _repository = repository;
    }

    public async Task<ReservaDetalleDto> HandleAsync(ObtenerReservaDetalleQuery query)
    {
        var reserva = await _repository.ObtenerPorIdAsync(query.ReservaId);

        if (reserva is null)
            throw new DomainException("Reserva no encontrada");

        return new ReservaDetalleDto
        {
            Id = reserva.Id,
            Nombre = reserva.Cliente.Nombre,
            Email = reserva.Cliente.Email,
            Tipo = reserva.Tipo,
            Estado = reserva.Estado,
            Fecha = reserva.Fecha.Value,
            Hora = reserva.Horario.Hora,
            CantidadPersonas = reserva.CantidadPersonas.Value,

            CodigoVip = reserva.CodigoVip?.Value,
            MesaPreferida = reserva.MesaPreferida,

            EdadCumpleanero = reserva.EdadCumpleanero,
            RequiereTorta = reserva.EdadCumpleanero.HasValue
                ? reserva.RequiereTorta
                : null
        };
    }
}