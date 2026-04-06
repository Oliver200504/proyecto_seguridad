using MySql.Data.MySqlClient;
using proyecto_seguridad.Data;
using System.Collections.Generic;

namespace proyecto_seguridad.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string ApPaterno { get; set; }
        public string ApMaterno { get; set; }
        public string Correo { get; set; }
        public string Password { get; set; }
        public int RolId { get; set; } // 1=Admin, 2=Docente, 3=Alumno

        public string NombreCompleto => $"{Nombre} {ApPaterno} {ApMaterno}";

        // LOGIN
        public static Usuario Login(string correo, string password)
        {
            Usuario u = null;
            var con = Conexion.conectar();
            con.Open();

            var cmd = new MySqlCommand(
                "SELECT * FROM usuarios WHERE correo=@c AND contraseña=@p", con);
            cmd.Parameters.AddWithValue("@c", correo);
            cmd.Parameters.AddWithValue("@p", password);

            var rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                u = new Usuario
                {
                    Id = (int)rd["id"],
                    Nombre = rd["nombre"].ToString(),
                    ApPaterno = rd["appaterno"].ToString(),
                    ApMaterno = rd["apmaterno"].ToString(),
                    Correo = rd["correo"].ToString(),
                    RolId = (int)rd["rol_id"]
                };
            }
            con.Close();
            return u;
        }

        // LISTAR
        public static List<Usuario> Listar()
        {
            var lista = new List<Usuario>();
            var con = Conexion.conectar();
            con.Open();

            var cmd = new MySqlCommand("SELECT * FROM usuarios", con);
            var rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                lista.Add(new Usuario
                {
                    Id = (int)rd["id"],
                    Nombre = rd["nombre"].ToString(),
                    ApPaterno = rd["appaterno"].ToString(),
                    ApMaterno = rd["apmaterno"].ToString(),
                    Correo = rd["correo"].ToString(),
                    RolId = (int)rd["rol_id"]
                });
            }
            con.Close();
            return lista;
        }

        // OBTENER POR ID
        public static Usuario Obtener(int id)
        {
            Usuario u = null;
            var con = Conexion.conectar();
            con.Open();

            var cmd = new MySqlCommand("SELECT * FROM usuarios WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);

            var rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                u = new Usuario
                {
                    Id = (int)rd["id"],
                    Nombre = rd["nombre"].ToString(),
                    ApPaterno = rd["appaterno"].ToString(),
                    ApMaterno = rd["apmaterno"].ToString(),
                    Correo = rd["correo"].ToString(),
                    RolId = (int)rd["rol_id"]
                };
            }
            con.Close();
            return u;
        }

        // CREAR
        public static void Crear(Usuario u)
        {
            var con = Conexion.conectar();
            con.Open();

            var cmd = new MySqlCommand(
                "INSERT INTO usuarios(nombre, appaterno, apmaterno, correo, contraseña, rol_id) " +
                "VALUES(@n,@ap,@am,@c,@p,@r)", con);
            cmd.Parameters.AddWithValue("@n", u.Nombre);
            cmd.Parameters.AddWithValue("@ap", u.ApPaterno);
            cmd.Parameters.AddWithValue("@am", u.ApMaterno);
            cmd.Parameters.AddWithValue("@c", u.Correo);
            cmd.Parameters.AddWithValue("@p", u.Password);
            cmd.Parameters.AddWithValue("@r", u.RolId);

            cmd.ExecuteNonQuery();
            con.Close();
        }

        // EDITAR
        public static void Editar(Usuario u)
        {
            var con = Conexion.conectar();
            con.Open();

            var cmd = new MySqlCommand(
                "UPDATE usuarios SET nombre=@n, appaterno=@ap, apmaterno=@am, correo=@c, rol_id=@r " +
                "WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@n", u.Nombre);
            cmd.Parameters.AddWithValue("@ap", u.ApPaterno);
            cmd.Parameters.AddWithValue("@am", u.ApMaterno);
            cmd.Parameters.AddWithValue("@c", u.Correo);
            cmd.Parameters.AddWithValue("@r", u.RolId);
            cmd.Parameters.AddWithValue("@id", u.Id);

            cmd.ExecuteNonQuery();
            con.Close();
        }

        // ELIMINAR
        public static void Eliminar(int id)
        {
            var con = Conexion.conectar();
            con.Open();

            var cmd = new MySqlCommand("DELETE FROM usuarios WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}