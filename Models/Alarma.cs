using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediTwin.Models
{

    public enum EstadoAlarma
    {
        Pendiente,
        Tomado,
        Pospuesto,
        Cancelado
    }



    public class Alarma
    {

        public int Id { get; set; }



        [Required]
        [Display(Name = "Medicamento")]
        public int MedicamentoId { get; set; }



        [ForeignKey("MedicamentoId")]
        public Medicamento? Medicamento { get; set; }




        // ==========================
        // USUARIO
        // ==========================


        public int UsuarioId { get; set; }


        public Usuario? Usuario { get; set; }





        [Required]
        [Display(Name = "Hora de inicio")]
        public DateTime HoraInicio { get; set; }




        [Required]
        [Range(1,24)]
        [Display(Name = "Cada cuántas horas")]
        public int IntervaloHoras { get; set; }




        [Display(Name = "Próxima toma")]
        public DateTime ProximaToma { get; set; }





        [Display(Name = "Última toma")]
        public DateTime? UltimaToma { get; set; }





        [Display(Name = "Estado")]
        public EstadoAlarma Estado { get; set; }
            = EstadoAlarma.Pendiente;




        [Display(Name = "Alarma activa")]
        public bool Activa { get; set; }
            = true;




        [Display(Name = "Reproducir sonido")]
        public bool Sonido { get; set; }
            = true;




        [Display(Name = "Permitir posponer")]
        public bool PermitirPosponer { get; set; }
            = true;




        [Display(Name = "Minutos para posponer")]
        public int MinutosPosponer { get; set; }
            = 10;




        [Display(Name = "Observaciones")]
        public string? Observaciones { get; set; }


    }

}