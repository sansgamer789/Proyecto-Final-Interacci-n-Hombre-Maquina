using System;

namespace MediTwin.Models
{
    public class HistorialAlarma
    {

        public int Id { get; set; }



        public int AlarmaId { get; set; }



        public string Medicamento { get; set; } = "";



        public DateTime FechaHora { get; set; }



        public string Estado { get; set; } = "Tomado";




        // ==========================
        // USUARIO
        // ==========================


        public int UsuarioId { get; set; }


        public Usuario? Usuario { get; set; }



    }
}