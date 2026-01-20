using Reservas.Domain.Services;

namespace Reservas.Infrastructure;

public sealed class DisponibilidadMesasServiceFake : IDisponibilidadMesasService
{
    public bool HayDisponibilidad(DateOnly fecha)
    {
        // Por ahora siempre hay mesas
        return true;
    }
}
