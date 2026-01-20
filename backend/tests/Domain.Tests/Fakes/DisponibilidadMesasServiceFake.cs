using Reservas.Domain.Services;

namespace Reservas.Domain.Tests;

public sealed class DisponibilidadMesasServiceFake : IDisponibilidadMesasService
{
    private readonly bool _hayDisponibilidad;

    public DisponibilidadMesasServiceFake(bool hayDisponibilidad)
    {
        _hayDisponibilidad = hayDisponibilidad;
    }

    public bool HayDisponibilidad(DateOnly fecha)
        => _hayDisponibilidad;
}