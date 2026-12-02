# Ejercicio SpaMVC C# ASP.NET MVC

## Introducción 

Un centro SPA llamado SPA RELAX CENTER quiere desarrollar una aplicación web para gestionar las reservas de experiencias y tratamientos que realizan sus clientes. 

El centro ofrece diferentes servicios como:
- Circuitos de aguas
- Masajes relajantes
- Tratamientos faciales
- Tituales de aromaterapia

La aplicación deberá permitir realizar operaciones de:
- Consulta de registros
- Creación de registros
- Modificación de registros
- Eliminación de registros

Mediante una interfaz web. 


## Diseño de la interfaz web

- La aplicación deberá disponer de un diseño sencillo, intuitivo y adaptado a la temática de un centro SPA.
- Se utilizará Bootstrap para mejorar la presentación visual.
- La página principal deberá mostrar el nombre del centro: SPA RELAX CENTER.

### El menú de navegación deberá permitir acceder a las siguientes secciones:

- Inicio
- Clientes
- Experiencias
- Reservas
- Consultar disponibilidad

#### Los listados deberán mostrarse mediante tablas HTML.
#### Las operaciones de creación y modificación mediante formularios.
#### Se deberán mostrar mensajes informativos cuando una operación se realice correctamente o cuando se produzca algún error.

## Diseño de la base de datos
** En la carpeta DataBase está el script para crear la BBDD y la tabla **

Se deberá crear una base de datos llamada: SPARelaxCenter

Como mínimo, deberá contener las siguientes tablas:

```mermaid

erDiagram

    Clientes ||--o{ Reservas : "realiza"
    Experiencias ||--o{ Reservas : "incluye"

    Clientes {
        INT Id PK "Identity"
        NVARCHAR(100) Nombre "NOT NULL"
        NVARCHAR(15) Telefono "NOT NULL"
        NVARCHAR(100) Email "NOT NULL"
    }

    Experiencias {
        INT Id PK "Identity"
        NVARCHAR(100) Nombre "NOT NULL"
        NVARCHAR(500) Descripcion "NULL"
        INT Duracion "NOT NULL"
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

## Configuración de la conexión

1. Ejecuta el script de la carpeta `DataBase` en tu SQL Server para crear la base de datos
   `SPARelaxCenter` y sus tablas.

2. La cadena de conexión está en `appsettings.json`, con el nombre `ConexionSpaCasa`.
   Apunta a **LocalDB**, que se instala con Visual Studio, y usa la autenticación de Windows,
   así que no contiene usuario ni contraseña:

        Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True;Initial Catalog=SPARelaxCenter;...

   Si usas otro servidor, no edites `appsettings.json`: guarda tu cadena con *User Secrets*
   (clic derecho en el proyecto → **Administrar secretos de usuario**), con el mismo nombre:

        {
          "ConnectionStrings": {
            "ConexionSpaCasa": "TU_CADENA_DE_CONEXION"
          }
        }

   En producción, usa la variable de entorno `ConnectionStrings__ConexionSpaCasa`.

3. Ejecuta el proyecto con **F5** en Visual Studio o con `dotnet run`.

> **Nota sobre el historial del repositorio:** en commits antiguos, `appsettings.json` contenía
> una cadena de conexión con usuario y contraseña de un servidor SQL Server del aula
> (`T24W07`). Ese servidor ya no existe y esas credenciales no son válidas. La configuración
> actual no incluye ninguna contraseña.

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

## Requisitos

- Mostrar todas las reservas.
- Consultar los detalles de una reserva.
- Crear una nueva reserva.
- Modificar una reserva.
- Cancelar una reserva.
- Buscar reservas por cliente.
- Consultar las reservas de una experiencia.
