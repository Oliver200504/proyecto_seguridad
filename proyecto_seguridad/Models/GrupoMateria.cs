using MySql.Data.MySqlClient;
using proyecto_seguridad.Data;
using System;
using System.Collections.Generic;

namespace proyecto_seguridad.Models
{
    public class GrupoMateria
    {
        public int GrupoId { get; set; }
        public int MateriaId { get; set; }

        public static List<int> ListarMateriasPorGrupo(int grupoId)
        {
            var lista = new List<int>();
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand("SELECT materia_id FROM grupo_materia WHERE grupo_id=@g", con);
                cmd.Parameters.AddWithValue("@g", grupoId);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                        lista.Add(Convert.ToInt32(rd["materia_id"]));
                }
            }
            return lista;
        }

        public static List<int> ListarGruposPorMateria(int materiaId)
        {
            var lista = new List<int>();
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand("SELECT grupo_id FROM grupo_materia WHERE materia_id=@m", con);
                cmd.Parameters.AddWithValue("@m", materiaId);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                        lista.Add(Convert.ToInt32(rd["grupo_id"]));
                }
            }
            return lista;
        }

        public static void Asignar(int grupoId, int materiaId)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand("INSERT INTO grupo_materia(grupo_id, materia_id) VALUES(@g,@m)", con);
                cmd.Parameters.AddWithValue("@g", grupoId);
                cmd.Parameters.AddWithValue("@m", materiaId);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Eliminar(int grupoId, int materiaId)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand("DELETE FROM grupo_materia WHERE grupo_id=@g AND materia_id=@m", con);
                cmd.Parameters.AddWithValue("@g", grupoId);
                cmd.Parameters.AddWithValue("@m", materiaId);
                cmd.ExecuteNonQuery();
            }
        }

        // Asignar grupo a materias de un docente
        public static void AsignarGrupo(int docenteId, int grupoId, int[] materiasIds)
        {
            // eliminar asignaciones antiguas de este grupo para esas materias
            foreach (var mId in materiasIds)
            {
                Eliminar(grupoId, mId);
                Asignar(grupoId, mId); // asignar nuevamente
            }
        }

        public static void ActualizarGruposDocente(int docenteId, int[] gruposIds, int[] materiasIds)
        {
            // eliminar todos los grupos para esas materias
            foreach (var gId in gruposIds)
            {
                foreach (var mId in materiasIds)
                    Eliminar(gId, mId);
            }

            // asignar nuevamente
            foreach (var gId in gruposIds)
                foreach (var mId in materiasIds)
                    Asignar(gId, mId);
        }
    }
}