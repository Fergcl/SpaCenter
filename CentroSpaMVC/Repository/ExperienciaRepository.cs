using CentroSpaMVC.Models;
using Microsoft.Data.SqlClient;

namespace CentroSpaMVC.Repository
{
    public class ExperienciaRepository
    {
        private readonly string _cadenaConexion;

        public ExperienciaRepository(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("ConexionSpaCasa")!; //! significa que no saque la advertencia de null.
        }

        public List<Experiencia> GetExperiencias()
        {
            List<Experiencia> listaExperiencias = new List<Experiencia>();

            string sql = "Select Id, Nombre, Descripcion, Duracion, Precio, NumeroMaximoPersonas FROM Experiencias";

            using SqlConnection connection = new SqlConnection(_cadenaConexion);

            using SqlCommand command = new SqlCommand(sql, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Experiencia experiencia = new Experiencia
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),

                    Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion"))
                    ? null : reader.GetString(reader.GetOrdinal("Descripcion")),

                    Duracion = reader.GetInt32(reader.GetOrdinal("Duracion")),
                    Precio = reader.GetDecimal(reader.GetOrdinal("Precio")),
                    NumeroMaximoPersonas = reader.GetInt32(reader.GetOrdinal("NumeroMaximoPersonas")),
                };
                listaExperiencias.Add(experiencia);
            }
            return listaExperiencias;
        }

        public Experiencia? GetExperienciaById(int id)
        {

            string sql = "Select Id, Nombre, Descripcion, Duracion, Precio, NumeroMaximoPersonas FROM Experiencias WHERE Id = @id";

            using SqlConnection connection = new SqlConnection(_cadenaConexion);

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@id", id);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Experiencia
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),

                    Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion"))
                    ? null : reader.GetString(reader.GetOrdinal("Descripcion")),

                    Duracion = reader.GetInt32(reader.GetOrdinal("Duracion")),
                    Precio = reader.GetDecimal(reader.GetOrdinal("Precio")),
                    NumeroMaximoPersonas = reader.GetInt32(reader.GetOrdinal("NumeroMaximoPersonas")),
                };
            }
            return null;
        }

        public void Insert(Experiencia experiencia)
        {
            string sql = "INSERT INTO Experiencias (Nombre, Descripcion, Duracion, Precio, NumeroMaximoPersonas) VALUES (@nombre, @descripcion, @duracion, @precio, @numeroMaximoPersonas)";

            using SqlConnection connection = new SqlConnection(_cadenaConexion);

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@nombre", experiencia.Nombre);
            command.Parameters.AddWithValue("@descripcion", (object?)experiencia.Descripcion ?? DBNull.Value);
            command.Parameters.AddWithValue("@duracion", experiencia.Duracion);
            command.Parameters.AddWithValue("@precio", experiencia.Precio);
            command.Parameters.AddWithValue("@numeroMaximoPersonas", experiencia.NumeroMaximoPersonas);

            connection.Open();

            command.ExecuteNonQuery();
        }

        public void Update(Experiencia experiencia)
        {
            string sql = "UPDATE Experiencias SET Nombre = @nombre, Descripcion = @descripcion, Duracion = @duracion, Precio = @precio, NumeroMaximoPersonas = @numeroMaximoPersonas WHERE id = @id";

            using SqlConnection connection = new SqlConnection(_cadenaConexion);

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@id", experiencia.Id);
            command.Parameters.AddWithValue("@nombre", experiencia.Nombre);
            command.Parameters.AddWithValue("@descripcion", (object?)experiencia.Descripcion ?? DBNull.Value);
            command.Parameters.AddWithValue("@duracion", experiencia.Duracion);
            command.Parameters.AddWithValue("@precio", experiencia.Precio);
            command.Parameters.AddWithValue("@numeroMaximoPersonas", experiencia.NumeroMaximoPersonas);

            connection.Open();

            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            string sql = "DELETE FROM Experiencias WHERE Id = @id";

            using SqlConnection connection = new SqlConnection(_cadenaConexion);
            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@id", id);

            connection.Open();
            command.ExecuteNonQuery();
        }
    }
}
