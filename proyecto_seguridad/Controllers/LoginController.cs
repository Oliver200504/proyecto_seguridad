using Microsoft.AspNetCore.Mvc;
using proyecto_seguridad.Models;


namespace proyecto_seguridad.Controllers
{
    public class LoginController : Controller
    {
        // VISTA DE LOGIN
        public IActionResult Index()
        {
            return View("~/Views/Login/Index.cshtml");
        }

        // PROCESAR LOGIN
        [HttpPost]
        public IActionResult Index(string correo, string password)
        {
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Correo y contraseña son requeridos";
                return View("~/Views/Login/Index.cshtml");
            }

            Usuario usuario = Usuario.Login(correo, password);

            if (usuario == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos";
                return View("~/Views/Login/Index.cshtml");
            }

            // Guardar datos en sesión
            HttpContext.Session.SetInt32("id", usuario.Id);
            HttpContext.Session.SetInt32("rol", usuario.RolId);
            HttpContext.Session.SetString("nombre", usuario.NombreCompleto);

            // Redireccionar según rol
            if (usuario.RolId == 1)        // Administrador
                return RedirectToAction("Index", "Usuario");
            else if (usuario.RolId == 2)   // Docente
                return RedirectToAction("Index", "Docente");
            else                            // Alumno
                return RedirectToAction("Index", "Alumno");
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}