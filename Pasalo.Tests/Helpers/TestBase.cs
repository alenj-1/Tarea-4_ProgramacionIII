using System.Diagnostics;
using System.Reflection;
using OpenQA.Selenium;
using Pasalo.Tests.Data;

[assembly: NonParallelizable]

namespace Pasalo.Tests.Helpers
{
    public abstract class TestBase
    {
        protected IWebDriver Driver = null!;
        private readonly Stopwatch cronometro = new Stopwatch();
        private readonly List<string> capturas = new List<string>();

        // Prepara los datos y abre Chrome en cada prueba nueva
        [SetUp]
        public void PrepararPrueba()
        {
            Driver = null!;
            capturas.Clear();
            cronometro.Restart();
            DatabaseHelper.Preparar();
            Driver = DriverHelper.CrearNavegador();
        }

        // Guarda una captura y la adjunta al resultado de la prueba
        protected void CapturarEvidencia(string nombre)
        {
            string ruta = ScreenshotHelper.Capturar(Driver, nombre);
            capturas.Add(ruta);
            TestContext.AddTestAttachment(ruta);
        }

        // Registra el resultado de la prueba, guarda las capturas y cierra Chrome
        [TearDown]
        public void FinalizarPrueba()
        {
            cronometro.Stop();
            var contexto = TestContext.CurrentContext;

            string estado = contexto.Result.Outcome.Status.ToString();
            string mensaje = contexto.Result.Message ?? "";
            string nombre = contexto.Test.Name;

            // Lee el título indicado
            var descripcion = contexto.Test.Properties.Get("Description") as string;
            if (!string.IsNullOrWhiteSpace(descripcion))
            {
                nombre = descripcion;
            }

            string historia = "Historia no documentada";
            var datosHistoria = GetType().GetCustomAttribute<HistoriaUsuarioAttribute>();

            if (datosHistoria != null)
            {
                historia = datosHistoria.Codigo + " · " + datosHistoria.Titulo;
            }

            string error = "";
            try
            {
                if (Driver == null)
                {
                    error = "El navegador no pudo abrirse.";
                }
                else if (capturas.Count == 0)
                {
                    // Si ya se tomó una captura de evidencia, esta no se duplica al terminar
                    CapturarEvidencia(nombre);
                }
            }
            catch (Exception ex)
            {
                error = "Error al guardar la captura: " + ex.Message;
            }
            finally
            {
                try
                {
                    if (Driver != null)
                    {
                        Driver.Dispose();
                    }
                }
                catch (Exception ex)
                {
                    error += " Error al cerrar Chrome: " + ex.Message;
                }
                Driver = null!;
            }

            if (error != "")
            {
                estado = "Failed";
                mensaje += " " + error;
            }

            ReportHelper.Registrar(historia, nombre, estado, cronometro.Elapsed.TotalSeconds, mensaje, capturas);

            if (error != "")
            {
                Assert.Fail(error);
            }
        }
    }
}