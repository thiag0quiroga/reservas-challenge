namespace Reservas.Application.Reservas.Crear;

public sealed record CrearReservaCumpleanosCommand(
    string NombreCliente,
    string EmailCliente,
    DateTime FechaHora,
    int CantidadPersonas,
    int EdadCumpleanero,
    bool RequiereTorta
);
