using CentroSpaMVC.Models;
using Microsoft.Data.SqlClient;

namespace CentroSpaMVC.Repository
{
    public class ReservaRepository
    {
        private readonly string _cadenaConexion;

        public ReservaRepository(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("ConexionSpaCasa")!; //! significa que no saque la advertencia de null.
        }

        private static Reserva MapearReserva(SqlDataReader reader)
        {
            return new Reserva
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                ClienteId = reader.GetInt32(reader.GetOrdinal("ClienteId")),
                Cliente = new Cliente
                {
                    Id = reader.GetInt32(reader.GetOrdinal("ClienteId")),
                    Nombre = reader.GetString(reader.GetOrdinal("NombreCliente")),
                },
                ExperienciaId = reader.GetInt32(reader.GetOrdinal("ExperienciaId")),
                Experiencia = new Experiencia
                {
                    Id = reader.GetInt32(reader.GetOrdinal("ExperienciaId")),
                    Nombre = reader.GetString(reader.GetOrdinal("NombreExperiencia")),
                },
                Fecha = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("Fecha"))),
                Hora = TimeOnly.FromTimeSpan(reader.GetTimeSpan(reader.GetOrdinal("Hora"))),
                NumeroPersonas = reader.GetInt32(reader.GetOrdinal("NumeroPersonas")),
                Estado = reader.GetString(reader.GetOrdinal("Estado")),
            };
        }

        public int GetPlazasOcupadas(int experienciaId, DateOnly fecha, TimeOnly hora, int reservaIdExcluida = 0)
        {
            string sql = """
        SELECT ISNULL(SUM(NumeroPersonas), 0)
        FROM Reservas
        WHERE ExperienciaId = @experienciaId
          AND Fecha = @fecha
          AND Hora = @hora
          AND Estado <> 'Cancelada'
          AND Id <> @reservaIdExcluida
        """;

            using SqlConnection connection = new SqlConnection(_cadenaConexion);
            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@experienciaId", experienciaId);
            command.Parameters.AddWithValue("@fecha", fecha.ToDateTime(TimeOnly.MinValue));
            command.Parameters.AddWithValue("@hora", hora.ToTimeSpan());
            command.Parameters.AddWithValue("@reservaIdExcluida", reservaIdExcluida);

            connection.Open();

            return (int)command.ExecuteScalar()!;
        }

        //Obtener listado de reservas
        public List<Reserva> GetReservas()
        {
            List<Reserva> listaReservas = new();

            string sql = """
                SELECT r.Id, r.ClienteId, c.Nombre AS NombreCliente,
                       r.ExperienciaId, e.Nombre AS NombreExperiencia,
                       r.Fecha, r.Hora, r.NumeroPersonas, r.Estado
                FROM Reservas r
                INNER JOIN Clientes c     ON r.ClienteId = c.Id
                INNER JOIN Experiencias e ON r.ExperienciaId = e.Id
                ORDER BY r.Fecha, r.Hora
                """;

            using SqlConnection connection = new SqlConnection(_cadenaConexion);

            using SqlCommand command = new SqlCommand(sql, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                listaReservas.Add(MapearReserva(reader));
            }
            return listaReservas;
        }

        public Reserva? GetReservaById(int id)
        {

            string sql = """
                SELECT r.Id, r.ClienteId, c.Nombre AS NombreCliente,
                       r.ExperienciaId, e.Nombre AS NombreExperiencia,
                       r.Fecha, r.Hora, r.NumeroPersonas, r.Estado
                FROM Reservas r
                INNER JOIN Clientes c     ON r.ClienteId = c.Id
                INNER JOIN Experiencias e ON r.ExperienciaId = e.Id
                WHERE r.Id = @id
                """;

            using SqlConnection connection = new SqlConnection(_cadenaConexion);

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@id", id);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return MapearReserva(reader);
            }
            return null;
        }

        public void Insert(Reserva reserva)
        {
            string sql = "INSERT INTO Reservas (ClienteId, ExperienciaId, Fecha, Hora, NumeroPersonas, Estado) VALUES (@clienteId, @experienciaId, @fecha, @hora, @numeroPersonas, @estado)";

            using SqlConnection connection = new SqlConnection(_cadenaConexion);

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@clienteId", reserva.ClienteId);
            command.Parameters.AddWithValue("@experienciaId", reserva.ExperienciaId);
            command.Parameters.AddWithValue("@fecha", reserva.Fecha);
            command.Parameters.AddWithValue("@hora", reserva.Hora);
            command.Parameters.AddWithValue("@numeroPersonas", reserva.NumeroPersonas);
            command.Parameters.AddWithValue("@estado", reserva.Estado);

            connection.Open();

            command.ExecuteNonQuery();
        }

        public void Cancelar(int id)
        {
            string sql = "UPDATE Reservas SET Estado = 'Cancelada' WHERE Id = @id";

            using SqlConnection connection = new SqlConnection(_cadenaConexion);
            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@id", id);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<Reserva> GetReservasPorExperiencia(int experienciaId)
        {
            List<Reserva> listaReservas = new();

            string sql = """
        SELECT r.Id, r.ClienteId, c.Nombre AS NombreCliente,
               r.ExperienciaId, e.Nombre AS NombreExperiencia,
               r.Fecha, r.Hora, r.NumeroPersonas, r.Estado
        FROM Reservas r
        INNER JOIN Clientes c     ON r.ClienteId = c.Id
        INNER JOIN Experiencias e ON r.ExperienciaId = e.Id
        WHERE r.ExperienciaId = @experienciaId
        ORDER BY r.Fecha, r.Hora
        """;

            using SqlConnection connection = new SqlConnection(_cadenaConexion);
            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@experienciaId", experienciaId);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                listaReservas.Add(MapearReserva(reader));
            }
            return listaReservas;
        }

        public void Update(Reserva reserva)
        {
            string sql = """
        UPDATE Reservas
        SET ClienteId = @clienteId,
            ExperienciaId = @experienciaId,
            Fecha = @fecha,
            Hora = @hora,
            NumeroPersonas = @numeroPersonas,
            Estado = @estado
        WHERE Id = @id
        """;

            using SqlConnection connection = new SqlConnection(_cadenaConexion);
            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@id", reserva.Id);
            command.Parameters.AddWithValue("@clienteId", reserva.ClienteId);
            command.Parameters.AddWithValue("@experienciaId", reserva.ExperienciaId);
            command.Parameters.AddWithValue("@fecha", reserva.Fecha.ToDateTime(TimeOnly.MinValue));
            command.Parameters.AddWithValue("@hora", reserva.Hora.ToTimeSpan());
            command.Parameters.AddWithValue("@numeroPersonas", reserva.NumeroPersonas);
            command.Parameters.AddWithValue("@estado", reserva.Estado);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<Reserva> GetReservasPorCliente(int clienteId)
        {
            List<Reserva> listaReservas = new();

            string sql = """
        SELECT r.Id, r.ClienteId, c.Nombre AS NombreCliente,
               r.ExperienciaId, e.Nombre AS NombreExperiencia,
               r.Fecha, r.Hora, r.NumeroPersonas, r.Estado
        FROM Reservas r
        INNER JOIN Clientes c     ON r.ClienteId = c.Id
        INNER JOIN Experiencias e ON r.ExperienciaId = e.Id
        WHERE r.ClienteId = @clienteId
        ORDER BY r.Fecha, r.Hora
        """;

            using SqlConnection connection = new SqlConnection(_cadenaConexion);
            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@clienteId", clienteId);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                listaReservas.Add(MapearReserva(reader));
            }
            return listaReservas;
        }

    }
}
