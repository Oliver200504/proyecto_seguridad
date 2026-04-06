
    namespace proyecto_seguridad.Models
    {
        using global::proyecto_seguridad.Data;
        using MySql.Data.MySqlClient;
        using proyecto_seguridad.Data;
        using System.Collections.Generic;

        public class Grupo
        {
            public int Id { get; set; }
            public string Nombre { get; set; }

            // LISTAR TODOS
            public static List<Grupo> Listar()
            {
                var lista = new List<Grupo>();
                var con = Conexion.conectar();
                con.Open();

                var cmd = new MySqlCommand("SELECT * FROM grupos", con);
                var rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    lista.Add(new Grupo
                    {
                        Id = (int)rd["id"],
                        Nombre = rd["nombre"].ToString()
                    });
                }

                return lista;
            }

            // OBTENER POR ID
            public static Grupo Obtener(int id)
            {
                return Listar().Find(g => g.Id == id);
            }

            // CREAR
            public static void Crear(Grupo g)
            {
                var con = Conexion.conectar();
                con.Open();

                var cmd = new MySqlCommand("INSERT INTO grupos(nombre) VALUES(@n)", con);
                cmd.Parameters.AddWithValue("@n", g.Nombre);
                cmd.ExecuteNonQuery();
            }

            // EDITAR
            public static void Editar(Grupo g)
            {
                var con = Conexion.conectar();
                con.Open();

                var cmd = new MySqlCommand("UPDATE grupos SET nombre=@n WHERE id=@id", con);
                cmd.Parameters.AddWithValue("@n", g.Nombre);
                cmd.Parameters.AddWithValue("@id", g.Id);
                cmd.ExecuteNonQuery();
            }

            // ELIMINAR
            public static void Eliminar(int id)
            {
                var con = Conexion.conectar();
                con.Open();

                var cmd = new MySqlCommand("DELETE FROM grupos WHERE id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }

