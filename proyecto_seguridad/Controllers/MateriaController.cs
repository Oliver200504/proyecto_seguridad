using Microsoft.AspNetCore.Mvc;
using proyecto_seguridad.Models;

namespace proyecto_seguridad.Controllers
{
    public class MateriaController : Controller
    {
        // LISTAR MATERIAS
        public IActionResult Index()
        {
            var materias = Materia.Listar();
            return View(materias);
        }

        // CREAR MATERIA
        public IActionResult Crear()
        {
            ViewBag.Docentes = Usuario.Listar().Where(u => u.RolId == 2).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Materia m)
        {
            Materia.Crear(m);
            return RedirectToAction("Index");
        }

        // ELIMINAR MATERIA
        public IActionResult Eliminar(int id)
        {
            // primero eliminar relaciones con grupos
            var grupos = GrupoMateria.ListarGruposPorMateria(id);
            foreach (var g in grupos)
                GrupoMateria.Eliminar(g, id);

            Materia.Eliminar(id);
            return RedirectToAction("Index");
        }

        // ASIGNAR MATERIAS A GRUPOS
        public IActionResult AsignarGrupos(int id)
        {
            ViewBag.MateriaId = id;
            ViewBag.Grupos = Grupo.Listar();
            ViewBag.Asignados = GrupoMateria.ListarGruposPorMateria(id);
            return View();
        }

        [HttpPost]
        public IActionResult AsignarGrupos(int materiaId, int[] grupos)
        {
            // eliminar asignaciones antiguas
            var actuales = GrupoMateria.ListarGruposPorMateria(materiaId);
            foreach (var g in actuales)
                GrupoMateria.Eliminar(g, materiaId);

            // asignar nuevas
            foreach (var g in grupos)
                GrupoMateria.Asignar(g, materiaId);

            return RedirectToAction("Index");
        }
    }
}