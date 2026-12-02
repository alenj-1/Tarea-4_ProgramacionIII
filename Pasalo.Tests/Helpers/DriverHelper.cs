using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Pasalo.Tests.Helpers
{
    public static class DriverHelper
    {
        // Abre Chrome para hacer las pruebas con Selenium
        public static IWebDriver CrearNavegador()
        {
            var opciones = new ChromeOptions();

            opciones.AddArgument("--start-maximized");
            opciones.AddArgument("--disable-notifications");

            var driver = new ChromeDriver(opciones);

            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);

            return driver;
        }
    }
}