# Spa Relax Center — Gestión de reservas

Aplicación web en **ASP.NET Core MVC (.NET 10)** para gestionar las reservas de un centro spa: clientes, experiencias (circuitos de aguas, masajes, tratamientos faciales, rituales de aromaterapia…) y reservas, con control de aforo y acceso por roles.

Proyecto desarrollado en el curso **Desarrollo Web Full Stack con C# y .NET** de Tajamar.

![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=c-sharp&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core%20MVC-512BD4?style=flat&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=flat&logo=microsoft-sql-server&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?style=flat&logo=bootstrap&logoColor=white)

<!-- Añade 2-3 capturas: guárdalas en docs/ y descomenta estas líneas
![Página de inicio](docs/inicio.png)
![Listado de reservas](docs/reservas.png)
![Consulta de disponibilidad](docs/disponibilidad.png)
-->

## Funcionalidades

- **Clientes y experiencias:** alta, consulta, edición y borrado (CRUD).
- **Reservas:** crear, modificar, consultar el detalle y cancelar. Estados: *Pendiente*, *Confirmada*, *Cancelada* y *Completada*.
- **Control de aforo:** al reservar se comprueban las plazas ya ocupadas en esa experiencia, fecha y hora, sin superar el máximo de personas.
- **Consulta de disponibilidad** por experiencia, fecha y hora.
- **Búsqueda de reservas por cliente.**
- **Inicio de sesión con roles** (*Admin* y *Recepción*) guardado en `Session`. Solo *Admin* puede eliminar registros.
- **Mensajes de confirmación y de error** tras cada operación (`TempData`).
- Diseño adaptable con Bootstrap.

> El inicio de sesión es una **simulación para practicar** `Session` y los filtros de acción: se elige nombre y rol, sin contraseña. Una aplicación real usaría ASP.NET Core Identity.

## Aspectos técnicos

- **Patrón MVC** con una **capa de repositorios** (`ClienteRepository`, `ExperienciaRepository`, `ReservaRepository`) registrada por inyección de dependencias.
- **Acceso a datos con ADO.NET** (`Microsoft.Data.SqlClient`) y **consultas parametrizadas** para evitar inyección SQL.
- **Filtro de acción propio** `[RequiereLogin]`: redirige al login si no hay sesión y respeta `[AllowAnonymous]`.
- **ViewModels** para formularios y búsquedas (`ReservaFormViewModel`, `DisponibilidadViewModel`, `ReservaBusquedaViewModel`).
- **Vistas parciales** reutilizables (tarjetas, tablas, formularios, mensajes).
- Validación en servidor y cliente (jQuery Validation), con mensajes en español.
- Protección CSRF con `[ValidateAntiForgeryToken]` en todos los POST.
- Tipos `DateOnly` y `TimeOnly` para la fecha y la hora de las reservas.

## Estructura

```
CentroSpaMVC/
├── BBDD/          Script.sql (base de datos, tablas y datos de ejemplo)
├── Controllers/   Home, Cuenta, Cliente, Experiencia, Reserva
├── Filters/       RequiereLoginAttribute
├── Models/        Entidades y ViewModels
├── Repository/    Acceso a datos con ADO.NET
├── Views/         Vistas Razor y parciales
└── wwwroot/       CSS, JS, imágenes
```

## Base de datos

```mermaid
erDiagram
    Clientes ||--o{ Reservas : "realiza"
    Experiencias ||--o{ Reservas : "incluye"

    Clientes {
        INT Id PK "Identity"
        NVARCHAR(100) Nombre "NOT NULL"
        NVARCHAR(15) Telefono "NOT NULL"
        NVARCHAR(100) Email "NOT NULL, UNIQUE"
    }

    Experiencias {
        INT Id PK "Identity"
        NVARCHAR(100) Nombre "NOT NULL"
        NVARCHAR(500) Descripcion "NULL"
        INT Duracion "NOT NULL (minutos)"
        DECIMAL(10_2) Precio "NOT NULL"
        INT NumeroMaximoPersonas "NOT NULL"
    }

    Reservas {
        INT Id PK "Identity"
        INT ClienteId FK "NOT NULL"
        INT ExperienciaId FK "NOT NULL"
        DATE Fecha "NOT NULL"
        TIME Hora "NOT NULL"
        INT NumeroPersonas "NOT NULL"
        NVARCHAR(20) Estado "NOT NULL"
    }
```

## Diagrama de clases

```mermaid
classDiagram
    class Cliente {
        +int Id
        +string Nombre
        +string Telefono
        +string Email
        +ICollection~Reserva~ Reservas
    }

    class Experiencia {
        +int Id
        +string Nombre
        +string Descripcion
        +int Duracion
        +decimal Precio
        +int NumeroMaximoPersonas
        +ICollection~Reserva~ Reservas
    }

    class Reserva {
        +int Id
        +int ClienteId
        +int ExperienciaId
        +DateOnly Fecha
        +TimeOnly Hora
        +int NumeroPersonas
        +string Estado
        +Cliente Cliente
        +Experiencia Experiencia
    }

    Cliente "1" -- "0..*" Reserva : tiene
    Experiencia "1" -- "0..*" Reserva : tiene
```

## Cómo ejecutarlo

**Requisitos:** .NET 10 SDK y SQL Server (vale **LocalDB**, que se instala con Visual Studio).

1. Ejecuta `CentroSpaMVC/BBDD/Script.sql` en tu SQL Server. Crea la base de datos `SPARelaxCenter`, sus tablas y datos de ejemplo.
2. La cadena de conexión está en `appsettings.json` con el nombre `ConexionSpa`. Apunta a LocalDB con autenticación de Windows, sin usuario ni contraseña.  
   Si usas otro servidor, no edites `appsettings.json`: guarda tu cadena con **User Secrets** (clic derecho en el proyecto → *Administrar secretos de usuario*) con el mismo nombre:
   ```json
   {
     "ConnectionStrings": {
       "ConexionSpa": "TU_CADENA_DE_CONEXION"
     }
   }
   ```
   En producción, usa la variable de entorno `ConnectionStrings__ConexionSpa`.
3. Ejecuta con **F5** en Visual Studio o con:
   ```bash
   cd CentroSpaMVC
   dotnet run
   ```
4. Abre `https://localhost:7194` e inicia sesión eligiendo un nombre y un rol.

## Posibles mejoras

- Sustituir ADO.NET por **Entity Framework Core**.
- Autenticación real con **ASP.NET Core Identity** y `[Authorize(Roles = "...")]`.
- Pasar los estados de la reserva a un `enum`.
- Tests unitarios de la lógica de aforo.
