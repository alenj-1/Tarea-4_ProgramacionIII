using OpenQA.Selenium;

namespace Pasalo.Tests.Helpers
{
    public static class ScreenshotHelper
    {
        // Guarda una captura con nombre descriptivo y hace que no se creen duplicados
        public static string Capturar(IWebDriver driver, string nombre)
        {
            Directory.CreateDirectory(TestPaths.Screenshots);

            nombre = nombre.Trim().ToLowerInvariant().Replace(" ", "-");
            nombre = nombre.Replace("á", "a").Replace("é", "e").Replace("í", "i");
            nombre = nombre.Replace("ó", "o").Replace("ú", "u");

            foreach (char caracter in Path.GetInvalidFileNameChars())
            {
                nombre = nombre.Replace(caracter, '-');
            }

            string ruta = Path.Combine(TestPaths.Screenshots, nombre + ".png");
            int numero = 2;

            while (File.Exists(ruta))
            {
                ruta = Path.Combine(TestPaths.Screenshots, nombre + "-" + numero + ".png");
                numero++;
            }

            var captura = ((ITakesScreenshot)driver).GetScreenshot();
            captura.SaveAsFile(ruta);
            return ruta;
        }
    }
}