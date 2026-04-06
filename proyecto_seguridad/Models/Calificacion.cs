namespace proyecto_seguridad.Models
{
    using MySql.Data.MySqlClient;
    using proyecto_seguridad.Data;
    using System.Collections.Generic;

    public class Calificacion
    {
        public int Id { get; set; }
        public int AlumnoId { get; set; }
        public int DocenteId { get; set; }
        public int MateriaId { get; set; }
        public string NombreAlumno { get; set; }
        public string Materia { get; set; }
        public int Parcial1 { get; set; }
        public int Parcial2 { get; set; }
        public int Parcial3 { get; set; }
        public int Final { get; set; }
        public double Promedio { get; set; }

        public void CalcularPromedio()
        {
            Promedio = (Parcial1 + Parcial2 + Parcial3 + Final) / 3.0;
        }

        // LISTAR TODAS
        public static List<Calificacion> Listar()
        {
            var lista = new List<Calificacion>();
            var con = Conexion.conectar();
            con.Open();

            string query = @"SELECT c.*, u.nombre, u.appaterno, u.apmaterno, m.nombre as materia
                             FROM calificaciones c
                             JOIN alumnos a ON c.alumno_id = a.id
                             JOIN usuarios u ON a.usuario_id = u.id
                             JOIN materias m ON c.materia_id = m.id";

            var cmd = new MySqlCommand(query, con);
            var rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                var c = new Calificacion
                {
                    Id = (int)rd["id"],
                    AlumnoId = (int)rd["alumno_id"],
                    DocenteId = (int)rd["docente_id"],
                    MateriaId = (int)rd["materia_id"],
                    NombreAlumno = $"{rd["nombre"]} {rd["appaterno"]} {rd["apmaterno"]}",
                    Materia = rd["materia"].ToString(),
                    Parcial1 = (int)rd["parcial1"],
                    Parcial2 = (int)rd["parcial2"],
                    Parcial3 = (int)rd["parcial3"],
                    Final = (int)rd["final"]
                };
                c.CalcularPromedio();
                lista.Add(c);
            }

            return lista;
        }

        // CREAR
        public void Guardar()
        {
            var con = Conexion.conectar();
            con.Open();

            var cmd = new MySqlCommand(
                "INSERT INTO calificaciones(alumno_id, docente_id, materia_id, parcial1, parcial2, parcial3, final) " +
                "VALUES(@a,@d,@m,@p1,@p2,@p3,@f)", con);

            cmd.Parameters.AddWithValue("@a", AlumnoId);
            cmd.Parameters.AddWithValue("@d", DocenteId);
            cmd.Parameters.AddWithValue("@m", MateriaId);
            cmd.Parameters.AddWithValue("@p1", Parcial1);
            cmd.Parameters.AddWithValue("@p2", Parcial2);
            cmd.Parameters.AddWithValue("@p3", Parcial3);
            cmd.Parameters.AddWithValue("@f", Final);
            cmd.ExecuteNonQuery();
        }

        // EDITAR
        public void Actualizar()
        {
            var con = Conexion.conectar();
            con.Open();

            var cmd = new MySqlCommand(
                "UPDATE calificaciones SET parcial1=@p1, parcial2=@p2, parcial3=@p3, final=@f WHERE id=@id", con);

            cmd.Parameters.AddWithValue("@p1", Parcial1);
            cmd.Parameters.AddWithValue("@p2", Parcial2);
            cmd.Parameters.AddWithValue("@p3", Parcial3);
            cmd.Parameters.AddWithValue("@f", Final);
            cmd.Parameters.AddWithValue("@id", Id);
            cmd.ExecuteNonQuery();
        }

        // ELIMINAR
        public static void Eliminar(int id)
        {
            var con = Conexion.conectar();
            con.Open();

            var cmd = new MySqlCommand("DELETE FROM calificaciones WHERE id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}