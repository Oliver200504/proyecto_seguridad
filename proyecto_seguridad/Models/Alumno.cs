using MySql.Data.MySqlClient;
using proyecto_seguridad.Data;
using System;
using System.Collections.Generic;

namespace proyecto_seguridad.Models
{
    public class Alumno
    {
        public Usuario Usuario { get; set; }
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Carrera { get; set; }
        public int Semestre { get; set; }
        public string Estatus { get; set; }
        public string NombreCompleto { get; set; }
        public int GrupoId { get; set; }
        public string NombreGrupo { get; set; }

        // Alumno.cs
        public List<Calificacion> Calificaciones { get; set; } = new List<Calificacion>();

        public void CargarCalificaciones()
        {
            Calificaciones = Calificacion.Listar().FindAll(c => c.AlumnoId == this.Id);
        }
        // LISTAR TODOS
        public static List<Alumno> Listar()
        {
            var lista = new List<Alumno>();
            using (var con = Conexion.conectar())
            {
                con.Open();
                string query = @"SELECT a.*, u.nombre, u.appaterno, u.apmaterno, ga.grupo_id, g.nombre as grupo
                                 FROM alumnos a
                                 JOIN usuarios u ON a.usuario_id = u.id
                                 LEFT JOIN grupo_alumno ga ON a.id = ga.alumno_id
                                 LEFT JOIN grupos g ON ga.grupo_id = g.id";
                using (var cmd = new MySqlCommand(query, con))
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        lista.Add(new Alumno
                        {
                            Id = Convert.ToInt32(rd["id"]),
                            UsuarioId = Convert.ToInt32(rd["usuario_id"]),
                            Carrera = rd["carrera"].ToString(),
                            Semestre = Convert.ToInt32(rd["semestre"]),
                            Estatus = rd["estatus"].ToString(),
                            NombreCompleto = $"{rd["nombre"]} {rd["appaterno"]} {rd["apmaterno"]}",
                            Usuario = new Usuario
                            {
                                Id = Convert.ToInt32(rd["usuario_id"]),
                                Nombre = rd["nombre"].ToString(),
                                ApPaterno = rd["appaterno"].ToString(),
                                ApMaterno = rd["apmaterno"].ToString()
                            },
                            GrupoId = rd["grupo_id"] != DBNull.Value ? Convert.ToInt32(rd["grupo_id"]) : 0,
                            NombreGrupo = rd["grupo"] != DBNull.Value ? rd["grupo"].ToString() : ""
                        });
                    }
                }
            }
            return lista;
        }

        public static Alumno ObtenerPorUsuario(int usuarioId)
        {
            return Listar().Find(a => a.UsuarioId == usuarioId);
        }

        // OBTENER POR ID
        public static Alumno Obtener(int id)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                string query = @"SELECT a.*, u.nombre, u.appaterno, u.apmaterno, ga.grupo_id, g.nombre as grupo
                                 FROM alumnos a
                                 JOIN usuarios u ON a.usuario_id = u.id
                                 LEFT JOIN grupo_alumno ga ON a.id = ga.alumno_id
                                 LEFT JOIN grupos g ON ga.grupo_id = g.id
                                 WHERE a.id=@id";
                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            return new Alumno
                            {
                                Id = Convert.ToInt32(rd["id"]),
                                UsuarioId = Convert.ToInt32(rd["usuario_id"]),
                                Carrera = rd["carrera"].ToString(),
                                Semestre = Convert.ToInt32(rd["semestre"]),
                                Estatus = rd["estatus"].ToString(),
                                NombreCompleto = $"{rd["nombre"]} {rd["appaterno"]} {rd["apmaterno"]}",
                                GrupoId = rd["grupo_id"] != DBNull.Value ? Convert.ToInt32(rd["grupo_id"]) : 0,
                                NombreGrupo = rd["grupo"] != DBNull.Value ? rd["grupo"].ToString() : ""
                            };
                        }
                    }
                }
            }
            return null;
        }

        // CREAR
        public static int Crear(Alumno a)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand(
                    "INSERT INTO alumnos(usuario_id, carrera, semestre, estatus) VALUES(@u,@c,@s,@e); SELECT LAST_INSERT_ID();", con);
                cmd.Parameters.AddWithValue("@u", a.UsuarioId);
                cmd.Parameters.AddWithValue("@c", a.Carrera);
                cmd.Parameters.AddWithValue("@s", a.Semestre);
                cmd.Parameters.AddWithValue("@e", a.Estatus);
                a.Id = Convert.ToInt32(cmd.ExecuteScalar());
                return a.Id;
            }
        }

        // EDITAR
        public static void Editar(Alumno a)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand(
                    "UPDATE alumnos SET carrera=@c, semestre=@s, estatus=@e WHERE id=@id", con);
                cmd.Parameters.AddWithValue("@c", a.Carrera);
                cmd.Parameters.AddWithValue("@s", a.Semestre);
                cmd.Parameters.AddWithValue("@e", a.Estatus);
                cmd.Parameters.AddWithValue("@id", a.Id);
                cmd.ExecuteNonQuery();
            }
        }

        // ELIMINAR
        public static void Eliminar(int id)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand("DELETE FROM alumnos WHERE id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

       
    }
}