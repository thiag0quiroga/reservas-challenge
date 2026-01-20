using Reservas.Domain.Entities;
using Reservas.Domain.Repositories;
using Reservas.Domain.Services;
using Reservas.Domain.ValueObjects;

namespace Reservas.Application.Reservas.Crear;

public sealed class CrearReservaHandler
{
    private readonly IReservaRepository _repository;
    private readonly IDisponibilidadMesasService _disponibilidad;

    public CrearReservaHandler(
        IReservaRepository repository,
        IDisponibilidadMesasService disponibilidad)
    {
        _repository = repository;
        _disponibilidad = disponibilidad;
    }

    // 🟢 STANDARD
    public async Task<CrearReservaResult> CrearStandardAsync(
        CrearReservaStandardCommand command)
    {
        var cliente = new Cliente(
            command.NombreCliente,
            command.EmailCliente);

        var fecha = DateOnly.FromDateTime(command.FechaHora);
        var hora = TimeOnly.FromDateTime(command.FechaHora);

        var reserva = Reserva.CrearStandard(
            cliente,
            fecha,
            hora,
            command.CantidadPersonas);

        await _repository.GuardarAsync(reserva);

        return new CrearReservaResult(reserva.Id);
    }

    // 🟣 VIP
    public async Task<CrearReservaResult> CrearVipAsync(
        CrearReservaVipCommand command)
    {
        var cliente = new Cliente(
            command.NombreCliente,
            command.EmailCliente);

        var fecha = DateOnly.FromDateTime(command.FechaHora);
        var hora = TimeOnly.FromDateTime(command.FechaHora);

        var reserva = Reserva.CrearVip(
            cliente,
            fecha,
            hora,
            command.CantidadPersonas,
            command.CodigoVip,
            command.MesaPreferida,
            _disponibilidad);

        await _repository.GuardarAsync(reserva);

        return new CrearReservaResult(reserva.Id);
    }

    // 🎂 CUMPLEAÑOS
    public async Task<CrearReservaResult> CrearCumpleanosAsync(
        CrearReservaCumpleanosCommand command)
    {
        var cliente = new Cliente(
            command.NombreCliente,
            command.EmailCliente);

        var fecha = DateOnly.FromDateTime(command.FechaHora);
        var hora = TimeOnly.FromDateTime(command.FechaHora);

        var reserva = Reserva.CrearCumpleanos(
            cliente,
            fecha,
            hora,
            command.CantidadPersonas,
            command.EdadCumpleanero,
            command.RequiereTorta);

        await _repository.GuardarAsync(reserva);

        return new CrearReservaResult(reserva.Id);
    }
}
