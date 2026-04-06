namespace proyecto_seguridad.Models
{
    using MySql.Data.MySqlClient;
    using proyecto_seguridad.Data;
    using System.Collections.Generic;

    public class Rol
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public static List<Rol> Listar()
        {
            var lista = new List<Rol>();
            var con = Conexion.conectar();
            con.Open();

            var cmd = new MySqlCommand("SELECT * FROM roles", con);
            var rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                lista.Add(new Rol
                {
                    Id = (int)rd["id"],
                    Nombre = rd["nombre"].ToString()
                });
            }

            return lista;
        }

        public void AsignarRol() { }
    }
}
