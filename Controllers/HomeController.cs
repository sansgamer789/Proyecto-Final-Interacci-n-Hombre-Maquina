using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediTwin.Data;
using MediTwin.Models.ViewModels;

namespace MediTwin.Controllers
{
    public class HomeController : BaseController
    {

        private readonly AppDbContext _context;


        public HomeController(AppDbContext context)
        {
            _context = context;
        }



        // ==========================
        // DASHBOARD
        // ==========================

        public async Task<IActionResult> Index()
        {


            int usuarioId = UsuarioIdActual();



            // ==========================
            // TOTAL MEDICAMENTOS
            // ==========================

            var totalMedicamentos =
                await _context.Medicamentos
                .CountAsync(m =>
                    m.UsuarioId == usuarioId
                );





            // ==========================
            // TOTAL ALARMAS ACTIVAS
            // ==========================

            var totalAlarmas =
                await _context.Alarmas
                .CountAsync(a =>
                    a.UsuarioId == usuarioId &&
                    a.Activa
                );






            // ==========================
            // MEDICAMENTOS TOMADOS HOY
            // ==========================

            var inicio =
                DateTime.Today;


            var fin =
                inicio.AddDays(1);



            var medicamentosTomadosHoy =
                await _context.HistorialAlarmas
                .CountAsync(h =>
                    h.UsuarioId == usuarioId &&
                    h.FechaHora >= inicio &&
                    h.FechaHora < fin &&
                    h.Estado == "Tomado"
                );







            // ==========================
            // PROGRESO DEL DIA
            // ==========================

            var progreso =
                totalAlarmas == 0
                ?
                0
                :
                (int)Math.Round(
                    (double)medicamentosTomadosHoy
                    *
                    100
                    /
                    totalAlarmas
                );







            // ==========================
            // PROXIMA TOMA
            // ==========================

            var ahora =
                DateTime.Now;



            var proximaAlarma =
                await _context.Alarmas
                .Include(a => a.Medicamento)
                .Where(a =>
                    a.UsuarioId == usuarioId &&
                    a.Activa &&
                    a.ProximaToma >= ahora
                )
                .OrderBy(a => a.ProximaToma)
                .FirstOrDefaultAsync();







            // ==========================
            // CREAR MODELO
            // ==========================

            var model =
                new DashboardViewModel
                {


                    NombreUsuario =
                        HttpContext.Session.GetString("Nombre")
                        ??
                        "Usuario",




                    TotalMedicamentos =
                        totalMedicamentos,




                    TotalAlarmas =
                        totalAlarmas,




                    MedicamentosTomadosHoy =
                        medicamentosTomadosHoy,




                    ProgresoDia =
                        progreso,




                    ProximoMedicamento =
                        proximaAlarma?
                        .Medicamento?
                        .Nombre
                        ??
                        "Sin próximas tomas",





                    HoraProximaToma =
                        proximaAlarma == null
                        ?
                        "--:--"
                        :
                        proximaAlarma.ProximaToma
                        .ToString("hh:mm tt")

                };





            return View(model);

        }

    }
}