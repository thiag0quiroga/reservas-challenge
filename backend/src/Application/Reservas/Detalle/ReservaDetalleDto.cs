using Reservas.Domain.Enums;

namespace Reservas.Application.Reservas.Detalle;

public sealed class ReservaDetalleDto
{
    public Guid Id { get; init; }
    public string Nombre { get; init; } = default!;
    public string Email { get; init; } = default!;
    public TipoReserva Tipo { get; init; }
    public EstadoReserva Estado { get; init; }
    public DateOnly Fecha { get; init; }
    public TimeOnly Hora { get; init; }
    public int CantidadPersonas { get; init; }

    // VIP
    public string? CodigoVip { get; init; }
    public string? MesaPreferida { get; init; }

    // Cumpleaños
    public int? EdadCumpleanero { get; init; }
    public bool? RequiereTorta { get; init; }
}
