using Reservas.Domain.Repositories;
using Reservas.Domain.ValueObjects;

namespace Reservas.Application.Reservas.Buscar;

public sealed class BuscarReservasHandler
{
    private readonly IReservaRepository _repository;

    public BuscarReservasHandler(IReservaRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<BuscarReservasResponse>> HandleAsync(
        BuscarReservasQuery query)
    {
        var fecha = new FechaReserva(query.Fecha);

        var reservas = await _repository.ObtenerPorFechaAsync(fecha);

        return reservas.Select(r => new BuscarReservasResponse(
            r.Id,
            r.Cliente.Nombre,
            r.Cliente.Email,
            r.Fecha.Value,
            r.Horario.Hora,
            r.Horario.Hora,
            r.CantidadPersonas.Value,
            r.Tipo,
            r.Estado
        ));
    }
}
