using System.Net;
using System.Text;
using System.Globalization;

namespace Pasalo.Tests.Helpers
{
    public static class ReportHelper
    {
        private static readonly List<(string Historia, string Contenido)> tarjetas = new List<(string Historia, string Contenido)>();
        private static int correctos;
        private static int fallidos;
        private static int otros;
        private static DateTime inicio;

        // Comienza un reporte nuevo y elimina las capturas que se generaron en la ejecución pasada
        public static void Iniciar()
        {
            tarjetas.Clear();
            correctos = 0;
            fallidos = 0;
            otros = 0;
            inicio = DateTime.Now;
            Directory.CreateDirectory(TestPaths.Reports);
            Directory.CreateDirectory(TestPaths.Screenshots);

            foreach (string archivo in Directory.GetFiles(TestPaths.Screenshots, "*.png"))
            {
                File.Delete(archivo);
            }

            GenerarReporte();
        }

        // Crea una tarjeta con los datos de la prueba
        public static void Registrar(string historia, string nombre, string estado, double duracion, string mensaje, List<string> capturas)
        {
            string clase = "Other";
            string resultado = estado;

            if (estado == "Passed")
            {
                correctos++;
                clase = "Passed";
                resultado = "Correcto";
                mensaje = "Escenario completado correctamente.";
            }
            else if (estado == "Failed")
            {
                fallidos++;
                clase = "Failed";
                resultado = "Fallido";
            }
            else
            {
                otros++;
                if (estado == "Skipped")
                {
                    resultado = "Omitido";
                }
                else if (estado == "Inconclusive")
                {
                    resultado = "No concluyente";
                }
            }

            string segundos = duracion.ToString("F2", CultureInfo.InvariantCulture);
            var tarjeta = new StringBuilder();
            tarjeta.AppendLine($"""
                <article class="caso">
                    <div>
                        <div class="tipo">{Html(historia)}</div>
                        <h3>{Html(nombre)}</h3>
                        <span class="estado {clase}">{Html(resultado)}</span>
                        <p class="mensaje">{Html(mensaje)}</p>
                        <p class="detalle">Duración: {segundos} s</p>
                    </div>
                    <div class="evidencias">
                """);

            foreach (string captura in capturas)
            {
                string ruta = "Screenshots/" + Uri.EscapeDataString(Path.GetFileName(captura));
                tarjeta.AppendLine($"""
                        <figure>
                            <a href="{Html(ruta)}" onclick="abrirCaptura(this.href); return false;">
                                <img src="{Html(ruta)}" alt="Evidencia: {Html(nombre)}">
                            </a>
                        </figure>
                    """);
            }

            if (capturas.Count == 0)
            {
                tarjeta.AppendLine("<p class='vacio'>Sin captura disponible.</p>");
            }

            tarjeta.AppendLine("</div></article>");
            tarjetas.Add((historia, tarjeta.ToString()));
            GenerarReporte();
        }

        // Hace que los textos de las pruebas no se interpreten como etiquetas HTML
        private static string Html(string texto)
        {
            return WebUtility.HtmlEncode(texto);
        }

        // Construye el documento HTML con todas las tarjetas registradas
        private static void GenerarReporte()
        {
            string rutaPlantilla = Path.Combine(TestPaths.TestProject, "Helpers", "ReportTemplate.html");
            string html = File.ReadAllText(rutaPlantilla);
            string contenido = string.Join(Environment.NewLine, tarjetas.OrderBy(t => t.Historia).Select(t => t.Contenido));

            if (tarjetas.Count == 0)
            {
                contenido = "<p class='vacio'>Todavía no hay escenarios registrados.</p>";
            }

            html = html.Replace("{{URL}}", Html(TestPaths.BaseUrl));
            html = html.Replace("{{INICIO}}", inicio.ToString("dd/MM/yyyy HH:mm:ss"));
            html = html.Replace("{{TOTAL}}", tarjetas.Count.ToString());
            html = html.Replace("{{CORRECTOS}}", correctos.ToString());
            html = html.Replace("{{FALLIDOS}}", fallidos.ToString());
            html = html.Replace("{{OTROS}}", otros.ToString());
            html = html.Replace("{{TARJETAS}}", contenido);

            File.WriteAllText(Path.Combine(TestPaths.Reports, "index.html"), html, Encoding.UTF8);
        }
    }
}