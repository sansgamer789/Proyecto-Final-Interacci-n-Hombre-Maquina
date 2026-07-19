using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MediTwin.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false),
                    Correo = table.Column<string>(type: "TEXT", nullable: false),
                    Contrasena = table.Column<string>(type: "TEXT", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Edad = table.Column<int>(type: "INTEGER", nullable: false),
                    Peso = table.Column<decimal>(type: "TEXT", nullable: false),
                    TipoPaciente = table.Column<string>(type: "TEXT", nullable: false),
                    Diagnostico = table.Column<string>(type: "TEXT", nullable: false),
                    Observaciones = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HistorialAlarmas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AlarmaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Medicamento = table.Column<string>(type: "TEXT", nullable: false),
                    FechaHora = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Estado = table.Column<string>(type: "TEXT", nullable: false),
                    UsuarioId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialAlarmas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialAlarmas_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Medicamentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", nullable: true),
                    Dosis = table.Column<string>(type: "TEXT", nullable: true),
                    DosisNinos = table.Column<string>(type: "TEXT", nullable: true),
                    Frecuencia = table.Column<string>(type: "TEXT", nullable: true),
                    Presentacion = table.Column<string>(type: "TEXT", nullable: true),
                    Indicaciones = table.Column<string>(type: "TEXT", nullable: true),
                    Contraindicaciones = table.Column<string>(type: "TEXT", nullable: true),
                    MaximoDiario = table.Column<string>(type: "TEXT", nullable: true),
                    Laboratorio = table.Column<string>(type: "TEXT", nullable: true),
                    RequiereReceta = table.Column<bool>(type: "INTEGER", nullable: false),
                    Efectos = table.Column<string>(type: "TEXT", nullable: true),
                    ImagenUrl = table.Column<string>(type: "TEXT", nullable: true),
                    UsuarioId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medicamentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Medicamentos_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Alarmas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MedicamentoId = table.Column<int>(type: "INTEGER", nullable: false),
                    UsuarioId = table.Column<int>(type: "INTEGER", nullable: false),
                    HoraInicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IntervaloHoras = table.Column<int>(type: "INTEGER", nullable: false),
                    ProximaToma = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UltimaToma = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Estado = table.Column<int>(type: "INTEGER", nullable: false),
                    Activa = table.Column<bool>(type: "INTEGER", nullable: false),
                    Sonido = table.Column<bool>(type: "INTEGER", nullable: false),
                    PermitirPosponer = table.Column<bool>(type: "INTEGER", nullable: false),
                    MinutosPosponer = table.Column<int>(type: "INTEGER", nullable: false),
                    Observaciones = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alarmas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Alarmas_Medicamentos_MedicamentoId",
                        column: x => x.MedicamentoId,
                        principalTable: "Medicamentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Alarmas_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Contrasena", "Correo", "Diagnostico", "Edad", "FechaRegistro", "Nombre", "Observaciones", "Peso", "TipoPaciente" },
                values: new object[,]
                {
                    { 1, "123456", "sofia@meditwin.com", "Asma Bronquial Moderada Persistente y Rinitis Alérgica", 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sofía Ramírez", "Paciente pediátrica. Uso de inhaladores con aerocámara. Enjuagar boca después del corticoide inhalado.", 22m, "Infantil" },
                    { 2, "123456", "elena@meditwin.com", "Hipertensión Arterial Grave e Insuficiencia Cardíaca", 68, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Elena García", "Control estricto de presión arterial. Evitar acumulación de líquidos. Seguimiento cardiológico.", 70m, "Adulto mayor" },
                    { 3, "123456", "carlos@meditwin.com", "Diabetes Mellitus Tipo 2 y Dislipidemia", 55, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Carlos Mendoza", "Control de glucosa y colesterol. Medicación relacionada con horarios de comidas.", 82m, "Adulto" }
                });

            migrationBuilder.InsertData(
                table: "Medicamentos",
                columns: new[] { "Id", "Contraindicaciones", "Descripcion", "Dosis", "DosisNinos", "Efectos", "Frecuencia", "ImagenUrl", "Indicaciones", "Laboratorio", "MaximoDiario", "Nombre", "Presentacion", "RequiereReceta", "UsuarioId" },
                values: new object[,]
                {
                    { 1, "Alergia al medicamento.", "Corticoide inhalado utilizado para controlar la inflamación de las vías respiratorias en el asma.", "Inhalador 50 mcg: 1 disparo cada 12 horas con aerocámara.", "Según peso y evaluación pediátrica.", "Irritación de garganta, candidiasis oral si no se enjuaga la boca.", "Cada 12 horas", "", "Asma bronquial persistente.", "Genérico", "Según indicación médica.", "Fluticasona", "Inhalador de dosis medida", true, 1 },
                    { 2, "Alergia al medicamento.", "Broncodilatador de acción rápida utilizado como medicamento de rescate durante crisis asmáticas.", "Inhalador 100 mcg según necesidad.", "Según indicación pediátrica.", "Temblor, palpitaciones, nerviosismo.", "Solo en crisis", "", "Crisis asmática, dificultad respiratoria o silbidos.", "Genérico", "Según indicación médica.", "Salbutamol", "Inhalador", true, 1 },
                    { 3, "Hipersensibilidad al medicamento.", "Medicamento utilizado para disminuir la respuesta alérgica asociada al asma.", "4 mg o 5 mg tableta masticable por la noche.", "Ajustado según edad y peso.", "Dolor de cabeza, molestias digestivas.", "Cada 24 horas", "", "Asma y rinitis alérgica.", "Genérico", "Según indicación médica.", "Montelukast", "Tabletas masticables", true, 1 },
                    { 4, "Alergia al medicamento.", "Antihistamínico utilizado para controlar síntomas de rinitis alérgica.", "Jarabe 5 mg/5 ml según peso.", "Ajuste según peso del niño.", "Somnolencia leve, boca seca.", "Cada 24 horas", "", "Estornudos, congestión nasal y picazón.", "Genérico", "Según indicación médica.", "Cetirizina", "Jarabe", false, 1 },
                    { 11, "Embarazo, alergia al medicamento.", "Medicamento antihipertensivo que ayuda a disminuir la presión arterial y proteger el corazón.", "10 mg cada 12 horas.", "Solo bajo indicación médica.", "Mareos, tos seca, hipotensión.", "Cada 12 horas", "", "Hipertensión arterial e insuficiencia cardíaca.", "Genérico", "40 mg", "Enalapril", "Tabletas", true, 2 },
                    { 12, "Asma grave, bradicardia.", "Medicamento betabloqueador que reduce el esfuerzo del corazón.", "12.5 mg cada 12 horas.", "Según evaluación médica.", "Fatiga, mareos, disminución de frecuencia cardíaca.", "Cada 12 horas", "", "Insuficiencia cardíaca e hipertensión.", "Genérico", "50 mg", "Carvedilol", "Tabletas", true, 2 },
                    { 13, "Deshidratación severa.", "Diurético utilizado para eliminar exceso de líquidos del organismo.", "40 mg cada 24 horas.", "Según peso y criterio médico.", "Aumento de orina, pérdida de minerales.", "Cada 24 horas", "", "Retención de líquidos e insuficiencia cardíaca.", "Genérico", "240 mg", "Furosemida", "Tabletas", true, 2 },
                    { 14, "Potasio elevado, insuficiencia renal.", "Medicamento que ayuda a proteger el corazón y controlar líquidos.", "25 mg cada 24 horas.", "Según indicación médica.", "Aumento de potasio, mareos.", "Cada 24 horas", "", "Insuficiencia cardíaca.", "Genérico", "400 mg", "Espironolactona", "Tabletas", true, 2 },
                    { 15, "Insuficiencia renal grave.", "Medicamento utilizado para controlar la glucosa en diabetes tipo 2.", "850 mg cada 12 horas después de comidas.", "Según indicación médica.", "Diarrea, náuseas, malestar estomacal.", "Cada 12 horas", "", "Diabetes mellitus tipo 2.", "Genérico", "2550 mg", "Metformina", "Tabletas", true, 3 },
                    { 16, "Hipoglucemia.", "Medicamento que estimula la producción de insulina.", "60 mg antes del desayuno.", "No recomendada.", "Bajada de azúcar, mareos.", "Cada 24 horas", "", "Diabetes tipo 2.", "Genérico", "120 mg", "Gliclazida", "Tabletas", true, 3 },
                    { 17, "Enfermedad hepática activa.", "Reduce los niveles de colesterol LDL.", "20 mg cada 24 horas.", "Según médico.", "Dolor muscular, alteraciones digestivas.", "Cada 24 horas", "", "Dislipidemia y prevención cardiovascular.", "Genérico", "80 mg", "Atorvastatina", "Tabletas", true, 3 },
                    { 18, "Sangrado activo, alergia.", "Medicamento utilizado para prevención cardiovascular.", "100 mg después del almuerzo.", "No recomendado.", "Irritación gástrica, sangrado.", "Cada 24 horas", "", "Prevención de eventos cardiovasculares.", "Genérico", "100 mg", "Ácido Acetilsalicílico", "Tabletas", true, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alarmas_MedicamentoId",
                table: "Alarmas",
                column: "MedicamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Alarmas_UsuarioId",
                table: "Alarmas",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialAlarmas_UsuarioId",
                table: "HistorialAlarmas",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Medicamentos_UsuarioId",
                table: "Medicamentos",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alarmas");

            migrationBuilder.DropTable(
                name: "HistorialAlarmas");

            migrationBuilder.DropTable(
                name: "Medicamentos");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
