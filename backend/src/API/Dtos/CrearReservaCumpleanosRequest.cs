namespace Reservas.Api.Dtos;

public sealed class CrearReservaCumpleanosRequest
{
    public string Nombre { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DateTime FechaHora { get; set; }
    public int CantidadPersonas { get; set; }
    public int EdadCumpleanero { get; set; }
    public bool RequiereTorta { get; set; }
}
