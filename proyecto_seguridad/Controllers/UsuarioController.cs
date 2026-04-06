using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using proyecto_seguridad.Models;
using System.Linq;

namespace proyecto_seguridad.Controllers
{
    public class UsuarioController : Controller
    {
        private bool EsAdmin()
        {
            int? rol = HttpContext.Session.GetInt32("rol");
            return rol != null && rol == 1;
        }

        public IActionResult Index()
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Login");

            ViewBag.Grupos = Grupo.Listar();
            ViewBag.Materias = Materia.Listar();

            
            var usuarios = Usuario.Listar();
            return View("~/Views/Usuario/Index.cshtml", usuarios);
        }


        // CREAR USUARIO
        public IActionResult Crear()
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Login");

            ViewBag.Grupos = Grupo.Listar();
            ViewBag.Materias = Materia.Listar();
            return View("~/Views/Usuario/Crear.cshtml", new Usuario());
        }

        [HttpPost]
        public IActionResult Crear(
            Usuario u,
            string rol,
            int? grupoId,
            string carrera,
            int? semestre,
            int[] materiasSeleccionadas,
            int[] gruposMaterias)
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Login");

            // 1️⃣ Crear usuario
            Usuario.Crear(u);
            var usuarioId = Usuario.Listar().Last().Id; // id del usuario recién creado

            if (rol == "Alumno")
            {
                // 2️⃣ Crear alumno
                Alumno a = new Alumno
                {
                    UsuarioId = usuarioId,
                    Carrera = carrera,
                    Semestre = semestre ?? 1,
                    Estatus = "Activo"
                };
                Alumno.Crear(a);

                // 3️⃣ Asignar grupo
                if (grupoId.HasValue)
                {
                    GrupoAlumno.Asignar(grupoId.Value, a.Id);
                }

                // 4️⃣ Asignar materias al grupo
                if (materiasSeleccionadas != null && grupoId.HasValue)
                {
                    foreach (var matId in materiasSeleccionadas)
                    {
                        GrupoMateria.Asignar(grupoId.Value, matId);
                    }
                }
            }
            else if (rol == "Docente")
            {
                // 2️⃣ Crear docente
                Docente d = new Docente
                {
                    UsuarioId = usuarioId,
                    Carrera = carrera
                };
                Docente.Crear(d);

                // 3️⃣ Asignar materias al docente
                if (materiasSeleccionadas != null)
                {
                    Materia.ActualizarMateriasDocente(d.Id, materiasSeleccionadas);
                }

                // 4️⃣ Asignar grupos a las materias del docente
                if (gruposMaterias != null && materiasSeleccionadas != null)
                {
                    GrupoMateria.ActualizarGruposDocente(d.Id, gruposMaterias, materiasSeleccionadas);
                }
            }

            return RedirectToAction("Index");
        }

        // EDITAR USUARIO
        public IActionResult Editar(int id)
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Login");

            var usuario = Usuario.Obtener(id);
            ViewBag.Grupos = Grupo.Listar();
            ViewBag.Materias = Materia.Listar();
            return View("~/Views/Usuario/Editar.cshtml", usuario);
        }

        [HttpPost]
        public IActionResult Editar(
            Usuario u,
            string rol,
            int? grupoId,
            string carrera,
            int? semestre,
            int[] materiasSeleccionadas,
            int[] gruposMaterias)
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Login");

            // 1️⃣ Actualizar usuario
            Usuario.Editar(u);

            // 2️⃣ Actualizar Alumno o Docente según rol
            if (rol == "Alumno")
            {
                var alumno = Alumno.ObtenerPorUsuario(u.Id);
                if (alumno != null)
                {
                    alumno.Carrera = carrera;
                    alumno.Semestre = semestre ?? alumno.Semestre;
                    Alumno.Editar(alumno);

                    if (grupoId.HasValue)
                    {
                        GrupoAlumno.Asignar(grupoId.Value, alumno.Id);
                    }

                    if (materiasSeleccionadas != null && grupoId.HasValue)
                    {
                        foreach (var matId in materiasSeleccionadas)
                        {
                            GrupoMateria.Asignar(grupoId.Value, matId);
                        }
                    }
                }
            }
            else if (rol == "Docente")
            {
                var docente = Docente.Obtener(u.Id);
                if (docente != null)
                {
                    docente.Carrera = carrera;
                    Docente.Editar(docente);

                    if (materiasSeleccionadas != null)
                        Materia.ActualizarMateriasDocente(docente.Id, materiasSeleccionadas);

                    if (gruposMaterias != null && materiasSeleccionadas != null)
                        GrupoMateria.ActualizarGruposDocente(docente.Id, gruposMaterias, materiasSeleccionadas);
                }
            }

            return RedirectToAction("Index");
        }

        // ELIMINAR USUARIO
        public IActionResult Eliminar(int id)
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Login");

            Usuario.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}