using MySql.Data.MySqlClient;
using proyecto_seguridad.Data;
using System;
using System.Collections.Generic;

namespace proyecto_seguridad.Models
{
    public class GrupoAlumno
    {
        public int GrupoId { get; set; }
        public int AlumnoId { get; set; }

        public static List<int> ListarAlumnosPorGrupo(int grupoId)
        {
            var lista = new List<int>();
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand("SELECT alumno_id FROM grupo_alumno WHERE grupo_id=@g", con);
                cmd.Parameters.AddWithValue("@g", grupoId);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                        lista.Add(Convert.ToInt32(rd["alumno_id"]));
                }
            }
            return lista;
        }

        public static void Asignar(int grupoId, int alumnoId)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand("INSERT INTO grupo_alumno(grupo_id, alumno_id) VALUES(@g,@a)", con);
                cmd.Parameters.AddWithValue("@g", grupoId);
                cmd.Parameters.AddWithValue("@a", alumnoId);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Eliminar(int grupoId, int alumnoId)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand("DELETE FROM grupo_alumno WHERE grupo_id=@g AND alumno_id=@a", con);
                cmd.Parameters.AddWithValue("@g", grupoId);
                cmd.Parameters.AddWithValue("@a", alumnoId);
                cmd.ExecuteNonQuery();
            }
        }

        public static int ObtenerGrupoDelAlumno(int alumnoId)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand("SELECT grupo_id FROM grupo_alumno WHERE alumno_id=@a LIMIT 1", con);
                cmd.Parameters.AddWithValue("@a", alumnoId);
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        public static void CambiarGrupo(int alumnoId, int nuevoGrupoId)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand("DELETE FROM grupo_alumno WHERE alumno_id=@a", con);
                cmd.Parameters.AddWithValue("@a", alumnoId);
                cmd.ExecuteNonQuery();
            }
            Asignar(nuevoGrupoId, alumnoId);
        }
    }
}
