using MediTwin.Models;
using Microsoft.EntityFrameworkCore;

namespace MediTwin.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }



        // ==========================
        // TABLAS
        // ==========================

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Medicamento> Medicamentos { get; set; }

        public DbSet<Alarma> Alarmas { get; set; }

        public DbSet<HistorialAlarma> HistorialAlarmas { get; set; }






        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);



            // ==========================
            // RELACIONES
            // ==========================


            modelBuilder.Entity<Medicamento>()
                .HasOne(m => m.Usuario)
                .WithMany(u => u.Medicamentos)
                .HasForeignKey(m => m.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);



            modelBuilder.Entity<Alarma>()
                .HasOne(a => a.Usuario)
                .WithMany(u => u.Alarmas)
                .HasForeignKey(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);



            modelBuilder.Entity<Alarma>()
                .HasOne(a => a.Medicamento)
                .WithMany()
                .HasForeignKey(a => a.MedicamentoId)
                .OnDelete(DeleteBehavior.Cascade);







            // ==========================
            // USUARIOS DEMO
            // ==========================


            modelBuilder.Entity<Usuario>().HasData(

new Usuario
{
    Id = 1,

    Nombre = "Sofía Ramírez",
    Correo = "sofia@meditwin.com",
    Contrasena = "123456",

    FechaRegistro = new DateTime(2026,1,1),

    Edad = 6,
    Peso = 22,

    TipoPaciente = "Infantil",

    Diagnostico =
    "Asma Bronquial Moderada Persistente y Rinitis Alérgica",

    Observaciones =
    "Paciente pediátrica. Uso de inhaladores con aerocámara. Enjuagar boca después del corticoide inhalado."
},



new Usuario
{
    Id = 2,

    Nombre = "Elena García",
    Correo = "elena@meditwin.com",
    Contrasena = "123456",

    FechaRegistro = new DateTime(2026,1,1),

    Edad = 68,
    Peso = 70,

    TipoPaciente = "Adulto mayor",

    Diagnostico =
    "Hipertensión Arterial Grave e Insuficiencia Cardíaca",

    Observaciones =
    "Control estricto de presión arterial. Evitar acumulación de líquidos. Seguimiento cardiológico."
},



new Usuario
{
    Id = 3,

    Nombre = "Carlos Mendoza",
    Correo = "carlos@meditwin.com",
    Contrasena = "123456",

    FechaRegistro = new DateTime(2026,1,1),

    Edad = 55,
    Peso = 82,

    TipoPaciente = "Adulto",

    Diagnostico =
    "Diabetes Mellitus Tipo 2 y Dislipidemia",

    Observaciones =
    "Control de glucosa y colesterol. Medicación relacionada con horarios de comidas."
}

);
                        // ==========================
            // MEDICAMENTOS
            // ==========================


            modelBuilder.Entity<Medicamento>().HasData(


                // ==========================
                // ELENA
                // ==========================


                new Medicamento
                {
                    Id = 11,
                    Nombre = "Enalapril",
                    UsuarioId = 2,

                    Descripcion = "Medicamento antihipertensivo que ayuda a disminuir la presión arterial y proteger el corazón.",
                    Dosis = "10 mg cada 12 horas.",
                    DosisNinos = "Solo bajo indicación médica.",
                    Frecuencia = "Cada 12 horas",
                    Presentacion = "Tabletas",
                    Indicaciones = "Hipertensión arterial e insuficiencia cardíaca.",
                    Contraindicaciones = "Embarazo, alergia al medicamento.",
                    MaximoDiario = "40 mg",
                    Laboratorio = "Genérico",
                    RequiereReceta = true,
                    Efectos = "Mareos, tos seca, hipotensión.",
                    ImagenUrl = ""
                },



                new Medicamento
                {
                    Id = 12,
                    Nombre = "Carvedilol",
                    UsuarioId = 2,

                    Descripcion = "Medicamento betabloqueador que reduce el esfuerzo del corazón.",
                    Dosis = "12.5 mg cada 12 horas.",
                    DosisNinos = "Según evaluación médica.",
                    Frecuencia = "Cada 12 horas",
                    Presentacion = "Tabletas",
                    Indicaciones = "Insuficiencia cardíaca e hipertensión.",
                    Contraindicaciones = "Asma grave, bradicardia.",
                    MaximoDiario = "50 mg",
                    Laboratorio = "Genérico",
                    RequiereReceta = true,
                    Efectos = "Fatiga, mareos, disminución de frecuencia cardíaca.",
                    ImagenUrl = ""
                },



                new Medicamento
                {
                    Id = 13,
                    Nombre = "Furosemida",
                    UsuarioId = 2,

                    Descripcion = "Diurético utilizado para eliminar exceso de líquidos del organismo.",
                    Dosis = "40 mg cada 24 horas.",
                    DosisNinos = "Según peso y criterio médico.",
                    Frecuencia = "Cada 24 horas",
                    Presentacion = "Tabletas",
                    Indicaciones = "Retención de líquidos e insuficiencia cardíaca.",
                    Contraindicaciones = "Deshidratación severa.",
                    MaximoDiario = "240 mg",
                    Laboratorio = "Genérico",
                    RequiereReceta = true,
                    Efectos = "Aumento de orina, pérdida de minerales.",
                    ImagenUrl = ""
                },



                new Medicamento
                {
                    Id = 14,
                    Nombre = "Espironolactona",
                    UsuarioId = 2,

                    Descripcion = "Medicamento que ayuda a proteger el corazón y controlar líquidos.",
                    Dosis = "25 mg cada 24 horas.",
                    DosisNinos = "Según indicación médica.",
                    Frecuencia = "Cada 24 horas",
                    Presentacion = "Tabletas",
                    Indicaciones = "Insuficiencia cardíaca.",
                    Contraindicaciones = "Potasio elevado, insuficiencia renal.",
                    MaximoDiario = "400 mg",
                    Laboratorio = "Genérico",
                    RequiereReceta = true,
                    Efectos = "Aumento de potasio, mareos.",
                    ImagenUrl = ""
                },

                // ==========================
                // SOFIA
                // ==========================

                new Medicamento
{
    Id = 1,
    Nombre = "Fluticasona",
    UsuarioId = 1,

    Descripcion = "Corticoide inhalado utilizado para controlar la inflamación de las vías respiratorias en el asma.",

    Dosis = "Inhalador 50 mcg: 1 disparo cada 12 horas con aerocámara.",

    DosisNinos = "Según peso y evaluación pediátrica.",

    Frecuencia = "Cada 12 horas",

    Presentacion = "Inhalador de dosis medida",

    Indicaciones = "Asma bronquial persistente.",

    Contraindicaciones = "Alergia al medicamento.",

    MaximoDiario = "Según indicación médica.",

    Laboratorio = "Genérico",

    RequiereReceta = true,

    Efectos = "Irritación de garganta, candidiasis oral si no se enjuaga la boca.",

    ImagenUrl = ""
},
new Medicamento
{
    Id = 2,
    Nombre = "Salbutamol",

    UsuarioId = 1,

    Descripcion = "Broncodilatador de acción rápida utilizado como medicamento de rescate durante crisis asmáticas.",

    Dosis = "Inhalador 100 mcg según necesidad.",

    DosisNinos = "Según indicación pediátrica.",

    Frecuencia = "Solo en crisis",

    Presentacion = "Inhalador",

    Indicaciones = "Crisis asmática, dificultad respiratoria o silbidos.",

    Contraindicaciones = "Alergia al medicamento.",

    MaximoDiario = "Según indicación médica.",

    Laboratorio = "Genérico",

    RequiereReceta = true,

    Efectos = "Temblor, palpitaciones, nerviosismo.",

    ImagenUrl = ""
},
new Medicamento
{
    Id = 3,
    Nombre = "Montelukast",

    UsuarioId = 1,

    Descripcion = "Medicamento utilizado para disminuir la respuesta alérgica asociada al asma.",

    Dosis = "4 mg o 5 mg tableta masticable por la noche.",

    DosisNinos = "Ajustado según edad y peso.",

    Frecuencia = "Cada 24 horas",

    Presentacion = "Tabletas masticables",

    Indicaciones = "Asma y rinitis alérgica.",

    Contraindicaciones = "Hipersensibilidad al medicamento.",

    MaximoDiario = "Según indicación médica.",

    Laboratorio = "Genérico",

    RequiereReceta = true,

    Efectos = "Dolor de cabeza, molestias digestivas.",

    ImagenUrl = ""
},
new Medicamento
{
    Id = 4,
    Nombre = "Cetirizina",

    UsuarioId = 1,

    Descripcion = "Antihistamínico utilizado para controlar síntomas de rinitis alérgica.",

    Dosis = "Jarabe 5 mg/5 ml según peso.",

    DosisNinos = "Ajuste según peso del niño.",

    Frecuencia = "Cada 24 horas",

    Presentacion = "Jarabe",

    Indicaciones = "Estornudos, congestión nasal y picazón.",

    Contraindicaciones = "Alergia al medicamento.",

    MaximoDiario = "Según indicación médica.",

    Laboratorio = "Genérico",

    RequiereReceta = false,

    Efectos = "Somnolencia leve, boca seca.",

    ImagenUrl = ""
},






                // ==========================
                // CARLOS
                // ==========================


                new Medicamento
                {
                    Id = 15,
                    Nombre = "Metformina",
                    UsuarioId = 3,

                    Descripcion = "Medicamento utilizado para controlar la glucosa en diabetes tipo 2.",
                    Dosis = "850 mg cada 12 horas después de comidas.",
                    DosisNinos = "Según indicación médica.",
                    Frecuencia = "Cada 12 horas",
                    Presentacion = "Tabletas",
                    Indicaciones = "Diabetes mellitus tipo 2.",
                    Contraindicaciones = "Insuficiencia renal grave.",
                    MaximoDiario = "2550 mg",
                    Laboratorio = "Genérico",
                    RequiereReceta = true,
                    Efectos = "Diarrea, náuseas, malestar estomacal.",
                    ImagenUrl = ""
                },



                new Medicamento
                {
                    Id = 16,
                    Nombre = "Gliclazida",
                    UsuarioId = 3,

                    Descripcion = "Medicamento que estimula la producción de insulina.",
                    Dosis = "60 mg antes del desayuno.",
                    DosisNinos = "No recomendada.",
                    Frecuencia = "Cada 24 horas",
                    Presentacion = "Tabletas",
                    Indicaciones = "Diabetes tipo 2.",
                    Contraindicaciones = "Hipoglucemia.",
                    MaximoDiario = "120 mg",
                    Laboratorio = "Genérico",
                    RequiereReceta = true,
                    Efectos = "Bajada de azúcar, mareos.",
                    ImagenUrl = ""
                },



                new Medicamento
                {
                    Id = 17,
                    Nombre = "Atorvastatina",
                    UsuarioId = 3,

                    Descripcion = "Reduce los niveles de colesterol LDL.",
                    Dosis = "20 mg cada 24 horas.",
                    DosisNinos = "Según médico.",
                    Frecuencia = "Cada 24 horas",
                    Presentacion = "Tabletas",
                    Indicaciones = "Dislipidemia y prevención cardiovascular.",
                    Contraindicaciones = "Enfermedad hepática activa.",
                    MaximoDiario = "80 mg",
                    Laboratorio = "Genérico",
                    RequiereReceta = true,
                    Efectos = "Dolor muscular, alteraciones digestivas.",
                    ImagenUrl = ""
                },



                new Medicamento
                {
                    Id = 18,
                    Nombre = "Ácido Acetilsalicílico",
                    UsuarioId = 3,

                    Descripcion = "Medicamento utilizado para prevención cardiovascular.",
                    Dosis = "100 mg después del almuerzo.",
                    DosisNinos = "No recomendado.",
                    Frecuencia = "Cada 24 horas",
                    Presentacion = "Tabletas",
                    Indicaciones = "Prevención de eventos cardiovasculares.",
                    Contraindicaciones = "Sangrado activo, alergia.",
                    MaximoDiario = "100 mg",
                    Laboratorio = "Genérico",
                    RequiereReceta = true,
                    Efectos = "Irritación gástrica, sangrado.",
                    ImagenUrl = ""
                }


                        ); // cierre de HasData medicamentos


        } // cierre de OnModelCreating


    } // cierre de AppDbContext

}