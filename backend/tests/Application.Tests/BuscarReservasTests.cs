using Reservas.Application.Reservas.Buscar;
using Reservas.Application.Tests.Fakes;
using Reservas.Domain.Entities;
using Reservas.Domain.ValueObjects;
using Xunit;

namespace Reservas.Application.Tests;

public class BuscarReservasTests
{
    [Fact]
    public async Task BuscarReservas_PorFecha_RetornaResultados()
    {
        // Arrange
        var repo = new ReservaRepositoryFake();
        var handler = new BuscarReservasHandler(repo);

        var fecha = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        var reserva = Reserva.CrearStandard(
            new Cliente("Juan", "juan@test.com"),
            fecha,
            new TimeOnly(20, 0),
            2
        );

        await repo.GuardarAsync(reserva);

        var query = new BuscarReservasQuery(
            Fecha: fecha
        );

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        Assert.Single(result);
    }
}
