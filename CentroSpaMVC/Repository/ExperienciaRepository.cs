namespace CentroSpaMVC.Repository
{
    public class ExperienciaRepository
    {
        private readonly string _cadenaConexion;

        public ExperienciaRepository(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("ConexionSpa")!; //! significa que no saque la advertencia de null.
        }
    }
}
