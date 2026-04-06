using Microsoft.AspNetCore.Mvc;
using proyecto_seguridad.Models;
using System.Linq;

namespace proyecto_seguridad.Controllers
{
    public class AlumnoController : Controller
    {
        // LISTAR ALUMNOS
        public IActionResult Index()
        {
            int alumnoId = HttpContext.Session.GetInt32("id") ?? 0;
            var alumno = Alumno.Obtener(alumnoId);

            if (alumno == null) return RedirectToAction("Index", "Login");

            // Llenamos la lista de calificaciones
            alumno.CargarCalificaciones();

            return View("~/Views/Alumno/Index.cshtml", alumno);
        }

        // CREAR
        public IActionResult Crear()
        {
            ViewBag.Usuarios = Usuario.Listar().Where(u => u.RolId == 3).ToList();
            ViewBag.Grupos = Grupo.Listar();
            return View("~/Views/Alumno/Crear.cshtml");
        }

        [HttpPost]
        public IActionResult Crear(Alumno a, int grupoId)
        {
            Alumno.Crear(a); // ahora devuelve ID válido
            GrupoAlumno.Asignar(grupoId, a.Id);
            return RedirectToAction("Index");
        }

        // EDITAR
        public IActionResult Editar(int id)
        {
            var alumno = Alumno.Obtener(id);
            ViewBag.Usuarios = Usuario.Listar().Where(u => u.RolId == 3).ToList();
            ViewBag.Grupos = Grupo.Listar();
            ViewBag.GrupoActual = GrupoAlumno.ObtenerGrupoDelAlumno(id);
            return View("~/Views/Alumno/Editar.cshtml", alumno);
        }

        [HttpPost]
        public IActionResult Editar(Alumno a, int grupoId)
        {
            Alumno.Editar(a);
            GrupoAlumno.CambiarGrupo(a.Id, grupoId);
            return RedirectToAction("Index");
        }

        // ELIMINAR
        public IActionResult Eliminar(int id)
        {
            // primero eliminar relación con grupo
            var grupoId = GrupoAlumno.ObtenerGrupoDelAlumno(id);
            if (grupoId != 0)
                GrupoAlumno.Eliminar(grupoId, id);

            Alumno.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}