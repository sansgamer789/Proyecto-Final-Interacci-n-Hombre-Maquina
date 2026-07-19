namespace MediTwin.Models.ViewModels
{
    public class DashboardViewModel
    {
        public string NombreUsuario { get; set; }

        public int TotalMedicamentos { get; set; }

        public int TotalAlarmas { get; set; }

        public int MedicamentosTomadosHoy { get; set; }

        public int ProgresoDia { get; set; }

        public string ProximoMedicamento { get; set; }

        public string HoraProximaToma { get; set; }
    }
}