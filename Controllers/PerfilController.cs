using MediTwin.Data;
using MediTwin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediTwin.Controllers
{
    public class PerfilController : Controller
    {
        private readonly AppDbContext _context;

        public PerfilController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================
        // VER PERFIL
        // ==========================
        public async Task<IActionResult> Index()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var usuario = await _context.Usuarios
                .Include(u => u.Medicamentos)
                .FirstOrDefaultAsync(u => u.Id == usuarioId);

            if (usuario == null)
            {
                return NotFound();
            }

            Console.WriteLine("========== DATOS DEL USUARIO ==========");
Console.WriteLine(usuario.Nombre);
Console.WriteLine(usuario.Edad);
Console.WriteLine(usuario.Peso);
Console.WriteLine(usuario.TipoPaciente);
Console.WriteLine(usuario.Diagnostico);
Console.WriteLine(usuario.Observaciones);
Console.WriteLine("=======================================");

return View(usuario);
        }

        // ==========================
        // EDITAR PERFIL (GET)
        // ==========================
        [HttpGet]
        public async Task<IActionResult> Editar()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == usuarioId);

            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // ==========================
        // EDITAR PERFIL (POST)
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Usuario usuario)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            // ==========================
            // VER QUÉ ENVÍA EL FORMULARIO
            // ==========================
            Console.WriteLine("========================================");
            Console.WriteLine("DATOS RECIBIDOS DEL FORMULARIO");
            Console.WriteLine("========================================");

            foreach (var item in Request.Form)
            {
                Console.WriteLine($"{item.Key} = {item.Value}");
            }

            Console.WriteLine("========================================");

            // Quitar validaciones de campos que no se editan
            ModelState.Remove(nameof(Usuario.Correo));
            ModelState.Remove(nameof(Usuario.Contrasena));
            ModelState.Remove(nameof(Usuario.Medicamentos));
            ModelState.Remove(nameof(Usuario.Alarmas));
            ModelState.Remove(nameof(Usuario.HistorialAlarmas));

            // ==========================
            // DEPURACIÓN DEL MODELSTATE
            // ==========================
            if (!ModelState.IsValid)
            {
                Console.WriteLine("========================================");
                Console.WriteLine("ERRORES DEL MODELSTATE");
                Console.WriteLine("========================================");

                foreach (var campo in ModelState)
                {
                    Console.WriteLine($"CAMPO: {campo.Key}");

                    foreach (var error in campo.Value.Errors)
                    {
                        Console.WriteLine($"ERROR: {error.ErrorMessage}");
                    }
                }

                Console.WriteLine("========================================");

                return View(usuario);
            }

            var usuarioDb = await _context.Usuarios.FindAsync(usuarioId);

            if (usuarioDb == null)
            {
                return NotFound();
            }

            usuarioDb.Nombre = usuario.Nombre;
            usuarioDb.Edad = usuario.Edad;
            usuarioDb.Peso = usuario.Peso;
            usuarioDb.TipoPaciente = usuario.TipoPaciente;
            usuarioDb.Diagnostico = usuario.Diagnostico;
            usuarioDb.Observaciones = usuario.Observaciones;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Perfil actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}