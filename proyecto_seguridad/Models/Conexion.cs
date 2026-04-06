using MySql.Data.MySqlClient;

namespace proyecto_seguridad.Data
{
    public class Conexion
    {
        public static MySqlConnection conectar()
        {
            string cadena = "server=localhost;port=3305;database=piuttec;user=root;password=root;";
            return new MySqlConnection(cadena);
        }
    }
}
