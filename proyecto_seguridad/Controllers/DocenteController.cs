using Microsoft.AspNetCore.Mvc;
using proyecto_seguridad.Models;

public class DocenteController : Controller
{

    public IActionResult Index()
    {
        int usuarioId = HttpContext.Session.GetInt32("id") ?? 0;
        if (usuarioId == 0)
            return RedirectToAction("Index", "Login");

        var docente = Docente.ObtenerPorUsuario(usuarioId);
        if (docente == null)
            return RedirectToAction("Index", "Login"); // sesión OK pero no se encontró el docente

        ViewBag.Grupos = Grupo.Listar();
        ViewBag.Materias = Materia.Listar();
        ViewBag.Alumnos = Alumno.Listar();

        return View(docente);
    }

    // REGISTRAR CALIFICACION (solo docente)
    [HttpPost]
    public IActionResult RegistrarCalificacion(int alumnoId, int materiaId, int p1, int p2, int p3, int final)
    {
        int docenteId = HttpContext.Session.GetInt32("id") ?? 0;
        var doc = Docente.Obtener(docenteId);

        Calificacion c = new Calificacion
        {
            AlumnoId = alumnoId,
            DocenteId = doc.Id,
            MateriaId = materiaId,
            Parcial1 = p1,
            Parcial2 = p2,
            Parcial3 = p3,
            Final = final
        };
        c.Guardar();
        return RedirectToAction("Index");
    }
}