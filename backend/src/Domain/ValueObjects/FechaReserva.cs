using Reservas.Domain.Exceptions;

namespace Reservas.Domain.ValueObjects;

public sealed class FechaReserva
{
    public DateOnly Value { get; }

    public FechaReserva(DateOnly value)
    {
        if (value < DateOnly.FromDateTime(DateTime.Today))
            throw new DomainException("No se puede reservar en una fecha pasada");

        Value = value;
    }

    public override bool Equals(object? obj)
        => obj is FechaReserva other && Value.Equals(other.Value);

    public override int GetHashCode() => Value.GetHashCode();
}
