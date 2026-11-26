using CentroSpaMVC.Models;
using Microsoft.Data.SqlClient;

namespace CentroSpaMVC.Repository
{
    public class ReservaRepository
    {
        private readonly string _cadenaConexion;

        public ReservaRepository(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("ConexionSpa")!; //! significa que no saque la advertencia de null.
        }

        //Obtener listado de reservas
        public List<Reserva> GetReservas()
        {
            List<Reserva> listaReservas = new();

            string sql = "SELECT Id, ClienteId, ExperienciaId, Fecha, Hora, NumeroPersonas, Estado FROM Reservas";

            using SqlConnection connection = new SqlConnection(_cadenaConexion);

            using SqlCommand command = new SqlCommand(sql, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Reserva reserva = new Reserva
                {
                    //Ninguno puede ser null
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    ClienteId = reader.GetInt32(reader.GetOrdinal("ClienteId")),
                    ExperienciaId = reader.GetInt32(reader.GetOrdinal("ExperienciaId")),
                    Fecha = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("Fecha"))),
                    Hora = TimeOnly.FromTimeSpan(reader.GetTimeSpan(reader.GetOrdinal("Hora"))),
                    NumeroPersonas = reader.GetInt32(reader.GetOrdinal("NumeroPersonas")),
                    Estado = reader.GetString(reader.GetOrdinal("NumeroPersonas")),
                };
                listaReservas.Add(reserva);
            }
            return listaReservas;
        }
    }
}
