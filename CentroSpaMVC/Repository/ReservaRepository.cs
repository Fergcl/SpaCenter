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
                    Id = (int)reader["Id"],
                    ClienteId = (int)reader["ClienteId"],
                    ExperienciaId = (int)reader["ExperienciaId"],
                    Fecha = (DateOnly)reader["Fecha"],
                    Hora = (TimeOnly)reader["Hora"],
                    NumeroPersonas = (int)reader["NumeroPersonas"],
                    Estado = (string)reader["Estado"],
                };
                listaReservas.Add(reserva);
            }
            return listaReservas;
        }
    }
}
