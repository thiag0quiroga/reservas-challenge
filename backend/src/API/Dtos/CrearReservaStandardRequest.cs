namespace Reservas.Api.Dtos;

public sealed class CrearReservaStandardRequest
{
    public string Nombre { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DateTime FechaHora { get; set; }
    public int CantidadPersonas { get; set; }
}

