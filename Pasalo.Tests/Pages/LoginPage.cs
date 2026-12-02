using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Pasalo.Tests.Helpers;

namespace Pasalo.Tests.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By usuario = By.Id("NombreUsuario");
        private readonly By password = By.Id("Password");
        private readonly By btnLogin = By.Id("btnLogin");
        private readonly By btnLogout = By.Id("btnLogout");

        private readonly By saludo = By.CssSelector(".saludo-usuario");
        private readonly By errorCredenciales = By.CssSelector(".validation-summary-errors");
        private readonly By errorUsuario = By.CssSelector("[data-valmsg-for='NombreUsuario']");

        // Recibe el navegador y pone un tiempo de espera
        public LoginPage(IWebDriver navegador)
        {
            driver = navegador;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // Abre la página de inicio de sesión
        public void Abrir()
        {
            driver.Navigate().GoToUrl(TestPaths.BaseUrl + "/Account/Login");

            wait.Until(d => d.FindElement(usuario).Displayed);
        }

        // Completa las credenciales y envía el formulario
        public void IniciarSesion(string nombreUsuario, string contrasena)
        {
            var campoUsuario = driver.FindElement(usuario);

            campoUsuario.Clear();
            campoUsuario.SendKeys(nombreUsuario);

            var campoPassword = driver.FindElement(password);

            campoPassword.Clear();
            campoPassword.SendKeys(contrasena);

            driver.FindElement(btnLogin).Click();
        }

        // Cierra la sesión del usuario
        public void CerrarSesion()
        {
            driver.FindElement(btnLogout).Click();

            wait.Until(d => EnLogin());
        }

        // Quita el límite del campo para probar valores superiores a 50 caracteres
        public void QuitarLimiteDelCampoUsuario()
        {
            var campoUsuario = driver.FindElement(usuario);

            var javascript = (IJavaScriptExecutor)driver;

            javascript.ExecuteScript("arguments[0].removeAttribute('maxlength');", campoUsuario);
        }

        // Quita la restricción de longitud de la contraseña
        public void QuitarLimiteDelCampoPassword()
        {
            var campoPassword = driver.FindElement(password);

            var javascript = (IJavaScriptExecutor)driver;

            javascript.ExecuteScript("arguments[0].removeAttribute('maxlength');", campoPassword);
        }

        // Obtiene el mensaje de credenciales incorrectas
        public string ObtenerErrorCredenciales()
        {
            return EsperarMensaje(errorCredenciales);
        }

        // Obtiene el mensaje de validación del nombre de usuario
        public string ObtenerErrorUsuario()
        {
            return EsperarMensaje(errorUsuario);
        }

        // Obtiene el mensaje de validación de la contraseña
        public string ObtenerErrorPassword()
        {
            return EsperarMensaje(By.CssSelector("[data-valmsg-for='Password']"));
        }

        // Obtiene el saludo del usuario autenticado
        public string ObtenerSaludo()
        {
            return EsperarMensaje(saludo);
        }

        // Espera hasta que un mensaje esté visible
        private string EsperarMensaje(By selector)
        {
            wait.Until(d =>
            {
                var elemento = d.FindElement(selector);

                if (elemento.Displayed)
                {
                    return elemento.Text.Trim().Length > 0;
                }

                return false;
            });

            return driver.FindElement(selector).Text;
        }

        // Comprueba si el botón para cerrar la sesión está visible
        public bool SesionActiva()
        {
            var botones = driver.FindElements(btnLogout);

            foreach (var boton in botones)
            {
                if (boton.Displayed)
                {
                    return true;
                }
            }

            return false;
        }

        // Comprueba si el usuario está en el login
        public bool EnLogin()
        {
            string ruta = new Uri(driver.Url).AbsolutePath;

            return ruta.Equals("/Account/Login", StringComparison.OrdinalIgnoreCase);
        }

        // Comprueba si el usuario está en la sección de Donaciones
        public bool EnDonaciones()
        {
            string ruta = new Uri(driver.Url).AbsolutePath.TrimEnd('/');

            if (ruta.Equals("/Articulos", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return ruta.Equals("/Articulos/Index", StringComparison.OrdinalIgnoreCase);
        }

        // Espera hasta que el usuario acceda a Donaciones
        public void EsperarAcceso()
        {
            wait.Until(d => EnDonaciones() && SesionActiva());
        }
    }
}