using Reservas.Domain.Enums;

namespace Reservas.Application.Reservas.Buscar;

public sealed record BuscarReservasResponse(
    Guid Id,
    string ClienteNombre,
    string ClienteEmail,
    DateOnly Fecha,
    TimeOnly HoraInicio,
    TimeOnly HoraFin,
    int CantidadPersonas,
    TipoReserva Tipo,
    EstadoReserva Estado
);