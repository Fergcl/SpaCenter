using CentroSpaMVC.Models;
using Microsoft.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CentroSpaMVC.Repository
{
    public class ClienteRepository
    {
        private readonly string _cadenaConexion;

        public ClienteRepository(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("ConexionSpaCasa")!; //! significa que no saque la advertencia de null.
        }

        public List<Cliente> GetClientes()
        {
            List<Cliente> listaClientes = new List<Cliente>();

            string sql = "Select Id, Nombre, Telefono, Email FROM Clientes";

            using SqlConnection connection = new SqlConnection(_cadenaConexion);

            using SqlCommand command = new SqlCommand(sql, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Cliente cliente = new Cliente
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Telefono = reader.GetString(reader.GetOrdinal("Telefono")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                };
                listaClientes.Add(cliente);
            }
            return listaClientes;
        }

        public Cliente? GetClienteById(int id)
        {

            string sql = "Select Id, Nombre, Telefono, Email FROM Clientes WHERE Id = @id";

            using SqlConnection connection = new SqlConnection(_cadenaConexion);

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@id", id);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            Cliente cliente = new Cliente();

            if (reader.Read())
            {
                cliente = new Cliente
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Telefono = reader.GetString(reader.GetOrdinal("Telefono")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                };
                return cliente;
            }
            return null;
        }

        public void Insert(Cliente cliente)
        {
            string sql = "INSERT INTO Clientes (Nombre, Telefono, Email) VALUES (@nombre, @telefono, @email)";

            using SqlConnection connection = new SqlConnection(_cadenaConexion);

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@nombre", cliente.Nombre);
            command.Parameters.AddWithValue("@telefono", cliente.Telefono);
            command.Parameters.AddWithValue("@email", cliente.Email);

            connection.Open();

            command.ExecuteNonQuery();
        }

        public void Update(Cliente cliente)
        {
            string sql = "UPDATE Clientes SET Nombre = @nombre, Telefono = @telefono, Email = @email WHERE id = @id";

            using SqlConnection connection = new SqlConnection(_cadenaConexion);

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@id", cliente.Id);
            command.Parameters.AddWithValue("@nombre", cliente.Nombre);
            command.Parameters.AddWithValue("@telefono", cliente.Telefono);
            command.Parameters.AddWithValue("@email", cliente.Email);

            connection.Open();

            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            string sql = "DELETE FROM Clientes WHERE Id = @id";

            using SqlConnection connection = new SqlConnection(_cadenaConexion);
            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@id", id);

            connection.Open();
            command.ExecuteNonQuery();
        }
    }
}
