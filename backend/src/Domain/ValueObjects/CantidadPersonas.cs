using Reservas.Domain.Enums;
using Reservas.Domain.Exceptions;

namespace Reservas.Domain.ValueObjects;

public sealed class CantidadPersonas
{
    public int Value { get; }

    public CantidadPersonas(int cantidad, TipoReserva tipo)
    {
        if (cantidad <= 0)
            throw new DomainException("La cantidad de personas debe ser mayor a cero");

        if (tipo == TipoReserva.Standard && (cantidad < 1 || cantidad > 4))
            throw new DomainException("La reserva estándar permite entre 1 y 4 personas");

        if (tipo == TipoReserva.Cumpleanos && (cantidad < 5 || cantidad > 12))
            throw new DomainException("La reserva de cumpleaños permite entre 5 y 12 personas");

        Value = cantidad;
    }
}
