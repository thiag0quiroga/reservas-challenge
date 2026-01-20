using System;
using Reservas.Domain.Entities;
using Reservas.Domain.Enums;
using Reservas.Domain.Exceptions;
using Reservas.Domain.Services;
using Reservas.Domain.ValueObjects;
using Xunit;

namespace Reservas.Domain.Tests.Entities;

public class ReservaTests
{
    private static Cliente ClienteValido()
        => new Cliente("Juan Perez", "juan@test.com");

    private static DateOnly FechaFutura()
        => DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    private static TimeOnly HoraValidaStandard()
        => new TimeOnly(20, 0);

    private static TimeOnly HoraValidaVip()
        => new TimeOnly(22, 0);

    #region Crear Reserva Standard

    [Fact]
    public void CrearReservaStandard_DatosValidos_EstadoPendiente()
    {
        // Act
        var reserva = Reserva.CrearStandard(
            ClienteValido(),
            FechaFutura(),
            HoraValidaStandard(),
            cantidadPersonas: 2
        );

        // Assert
        Assert.Equal(TipoReserva.Standard, reserva.Tipo);
        Assert.Equal(EstadoReserva.Pendiente, reserva.Estado);
        Assert.Equal(2, reserva.CantidadPersonas.Value);
    }

    [Fact]
    public void CrearReservaStandard_CantidadPersonasMayorA4_LanzaExcepcion()
    {
        Assert.Throws<DomainException>(() =>
            Reserva.CrearStandard(
                ClienteValido(),
                FechaFutura(),
                HoraValidaStandard(),
                cantidadPersonas: 5
            )
        );
    }

    #endregion

    #region Crear Reserva VIP

    [Fact]
    public void CrearReservaVip_DatosValidos_EstadoConfirmada()
    {
        // Arrange
        var disponibilidad = new DisponibilidadMesasServiceFake(true);

        // Act
        var reserva = Reserva.CrearVip(
            ClienteValido(),
            FechaFutura(),
            HoraValidaVip(),
            cantidadPersonas: 4,
            codigoVip: "VIP123",
            mesaPreferida: "Mesa 8",
            disponibilidad
        );

        // Assert
        Assert.Equal(TipoReserva.Vip, reserva.Tipo);
        Assert.Equal(EstadoReserva.Confirmada, reserva.Estado);
        Assert.NotNull(reserva.CodigoVip);
    }

    [Fact]
    public void CrearReservaVip_SinDisponibilidad_LanzaExcepcion()
    {
        var disponibilidad = new DisponibilidadMesasServiceFake(false);

        Assert.Throws<DomainException>(() =>
            Reserva.CrearVip(
                ClienteValido(),
                FechaFutura(),
                HoraValidaVip(),
                2,
                "VIP123",
                null,
                disponibilidad
            )
        );
    }

    #endregion

    #region Crear Reserva Cumpleaños

    [Fact]
    public void CrearReservaCumpleanos_DatosValidos_EstadoPendiente()
    {
        var reserva = Reserva.CrearCumpleanos(
            ClienteValido(),
            FechaFutura().AddDays(3),
            new TimeOnly(21, 0),
            cantidadPersonas: 8,
            edadCumpleanero: 30,
            requiereTorta: true
        );

        Assert.Equal(TipoReserva.Cumpleanos, reserva.Tipo);
        Assert.Equal(EstadoReserva.Pendiente, reserva.Estado);
        Assert.True(reserva.RequiereTorta);
    }

    [Fact]
    public void CrearReservaCumpleanos_ConTorta_MenosDe48Hs_LanzaExcepcion()
    {
        Assert.Throws<DomainException>(() =>
            Reserva.CrearCumpleanos(
                ClienteValido(),
                DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
                new TimeOnly(20, 0),
                6,
                10,
                requiereTorta: true
            )
        );
    }

    #endregion

    #region Confirmar Reserva

    [Fact]
    public void ConfirmarReserva_Pendiente_PasaAConfirmada()
    {
        var disponibilidad = new DisponibilidadMesasServiceFake(true);

        var reserva = Reserva.CrearStandard(
            ClienteValido(),
            FechaFutura(),
            HoraValidaStandard(),
            2
        );

        reserva.Confirmar(disponibilidad);

        Assert.Equal(EstadoReserva.Confirmada, reserva.Estado);
    }

    [Fact]
    public void ConfirmarReserva_NoPendiente_LanzaExcepcion()
    {
        var disponibilidad = new DisponibilidadMesasServiceFake(true);

        var reserva = Reserva.CrearVip(
            ClienteValido(),
            FechaFutura(),
            HoraValidaVip(),
            2,
            "VIP123",
            null,
            disponibilidad
        );

        Assert.Throws<DomainException>(() =>
            reserva.Confirmar(disponibilidad)
        );
    }

    #endregion

    #region Cancelar Reserva

    [Fact]
    public void CancelarReserva_Pendiente_CambiaEstadoYGuardaObservacion()
    {
        var reserva = Reserva.CrearStandard(
            ClienteValido(),
            FechaFutura(),
            HoraValidaStandard(),
            2
        );

        reserva.Cancelar("Cliente cancela");

        Assert.Equal(EstadoReserva.Cancelada, reserva.Estado);
        Assert.Equal("Cliente cancela", reserva.Observacion);
    }

    #endregion

    #region Marcar No Asistio

    [Fact]
    public void MarcarNoAsistio_Confirmada_CambiaEstado()
    {
        var disponibilidad = new DisponibilidadMesasServiceFake(true);

        var reserva = Reserva.CrearStandard(
            ClienteValido(),
            FechaFutura(),
            HoraValidaStandard(),
            2
        );

        reserva.Confirmar(disponibilidad);
        reserva.MarcarNoAsistio();

        Assert.Equal(EstadoReserva.NoAsistio, reserva.Estado);
    }

    [Fact]
    public void MarcarNoAsistio_NoConfirmada_LanzaExcepcion()
    {
        var reserva = Reserva.CrearStandard(
            ClienteValido(),
            FechaFutura(),
            HoraValidaStandard(),
            2
        );

        Assert.Throws<DomainException>(() =>
            reserva.MarcarNoAsistio()
        );
    }

    #endregion
}
