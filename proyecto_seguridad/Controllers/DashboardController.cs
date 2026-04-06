using Microsoft.AspNetCore.Mvc;
using proyecto_seguridad.Models;

namespace proyecto_seguridad.Controllers
{
    public class DashboardController : Controller
    {
        private bool EsAdmin()
        {
            int? rol = HttpContext.Session.GetInt32("rol");
            return rol != null && rol == 1;
        }

        public IActionResult Index()
        {
            if (!EsAdmin()) return RedirectToAction("Index", "Login");

            var model = new
            {
                Usuarios = Usuario.Listar(),
                Grupos = Grupo.Listar(),
                Materias = Materia.Listar()
            };

            return View("~/Views/Dashboard/AdminDashboard.cshtml", model);
        }
    }
}
