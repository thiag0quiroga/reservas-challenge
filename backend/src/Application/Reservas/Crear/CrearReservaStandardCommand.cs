namespace Reservas.Application.Reservas.Crear;

public sealed record CrearReservaStandardCommand(
    string NombreCliente,
    string EmailCliente,
    DateTime FechaHora,
    int CantidadPersonas
);
