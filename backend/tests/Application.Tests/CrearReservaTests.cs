using Reservas.Application.Reservas.Crear;
using Reservas.Application.Tests.Fakes;
using Reservas.Domain.Enums;
using Reservas.Domain.Exceptions;
using Xunit;

namespace Reservas.Application.Tests;

public class CrearReservaTests
{
    [Fact]
    public async Task CrearReservaStandard_DatosValidos_GuardaReserva()
    {
        // Arrange
        var repo = new ReservaRepositoryFake();
        var disponibilidad = new DisponibilidadMesasServiceFake(true);

        var handler = new CrearReservaHandler(repo, disponibilidad);

        var command = new CrearReservaStandardCommand(
            NombreCliente: "Juan",
            EmailCliente: "juan@test.com",
            FechaHora: DateTime.Today.AddDays(1).AddHours(20),
            CantidadPersonas: 2
        );

        // Act
        var result = await handler.CrearStandardAsync(command);

        // Assert
        Assert.NotEqual(Guid.Empty, result.ReservaId);
        Assert.Single(repo.Data);

        var reserva = repo.Data.First();
        Assert.Equal(TipoReserva.Standard, reserva.Tipo);
        Assert.Equal(EstadoReserva.Pendiente, reserva.Estado);
    }

    [Fact]
    public async Task CrearReservaVip_SinDisponibilidad_LanzaExcepcion()
    {
        // Arrange
        var repo = new ReservaRepositoryFake();
        var disponibilidad = new DisponibilidadMesasServiceFake(false);

        var handler = new CrearReservaHandler(repo, disponibilidad);

        var command = new CrearReservaVipCommand(
            NombreCliente: "Ana",
            EmailCliente: "ana@test.com",
            FechaHora: DateTime.Today.AddDays(1).AddHours(21),
            CantidadPersonas: 2,
            CodigoVip: "VIP999",
            MesaPreferida: null
        );

        // Act + Assert
        await Assert.ThrowsAsync<DomainException>(() =>
            handler.CrearVipAsync(command)
        );
    }
}
