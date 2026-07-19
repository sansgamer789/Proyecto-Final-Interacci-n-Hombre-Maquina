using Microsoft.AspNetCore.Mvc;
using MediTwin.Data;
using MediTwin.Models;

namespace MediTwin.Controllers
{
    public class MedicamentosController : BaseController
    {

        private readonly AppDbContext _context;


        public MedicamentosController(AppDbContext context)
        {
            _context = context;
        }




        // ==========================
        // LISTAR MEDICAMENTOS
        // ==========================

        public IActionResult Index()
        {

            int usuarioId = UsuarioIdActual();


            var medicamentos = _context.Medicamentos
                .Where(m => m.UsuarioId == usuarioId)
                .ToList();


            return View(medicamentos);

        }






        // ==========================
        // CREAR GET
        // ==========================

        [HttpGet]
        public IActionResult Crear()
        {

            return View();

        }






        // ==========================
        // CREAR POST
        // ==========================

        [HttpPost]
        public IActionResult Crear(Medicamento medicamento)
        {

            if(ModelState.IsValid)
            {

                medicamento.UsuarioId = UsuarioIdActual();


                _context.Medicamentos.Add(medicamento);


                _context.SaveChanges();


                return RedirectToAction(nameof(Index));

            }


            return View(medicamento);

        }








        // ==========================
        // EDITAR GET
        // ==========================

        [HttpGet]
        public IActionResult Editar(int id)
        {

            int usuarioId = UsuarioIdActual();


            var medicamento = _context.Medicamentos
                .FirstOrDefault(m =>
                    m.Id == id &&
                    m.UsuarioId == usuarioId
                );


            if(medicamento == null)
            {
                return NotFound();
            }


            return View(medicamento);

        }







        // ==========================
        // EDITAR POST
        // ==========================

        [HttpPost]
        public IActionResult Editar(Medicamento medicamento)
        {

            int usuarioId = UsuarioIdActual();


            var existente = _context.Medicamentos
                .FirstOrDefault(m =>
                    m.Id == medicamento.Id &&
                    m.UsuarioId == usuarioId
                );


            if(existente == null)
            {
                return NotFound();
            }



            existente.Nombre = medicamento.Nombre;
            existente.Descripcion = medicamento.Descripcion;
            existente.Dosis = medicamento.Dosis;
            existente.DosisNinos = medicamento.DosisNinos;
            existente.Frecuencia = medicamento.Frecuencia;
            existente.Presentacion = medicamento.Presentacion;
            existente.Indicaciones = medicamento.Indicaciones;
            existente.Contraindicaciones = medicamento.Contraindicaciones;
            existente.MaximoDiario = medicamento.MaximoDiario;
            existente.Laboratorio = medicamento.Laboratorio;
            existente.RequiereReceta = medicamento.RequiereReceta;
            existente.Efectos = medicamento.Efectos;
            existente.ImagenUrl = medicamento.ImagenUrl;



            _context.SaveChanges();



            return RedirectToAction(nameof(Index));

        }








        // ==========================
        // ELIMINAR
        // ==========================

        [HttpPost]
        public IActionResult Eliminar(int id)
        {

            int usuarioId = UsuarioIdActual();



            var medicamento = _context.Medicamentos
                .FirstOrDefault(m =>
                    m.Id == id &&
                    m.UsuarioId == usuarioId
                );



            if(medicamento == null)
            {
                return NotFound();
            }



            _context.Medicamentos.Remove(medicamento);


            _context.SaveChanges();



            return RedirectToAction(nameof(Index));

        }


    }
}