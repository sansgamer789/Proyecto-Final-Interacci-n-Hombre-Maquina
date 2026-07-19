using System.ComponentModel.DataAnnotations;

namespace MediTwin.Models
{
    public class Medicamento
    {

        public int Id { get; set; }


        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string? Nombre { get; set; }



        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }



        [Display(Name = "Dosis Adultos")]
        public string? Dosis { get; set; }



        [Display(Name = "Dosis Niños")]
        public string? DosisNinos { get; set; }



        [Display(Name = "Frecuencia")]
        public string? Frecuencia { get; set; }



        [Display(Name = "Presentación")]
        public string? Presentacion { get; set; }



        [Display(Name = "Indicaciones")]
        public string? Indicaciones { get; set; }



        [Display(Name = "Contraindicaciones")]
        public string? Contraindicaciones { get; set; }



        [Display(Name = "Máximo diario")]
        public string? MaximoDiario { get; set; }



        [Display(Name = "Laboratorio")]
        public string? Laboratorio { get; set; }



        [Display(Name = "Requiere receta")]
        public bool RequiereReceta { get; set; }



        [Display(Name = "Efectos secundarios")]
        public string? Efectos { get; set; }



        [Display(Name = "Imagen")]
        public string? ImagenUrl { get; set; }




        // =================================
        // RELACION CON USUARIO
        // =================================


        public int UsuarioId { get; set; }


        public Usuario? Usuario { get; set; }



    }
}