# Reservas – Challenge Técnico

## 📌 Descripción

Este proyecto implementa un **sistema de gestión de reservas** para un restaurante, desarrollado como challenge técnico, siguiendo principios de **Clean Architecture**, **DDD (Domain Driven Design)** y **CQRS**.

El sistema permite:
- Crear reservas **Standard**, **VIP** y **Cumpleaños**
- Confirmar, cancelar y marcar reservas como **No asistió**
- Buscar y listar reservas con distintos criterios
- Consultar el detalle completo de una reserva

Todo el flujo está protegido por **reglas de negocio en el dominio**, con validaciones claras y testeadas.

---

## 🏗️ Arquitectura

La solución está dividida en capas bien definidas:

```
backend/
│
├── src/
│   ├── Domain/          → Entidades, Value Objects, reglas de negocio
│   ├── Application/     → Casos de uso (Handlers, Commands, Queries)
│   ├── Infrastructure/  → Implementaciones técnicas (repositorios, servicios)
│   └── API/             → Controllers y configuración Web API
│
└── tests/
    ├── Domain.Tests/        → Tests unitarios del dominio
    └── Application.Tests/   → Tests de casos de uso
```

### Principios aplicados
- Separación estricta de responsabilidades
- Dominio independiente de frameworks
- CQRS (Commands / Queries separados)
- Inyección de dependencias
- Código orientado a casos de uso

---

## 📚 Funcionalidades implementadas

### 3.1 Crear Reserva Estándar
- Cantidad de personas entre 1 y 4
- Horario permitido: 19:00 a 23:30
- Email válido
- No permite fechas pasadas
- Estado inicial: **Pendiente**

### 3.2 Crear Reserva VIP
- Código VIP mínimo 6 caracteres
- Horario permitido: 12:00 a 01:00
- Valida disponibilidad de mesas
- Email válido
- Estado inicial: **Confirmada**

### 3.3 Crear Reserva de Cumpleaños
- Cantidad de personas entre 5 y 12
- Horario hasta las 23:00
- Si requiere torta, mínimo 48 hs de anticipación
- Email válido
- Estado inicial: **Pendiente**

### 3.4 Ver Listado de Reservas
- Muestra: nombre, tipo, fecha, cantidad, estado
- Filtro por fecha (extensible a otros criterios)

### 3.5 Ver Detalle de una Reserva
- Muestra todos los datos de la reserva
- Incluye datos específicos según tipo:
  - VIP: código VIP, mesa preferida
  - Cumpleaños: edad, torta

### 3.6 Confirmar Reserva
- Solo reservas en estado **Pendiente**
- No permite fechas pasadas
- Valida disponibilidad de mesas

### 3.7 Cancelar Reserva
- Solo reservas Pendiente o Confirmada
- Requiere observación

### 3.8 Marcar como No Asistió
- Solo reservas Confirmadas
- Estado final e inmutable

---

## 🧪 Tests

### Domain.Tests
- Validación de reglas de negocio
- Transiciones de estado de `Reserva`
- Casos válidos e inválidos

### Application.Tests
- Tests de Handlers (casos de uso)
- Uso de fakes para repositorios y servicios
- No depende de infraestructura real

Los tests aseguran que **las reglas viven en el dominio y los casos de uso**.

---

## 🚀 Cómo ejecutar el proyecto

### Requisitos
- .NET 9 SDK

### Build
```bash
dotnet build
```

### Ejecutar tests
```bash
dotnet test
```

### Ejecutar API
```bash
cd src/API
dotnet run
```
```

---

- **Value Objects** para fecha, horario, cantidad de personas
- **Factory Methods** en la entidad `Reserva`
- Estados controlados por el dominio
- Infrastructure desacoplada mediante interfaces
- API mínima, lógica en Application

---

## 👤 Autor

Thiago Samuel Quiroga

Challenge técnico – Sistema de Reservas

