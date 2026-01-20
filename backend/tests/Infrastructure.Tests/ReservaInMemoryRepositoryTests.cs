using FluentAssertions;
using Reservas.Domain.Entities;
using Reservas.Domain.ValueObjects;
using Reservas.Infrastructure.Persistence.InMemory;

namespace Reservas.Infrastructure.Tests;

public class ReservaInMemoryRepositoryTests
{
    [Fact]
    public async Task Deberia_guardar_y_recuperar_reserva()
    {
        var repo = new ReservaInMemoryRepository();

        var fecha = new FechaReserva(DateOnly.FromDateTime(DateTime.Today.AddDays(1)));

        var reserva = new Reserva(
            fecha,
            new Horario(new TimeOnly(10, 0), new TimeOnly(11, 0)),
            new Cliente("Test", "test@mail.com"),
            Enumerable.Empty<Reserva>()
        );

        await repo.GuardarAsync(reserva);

        var result = await repo.ObtenerPorFechaAsync(fecha);

        result.Should().ContainSingle();
    }
}
