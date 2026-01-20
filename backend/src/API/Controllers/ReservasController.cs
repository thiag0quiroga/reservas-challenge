using Microsoft.AspNetCore.Mvc;
using Reservas.Api.Dtos;
using Reservas.Application.Reservas.Crear;
using Reservas.Application.Reservas.Buscar;
using Reservas.Application.Reservas.Detalle;

namespace Reservas.Api.Controllers;

[ApiController]
[Route("reservas")]
public class ReservasController : ControllerBase
{
private readonly ObtenerReservaDetalleHandler _detalleHandler;
private readonly CrearReservaHandler _handler;

public ReservasController(
    CrearReservaHandler crearHandler,
    ObtenerReservaDetalleHandler detalleHandler)
{
    _handler = crearHandler;
    _detalleHandler = detalleHandler;
}

    // 🟢 RESERVA STANDARD
    [HttpPost("standard")]
    public async Task<IActionResult> CrearStandard(
        [FromBody] CrearReservaStandardRequest request)
    {
        var command = new CrearReservaStandardCommand(
            request.Nombre,
            request.Email,
            request.FechaHora,
            request.CantidadPersonas
        );

        var result = await _handler.CrearStandardAsync(command);

        return CreatedAtAction(
            nameof(CrearStandard),
            new { id = result.ReservaId },
            result);
    }

    // 🟣 RESERVA VIP
    [HttpPost("vip")]
    public async Task<IActionResult> CrearVip(
        [FromBody] CrearReservaVipRequest request)
    {
        var command = new CrearReservaVipCommand(
            request.Nombre,
            request.Email,
            request.FechaHora,
            request.CantidadPersonas,
            request.CodigoVip,
            request.MesaPreferida
        );

        var result = await _handler.CrearVipAsync(command);

        return CreatedAtAction(
            nameof(CrearVip),
            new { id = result.ReservaId },
            result);
    }

    // 🎂 RESERVA CUMPLEAÑOS
    [HttpPost("cumpleanos")]
    public async Task<IActionResult> CrearCumpleanos(
        [FromBody] CrearReservaCumpleanosRequest request)
    {
        var command = new CrearReservaCumpleanosCommand(
            request.Nombre,
            request.Email,
            request.FechaHora,
            request.CantidadPersonas,
            request.EdadCumpleanero,
            request.RequiereTorta
        );

        var result = await _handler.CrearCumpleanosAsync(command);

        return CreatedAtAction(
            nameof(CrearCumpleanos),
            new { id = result.ReservaId },
            result);
    }

    // 🔍 Buscar reservas por fecha
[HttpGet]
public async Task<IActionResult> BuscarReservas(
    [FromQuery] BuscarReservasRequest request,
    [FromServices] BuscarReservasHandler handler)
{
    var query = new BuscarReservasQuery(request.Fecha);

    var result = await handler.HandleAsync(query);

    return Ok(result);
}

[HttpGet("{id:guid}")]
public async Task<IActionResult> ObtenerDetalle(Guid id)
{
    var query = new ObtenerReservaDetalleQuery(id);
    var result = await _detalleHandler.HandleAsync(query);

    return Ok(result);
}
}
