namespace Reservas.Api.Dtos;

public sealed class CrearReservaVipRequest
{
    public string Nombre { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DateTime FechaHora { get; set; }
    public int CantidadPersonas { get; set; }
    public string CodigoVip { get; set; } = default!;
    public string? MesaPreferida { get; set; }
}
