using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using proyecto_seguridad.Models;
using System.Collections.Generic;

namespace proyecto_seguridad.Controllers
{
    public class GrupoController : Controller
    {
        // LISTAR GRUPOS
        public IActionResult Index()
        {
            var grupos = Grupo.Listar(); 
            return View(grupos);         
        }

        // CREAR GRUPO
        public IActionResult Crear()
        {
            return View(new Grupo()); 
        }

        [HttpPost]
        public IActionResult Crear(Grupo g)
        {
            Grupo.Crear(g);
            return RedirectToAction("Index");
        }

        // ELIMINAR GRUPO
        public IActionResult Eliminar(int id)
        {
            Grupo.Eliminar(id);
            return RedirectToAction("Index");
        }

        // ASIGNAR ALUMNOS
        [Authorize(Roles = "Admin")]
        public IActionResult AsignarAlumnos(int id)
        {
            ViewBag.GrupoId = id;
            ViewBag.Alumnos = Usuario.Listar().FindAll(u => u.RolId == 3); // solo alumnos
            ViewBag.Asignados = GrupoAlumno.ListarAlumnosPorGrupo(id);
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult AsignarAlumnos(int grupoId, int[] alumnos)
        {
            // eliminar asignaciones antiguas
            var actuales = GrupoAlumno.ListarAlumnosPorGrupo(grupoId);
            foreach (var a in actuales)
                GrupoAlumno.Eliminar(grupoId, a);

            // asignar nuevas
            foreach (var a in alumnos)
                GrupoAlumno.Asignar(grupoId, a);

            return RedirectToAction("Index");
        }
    }
}