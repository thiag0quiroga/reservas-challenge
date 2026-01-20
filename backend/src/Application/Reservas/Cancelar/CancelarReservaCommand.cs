namespace Reservas.Application.Reservas.Cancelar;

public sealed record CancelarReservaCommand(
    Guid ReservaId,
    string Observacion
);
