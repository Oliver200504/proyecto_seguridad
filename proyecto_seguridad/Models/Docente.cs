using MySql.Data.MySqlClient;
using proyecto_seguridad.Data;
using System;
using System.Collections.Generic;

namespace proyecto_seguridad.Models
{
    public class Docente
    {
        public Usuario Usuario { get; set; }
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Carrera { get; set; }
        public string NombreCompleto { get; set; }
      

        // LISTAR TODOS
        public static List<Docente> Listar()
        {
            var lista = new List<Docente>();
            using (var con = Conexion.conectar())
            {
                con.Open();
                string query = @"SELECT d.*, u.nombre, u.appaterno, u.apmaterno
                                 FROM docentes d
                                 JOIN usuarios u ON d.usuario_id = u.id";
                using (var cmd = new MySqlCommand(query, con))
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        lista.Add(new Docente
                        {
                            Id = Convert.ToInt32(rd["id"]),
                            UsuarioId = Convert.ToInt32(rd["usuario_id"]),
                            Carrera = rd["carrera"].ToString(),
                            NombreCompleto = $"{rd["nombre"]} {rd["appaterno"]} {rd["apmaterno"]}"
                        });
                    }
                }
            }
            return lista;
        }

        // OBTENER POR ID
        public static Docente ObtenerPorUsuario(int usuarioId)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                string query = @"SELECT d.id as docenteId, d.usuario_id, d.carrera,
                                u.nombre, u.appaterno, u.apmaterno
                         FROM docentes d
                         JOIN usuarios u ON d.usuario_id = u.id
                         WHERE d.usuario_id=@uid";
                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@uid", usuarioId);
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            return new Docente
                            {
                                Id = Convert.ToInt32(rd["docenteId"]),
                                UsuarioId = Convert.ToInt32(rd["usuario_id"]),
                                Carrera = rd["carrera"].ToString(),
                                Usuario = new Usuario
                                {
                                    Id = Convert.ToInt32(rd["usuario_id"]),
                                    Nombre = rd["nombre"].ToString(),
                                    ApPaterno = rd["appaterno"].ToString(),
                                    ApMaterno = rd["apmaterno"].ToString()
                                },
                                NombreCompleto = $"{rd["nombre"]} {rd["appaterno"]} {rd["apmaterno"]}"
                            };
                        }
                    }
                }
            }
            return null;
        }
        public static Docente Obtener(int id)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                string query = @"SELECT d.*, u.id as usuarioId, u.nombre, u.appaterno, u.apmaterno
                         FROM docentes d
                         JOIN usuarios u ON d.usuario_id = u.id
                         WHERE d.id=@id";
                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            return new Docente
                            {
                                Id = Convert.ToInt32(rd["id"]),
                                UsuarioId = Convert.ToInt32(rd["usuario_id"]),
                                Carrera = rd["carrera"].ToString(),
                                Usuario = new Usuario
                                {
                                    Id = Convert.ToInt32(rd["usuario_id"]),
                                    Nombre = rd["nombre"].ToString(),
                                    ApPaterno = rd["appaterno"].ToString(),
                                    ApMaterno = rd["apmaterno"].ToString()
                                },
                                NombreCompleto = $"{rd["nombre"]} {rd["appaterno"]} {rd["apmaterno"]}"
                            };
                        }
                    }
                }
            }
            return null;
        }

        // CREAR
        public static int Crear(Docente d)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand(
                    "INSERT INTO docentes(usuario_id, carrera) VALUES(@u,@c); SELECT LAST_INSERT_ID();", con);
                cmd.Parameters.AddWithValue("@u", d.UsuarioId);
                cmd.Parameters.AddWithValue("@c", d.Carrera);
                d.Id = Convert.ToInt32(cmd.ExecuteScalar());
                return d.Id;
            }
        }

        // EDITAR
        public static void Editar(Docente d)
        {
            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand(
                    "UPDATE docentes SET carrera=@c WHERE id=@id", con);
                cmd.Parameters.AddWithValue("@c", d.Carrera);
                cmd.Parameters.AddWithValue("@id", d.Id);
                cmd.ExecuteNonQuery();
            }
        }

        // ELIMINAR
        public static void Eliminar(int id)
        {
            // eliminar materias asignadas primero
            var materias = Materia.ListarPorDocente(id);
            foreach (var m in materias)
                Materia.EliminarAsignacionDocente(id, m.Id);

            using (var con = Conexion.conectar())
            {
                con.Open();
                var cmd = new MySqlCommand("DELETE FROM docentes WHERE id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}