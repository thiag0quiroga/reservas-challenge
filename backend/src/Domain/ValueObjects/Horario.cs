using Reservas.Domain.Exceptions;

namespace Reservas.Domain.ValueObjects;

public sealed class Horario
{
    public TimeOnly Hora { get; }

    private Horario(TimeOnly hora)
    {
        Hora = hora;
    }

    public static Horario CrearStandard(TimeOnly hora)
    {
        if (hora < new TimeOnly(19, 0) || hora > new TimeOnly(23, 30))
            throw new DomainException("El horario permitido es entre 19:00 y 23:30");

        return new Horario(hora);
    }

    public static Horario CrearVip(TimeOnly hora)
    {
        if (hora < new TimeOnly(12, 0) && hora > new TimeOnly(1, 0))
            throw new DomainException("El horario permitido para VIP es entre 12:00 y 01:00");

        return new Horario(hora);
    }

    public static Horario CrearCumpleanos(TimeOnly hora)
    {
        if (hora > new TimeOnly(23, 0))
            throw new DomainException("Las reservas de cumpleaños son hasta las 23:00");

        return new Horario(hora);
    }
}
