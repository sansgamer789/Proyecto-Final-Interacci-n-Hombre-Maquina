using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediTwin.Data;
using MediTwin.Models;

namespace MediTwin.Controllers
{
    public class AlarmasController : BaseController
    {

        private readonly AppDbContext _context;


        public AlarmasController(AppDbContext context)
        {
            _context = context;
        }




        // ==========================
        // LISTAR
        // ==========================

        public IActionResult Index()
        {

            int usuarioId = UsuarioIdActual();


            var alarmas =
                _context.Alarmas
                .Include(a => a.Medicamento)
                .Where(a =>
                    a.UsuarioId == usuarioId &&
                    a.Activa
                )
                .OrderBy(a => a.ProximaToma)
                .ToList();



            ViewBag.Medicamentos =
                _context.Medicamentos
                .Where(m =>
                    m.UsuarioId == usuarioId
                )
                .ToList();



            return View(alarmas);

        }







        // ==========================
        // CREAR
        // ==========================

        [HttpPost]
        public IActionResult Crear(Alarma alarma)
        {

            alarma.UsuarioId =
                UsuarioIdActual();


            alarma.Activa = true;


            alarma.Estado =
                EstadoAlarma.Pendiente;


            alarma.UltimaToma = null;


            alarma.HoraInicio =
                DateTime.SpecifyKind(
                    alarma.HoraInicio,
                    DateTimeKind.Local
                );


            alarma.ProximaToma =
                alarma.HoraInicio;



            _context.Alarmas.Add(alarma);


            _context.SaveChanges();



            return RedirectToAction(nameof(Index));

        }








        // ==========================
        // OBTENER PARA JAVASCRIPT
        // ==========================

        [HttpGet]
        public IActionResult ObtenerAlarmas()
        {

            int usuarioId =
                UsuarioIdActual();



            var alarmas =
                _context.Alarmas
                .Include(a => a.Medicamento)
                .Where(a =>
                    a.UsuarioId == usuarioId &&
                    a.Activa &&
                    a.Estado == EstadoAlarma.Pendiente
                )
                .Select(a => new
                {

                    id = a.Id,


                    medicamento =
                        a.Medicamento != null
                        ?
                        a.Medicamento.Nombre
                        :
                        "Sin medicamento",


                    proximaToma =
                        a.ProximaToma,


                    sonido =
                        a.Sonido

                })
                .ToList();



            return Json(alarmas);

        }








        // ==========================
        // TOMADO
        // ==========================

        [HttpPost]
        public IActionResult Tomado(int id)
        {

            int usuarioId =
                UsuarioIdActual();



            var alarma =
                _context.Alarmas
                .Include(a => a.Medicamento)
                .FirstOrDefault(a =>
                    a.Id == id &&
                    a.UsuarioId == usuarioId
                );



            if(alarma == null)
            {
                return NotFound();
            }




            alarma.UltimaToma =
                DateTime.Now;



            alarma.ProximaToma =
                alarma.ProximaToma
                .AddHours(
                    alarma.IntervaloHoras
                );



            alarma.Estado =
                EstadoAlarma.Pendiente;




            var historial =
                new HistorialAlarma
                {

                    AlarmaId =
                        alarma.Id,


                    UsuarioId =
                        usuarioId,


                    Medicamento =
                        alarma.Medicamento?.Nombre
                        ??
                        "Sin medicamento",


                    FechaHora =
                        DateTime.Now,


                    Estado =
                        "Tomado"

                };




            _context.HistorialAlarmas.Add(historial);


            _context.SaveChanges();



            return Ok();

        }









        // ==========================
        // POSPONER
        // ==========================

        [HttpPost]
        public IActionResult Posponer(int id)
        {

            var alarma =
                _context.Alarmas
                .FirstOrDefault(a =>
                    a.Id == id &&
                    a.UsuarioId ==
                    UsuarioIdActual()
                );



            if(alarma == null)
            {
                return NotFound();
            }



            alarma.ProximaToma =
                DateTime.Now.AddMinutes(
                    alarma.MinutosPosponer
                );


            alarma.Estado =
                EstadoAlarma.Pendiente;



            _context.SaveChanges();


            return Ok();

        }









        // ==========================
        // ELIMINAR
        // ==========================

        [HttpPost]
        public IActionResult Eliminar(int id)
        {

            var alarma =
                _context.Alarmas
                .FirstOrDefault(a =>
                    a.Id == id &&
                    a.UsuarioId ==
                    UsuarioIdActual()
                );



            if(alarma == null)
            {
                return NotFound();
            }



            _context.Alarmas.Remove(alarma);


            _context.SaveChanges();



            return RedirectToAction(nameof(Index));

        }










        // ==========================
        // EDITAR GET
        // ==========================

        [HttpGet]
        public IActionResult Editar(int id)
        {

            var alarma =
                _context.Alarmas
                .Include(a => a.Medicamento)
                .FirstOrDefault(a =>
                    a.Id == id &&
                    a.UsuarioId ==
                    UsuarioIdActual()
                );



            if(alarma == null)
            {
                return NotFound();
            }



            ViewBag.Medicamentos =
                _context.Medicamentos
                .Where(m =>
                    m.UsuarioId ==
                    UsuarioIdActual()
                )
                .ToList();



            return View(alarma);

        }









        // ==========================
        // EDITAR POST
        // ==========================

        [HttpPost]
        public IActionResult Editar(Alarma alarma)
        {

            var alarmaBD =
                _context.Alarmas
                .FirstOrDefault(a =>
                    a.Id == alarma.Id &&
                    a.UsuarioId ==
                    UsuarioIdActual()
                );



            if(alarmaBD == null)
            {
                return NotFound();
            }



            alarmaBD.MedicamentoId =
                alarma.MedicamentoId;



            alarmaBD.HoraInicio =
                DateTime.SpecifyKind(
                    alarma.HoraInicio,
                    DateTimeKind.Local
                );



            alarmaBD.IntervaloHoras =
                alarma.IntervaloHoras;



            alarmaBD.Sonido =
                alarma.Sonido;



            alarmaBD.ProximaToma =
                alarmaBD.HoraInicio;



            alarmaBD.Estado =
                EstadoAlarma.Pendiente;



            _context.SaveChanges();



            return RedirectToAction(nameof(Index));

        }










        // ==========================
        // CAMBIAR ESTADO
        // ==========================

        [HttpPost]
        public IActionResult CambiarEstado(int id)
        {

            var alarma =
                _context.Alarmas
                .FirstOrDefault(a =>
                    a.Id == id &&
                    a.UsuarioId ==
                    UsuarioIdActual()
                );



            if(alarma == null)
            {
                return NotFound();
            }



            alarma.Activa =
                !alarma.Activa;



            alarma.Estado =
                alarma.Activa
                ?
                EstadoAlarma.Pendiente
                :
                EstadoAlarma.Cancelado;



            _context.SaveChanges();



            return RedirectToAction(nameof(Index));

        }

    }
}