namespace proyecto_seguridad.Models
{
    using MySql.Data.MySqlClient;
    using proyecto_seguridad.Data;
    using System.Collections.Generic;

    public class Materia
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int DocenteId { get; set; }

        // LISTAR TODAS
        public static List<Materia> Listar()
        {
            var lista = new List<Materia>();
            var con = Conexion.conectar();
            con.Open();

            string query = @"SELECT m.*, u.nombre, u.appaterno, u.apmaterno 
                             FROM materias m
                             JOIN docentes d ON m.docente_id = d.id
                             JOIN usuarios u ON d.usuario_id = u.id";

            var cmd = new MySqlCommand(query, con);
            var rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                lista.Add(new Materia
                {
                    Id = (int)rd["id"],
                    Nombre = rd["nombre"].ToString(),
                    DocenteId = (int)rd["docente_id"]
                });
            }

            return lista;
        }

        // OBTENER POR ID
        public static Materia Obtener(int id)
        {
            return Listar().Find(m => m.Id == id);
        }

        // CREAR
        public static void Crear(Materia m)
        {
            var con = Conexion.conectar();
            con.Open();

            var cmd = new MySqlCommand("INSERT INTO materias(nombre, docente_id) VALUES(@n,@d)", con);
            cmd.Parameters.AddWithValue("@n", m.Nombre);
            cmd.Parameters.AddWithValue("@d", m.DocenteId);
            cmd.ExecuteNonQuery();
        }

        // EDITAR
        public static void Editar(Materia m)
        {
            var con = Conexion.conectar();
            con.Open();

            var cmd = new MySqlCommand("UPDATE materias SET nombre=@n, docente_id=@d WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@n", m.Nombre);
            cmd.Parameters.AddWithValue("@d", m.DocenteId);
            cmd.Parameters.AddWithValue("@id", m.Id);
            cmd.ExecuteNonQuery();
        }

        // ELIMINAR
        public static void Eliminar(int id)
        {
            var con = Conexion.conectar();
            con.Open();

            var cmd = new MySqlCommand("DELETE FROM materias WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        public static List<Materia> ListarPorDocente(int docenteId)
        {
            var lista = new List<Materia>();
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand("SELECT * FROM materias WHERE docente_id=@d", con);
                cmd.Parameters.AddWithValue("@d", docenteId);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        lista.Add(new Materia
                        {
                            Id = Convert.ToInt32(rd["id"]),
                            Nombre = rd["nombre"].ToString(),
                            DocenteId = Convert.ToInt32(rd["docente_id"])
                        });
                    }
                }
            }
            return lista;
        }

        public static void AsignarADocente(int docenteId, int materiaId)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand("UPDATE materias SET docente_id=@d WHERE id=@m", con);
                cmd.Parameters.AddWithValue("@d", docenteId);
                cmd.Parameters.AddWithValue("@m", materiaId);
                cmd.ExecuteNonQuery();
            }
        }

        public static void ActualizarMateriasDocente(int docenteId, int[] materias)
        {
            // eliminar asignaciones antiguas
            var actuales = ListarPorDocente(docenteId);
            foreach (var m in actuales)
                AsignarADocente(0, m.Id); // quitar docente

            // asignar nuevas
            foreach (var mId in materias)
                AsignarADocente(docenteId, mId);
        }

        public static void EliminarAsignacionDocente(int docenteId, int materiaId)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand("UPDATE materias SET docente_id=0 WHERE id=@m AND docente_id=@d", con);
                cmd.Parameters.AddWithValue("@m", materiaId);
                cmd.Parameters.AddWithValue("@d", docenteId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}