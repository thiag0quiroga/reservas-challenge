using Reservas.Domain.Exceptions;

namespace Reservas.Domain.ValueObjects;

public sealed class Cliente
{
    public string Nombre { get; }
    public string Email { get; }

    public Cliente(string nombre, string email)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del cliente es obligatorio");

        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("El email del cliente es obligatorio");

        Nombre = nombre;
        Email = email;
    }
}
