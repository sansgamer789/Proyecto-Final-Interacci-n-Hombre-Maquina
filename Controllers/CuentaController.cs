using Microsoft.AspNetCore.Mvc;
using MediTwin.Data;
using MediTwin.Models;

namespace MediTwin.Controllers
{
    public class CuentaController : Controller
    {

        private readonly AppDbContext _context;


        public CuentaController(AppDbContext context)
        {
            _context = context;
        }



        // ==========================
        // LOGIN GET
        // ==========================

        [HttpGet]
        public IActionResult Login()
        {

            // Si ya inició sesión,
            // no volver al login

            var usuarioId =
                HttpContext.Session.GetInt32("UsuarioId");


            if(usuarioId != null)
            {
                return RedirectToAction(
                    "Index",
                    "Home"
                );
            }


            return View();

        }





        // ==========================
        // LOGIN POST
        // ==========================

        [HttpPost]
public IActionResult Login(
    string correo,
    string contrasena)
{

    var usuario =
        _context.Usuarios
        .FirstOrDefault(u =>
            u.Correo == correo &&
            u.Contrasena == contrasena
        );


    if(usuario == null)
    {
        ViewBag.Error =
            "Correo o contraseña incorrectos.";

        return View();
    }



    HttpContext.Session.SetInt32(
        "UsuarioId",
        usuario.Id
    );


    HttpContext.Session.SetString(
        "Nombre",
        usuario.Nombre
    );


    return RedirectToAction(
        "Index",
        "Home"
    );

}






        // ==========================
        // REGISTRO GET
        // ==========================


        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }







        // ==========================
        // REGISTRO POST
        // ==========================


        [HttpPost]
        public IActionResult Registro(
            Usuario usuario)
        {


            if(_context.Usuarios.Any(
                u=>u.Correo == usuario.Correo))
            {

                ViewBag.Error =
                    "Ese correo ya está registrado.";


                return View(usuario);

            }



            usuario.FechaRegistro =
                DateTime.Now;



            _context.Usuarios.Add(usuario);


            _context.SaveChanges();



            return RedirectToAction(
                "Login"
            );

        }







        // ==========================
        // LOGOUT
        // ==========================

        public IActionResult Logout()
        {

            HttpContext.Session.Clear();


            return RedirectToAction(
                "Login"
            );

        }


    }
}