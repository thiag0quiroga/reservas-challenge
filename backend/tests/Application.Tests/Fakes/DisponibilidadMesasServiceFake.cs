using Reservas.Domain.Services;

namespace Reservas.Application.Tests.Fakes;

public sealed class DisponibilidadMesasServiceFake : IDisponibilidadMesasService
{
    private readonly bool _disponible;

    public DisponibilidadMesasServiceFake(bool disponible)
    {
        _disponible = disponible;
    }

    public bool HayDisponibilidad(DateOnly fecha)
        => _disponible;
}
