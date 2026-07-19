using System.ComponentModel.DataAnnotations;

namespace MediTwin.Models
{
    public class Usuario
    {

        public int Id { get; set; }



        // ==========================
        // DATOS PERSONALES
        // ==========================


        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Display(Name = "Nombre completo")]
        public string Nombre { get; set; } = "";



        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress]
        public string Correo { get; set; } = "";



        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        public string Contrasena { get; set; } = "";



        public DateTime FechaRegistro { get; set; }
            = DateTime.Now;




        // ==========================
        // PERFIL DEL PACIENTE
        // ==========================


        [Display(Name = "Edad")]
        public int Edad { get; set; }



        [Display(Name = "Peso (kg)")]
        public decimal Peso { get; set; }



        [Display(Name = "Tipo de paciente")]
        public string TipoPaciente { get; set; } = "";



        [Display(Name = "Diagnóstico")]
        public string Diagnostico { get; set; } = "";



        [Display(Name = "Observaciones médicas")]
        public string Observaciones { get; set; } = "";





        // ==========================
        // RELACIONES
        // ==========================


        public ICollection<Medicamento> Medicamentos { get; set; }
            = new List<Medicamento>();



        public ICollection<Alarma> Alarmas { get; set; }
            = new List<Alarma>();



        public ICollection<HistorialAlarma> HistorialAlarmas { get; set; }
            = new List<HistorialAlarma>();


    }
}