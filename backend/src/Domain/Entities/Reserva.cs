using Reservas.Domain.Enums;
using Reservas.Domain.Exceptions;
using Reservas.Domain.Services;
using Reservas.Domain.ValueObjects;

namespace Reservas.Domain.Entities;

public sealed class Reserva
{
    public Guid Id { get; private set; }
    public Cliente Cliente { get; private set; } = null!;
    public FechaReserva Fecha { get; private set; } = null!;
    public Horario Horario { get; private set; } = null!;
    public CantidadPersonas CantidadPersonas { get; private set; } = null!;

    public TipoReserva Tipo { get; private set; }
    public EstadoReserva Estado { get; private set; }

    // Datos opcionales según tipo
    public CodigoVip? CodigoVip { get; private set; }
    public string? MesaPreferida { get; private set; }
    public int? EdadCumpleanero { get; private set; }
    public bool RequiereTorta { get; private set; }
    public string? Observacion { get; private set; }

    private Reserva() { }

    // ───────────────────────────────
    // 🟢 RESERVA STANDARD
    // ───────────────────────────────
    public static Reserva CrearStandard(
        Cliente cliente,
        DateOnly fecha,
        TimeOnly hora,
        int cantidadPersonas)
    {
        return new Reserva
        {
            Id = Guid.NewGuid(),
            Cliente = cliente,
            Fecha = new FechaReserva(fecha),
            Horario = Horario.CrearStandard(hora),
            CantidadPersonas = new CantidadPersonas(cantidadPersonas, TipoReserva.Standard),
            Tipo = TipoReserva.Standard,
            Estado = EstadoReserva.Pendiente
        };
    }

    // ───────────────────────────────
    // 🟣 RESERVA VIP
    // ───────────────────────────────
    public static Reserva CrearVip(
        Cliente cliente,
        DateOnly fecha,
        TimeOnly hora,
        int cantidadPersonas,
        string codigoVip,
        string? mesaPreferida,
        IDisponibilidadMesasService disponibilidad)
    {
        if (!disponibilidad.HayDisponibilidad(fecha))
            throw new DomainException("No hay mesas disponibles para la fecha indicada");

        return new Reserva
        {
            Id = Guid.NewGuid(),
            Cliente = cliente,
            Fecha = new FechaReserva(fecha),
            Horario = Horario.CrearVip(hora),
            CantidadPersonas = new CantidadPersonas(cantidadPersonas, TipoReserva.Vip),
            Tipo = TipoReserva.Vip,
            Estado = EstadoReserva.Confirmada,
            CodigoVip = new CodigoVip(codigoVip),
            MesaPreferida = mesaPreferida
        };
    }

    // ───────────────────────────────
    // 🎂 RESERVA CUMPLEAÑOS
    // ───────────────────────────────
    public static Reserva CrearCumpleanos(
        Cliente cliente,
        DateOnly fecha,
        TimeOnly hora,
        int cantidadPersonas,
        int edadCumpleanero,
        bool requiereTorta)
    {
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);

        if (requiereTorta && fecha <= hoy.AddDays(2))
            throw new DomainException(
                "Las reservas con torta deben realizarse con al menos 48hs de anticipación");

        return new Reserva
        {
            Id = Guid.NewGuid(),
            Cliente = cliente,
            Fecha = new FechaReserva(fecha),
            Horario = Horario.CrearCumpleanos(hora),
            CantidadPersonas = new CantidadPersonas(cantidadPersonas, TipoReserva.Cumpleanos),
            Tipo = TipoReserva.Cumpleanos,
            Estado = EstadoReserva.Pendiente,
            EdadCumpleanero = edadCumpleanero,
            RequiereTorta = requiereTorta
        };
    }

    // ───────────────────────────────
    // 🔄 CAMBIOS DE ESTADO
    // ───────────────────────────────
    public void Confirmar(IDisponibilidadMesasService disponibilidad)
    {
        if (Estado != EstadoReserva.Pendiente)
            throw new DomainException("Solo se pueden confirmar reservas pendientes");

        if (!disponibilidad.HayDisponibilidad(Fecha.Value))
            throw new DomainException("No hay mesas disponibles");

        Estado = EstadoReserva.Confirmada;
    }

    public void Cancelar(string observacion)
    {
        if (Estado is not (EstadoReserva.Pendiente or EstadoReserva.Confirmada))
            throw new DomainException("No se puede cancelar la reserva en su estado actual");

        Observacion = observacion;
        Estado = EstadoReserva.Cancelada;
    }

    public void MarcarNoAsistio()
    {
        if (Estado != EstadoReserva.Confirmada)
            throw new DomainException("Solo se puede marcar como no asistió una reserva confirmada");

        Estado = EstadoReserva.NoAsistio;
    }
}
