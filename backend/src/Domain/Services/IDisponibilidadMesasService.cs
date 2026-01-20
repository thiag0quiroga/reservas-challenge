namespace Reservas.Domain.Services;

public interface IDisponibilidadMesasService
{
    bool HayDisponibilidad(DateOnly fecha);
}


