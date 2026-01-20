using Reservas.Domain.Exceptions;

namespace Reservas.Domain.ValueObjects;

public sealed class CodigoVip
{
    public string Value { get; }

    public CodigoVip(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length < 6)
            throw new DomainException("El código VIP debe tener al menos 6 caracteres");

        Value = value;
    }
}
