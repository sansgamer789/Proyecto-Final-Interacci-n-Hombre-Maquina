using Microsoft.AspNetCore.Mvc;
using MediTwin.Data;
using MediTwin.Models;
using System.Linq;


namespace MediTwin.Controllers
{
    public class UsuariosController : Controller
    {

        private readonly AppDbContext _context;


        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }



        // ==========================
        // REGISTRO
        // ==========================

        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }




        [HttpPost]
        public IActionResult Registro(Usuario usuario)
        {

            if(ModelState.IsValid)
            {

                _context.Usuarios.Add(usuario);

                _context.SaveChanges();


                return RedirectToAction("Login");

            }


            return View(usuario);

        }





        // ==========================
        // LOGIN
        // ==========================


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }





        [HttpPost]
        public IActionResult Login(
            string correo,
            string contrasena)
        {


            var usuario =
                _context.Usuarios
                .FirstOrDefault(
                    u =>
                    u.Correo == correo &&
                    u.Contrasena == contrasena
                );



            if(usuario == null)
            {

                ViewBag.Error =
                    "Correo o contraseña incorrectos";


                return View();

            }



            HttpContext.Session.SetInt32(
                "UsuarioId",
                usuario.Id
            );



            HttpContext.Session.SetString(
                "UsuarioNombre",
                usuario.Nombre
            );



            return RedirectToAction(
                "Index",
                "Home"
            );

        }





        // ==========================
        // CERRAR SESION
        // ==========================


        public IActionResult Logout()
        {

            HttpContext.Session.Clear();


            return RedirectToAction("Login");

        }

    }
}