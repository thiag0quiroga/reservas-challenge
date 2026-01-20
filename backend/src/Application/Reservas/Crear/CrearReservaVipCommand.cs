namespace Reservas.Application.Reservas.Crear;

public sealed record CrearReservaVipCommand(
    string NombreCliente,
    string EmailCliente,
    DateTime FechaHora,
    int CantidadPersonas,
    string CodigoVip,
    string? MesaPreferida
);
