using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Pasalo.Models;
using Pasalo.Tests.Helpers;

namespace Pasalo.Tests.Pages
{
    public class DonacionPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly By nombre = By.Id("Nombre");
        private readonly By categoria = By.Id("Categoria");
        private readonly By descripcion = By.Id("Descripcion");
        private readonly By condicion = By.Id("Condicion");
        private readonly By ubicacion = By.Id("Ubicacion");
        private readonly By telefono = By.Id("Telefono");

        private readonly By btnPublicar = By.XPath("//*[@id='Nombre']/ancestor::form[1]//button[@type='submit']");
        private readonly By mensajeExito = By.CssSelector(".alert-success");
        private readonly By filas = By.CssSelector("table tbody tr");

        public DonacionPage(IWebDriver navegador)
        {
            driver = navegador;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // Abre el formulario para registrar una donación
        public void AbrirRegistro()
        {
            driver.Navigate().GoToUrl(TestPaths.BaseUrl + "/Articulos/Create");

            wait.Until(d => d.FindElement(nombre).Displayed);
        }

        // Completa los datos de la donación
        public void CompletarFormulario(Articulo articulo)
        {
            Escribir(nombre, articulo.Nombre);
            Seleccionar(categoria, articulo.Categoria);
            Escribir(descripcion, articulo.Descripcion);
            Seleccionar(condicion, articulo.Condicion);
            Escribir(ubicacion, articulo.Ubicacion);
            Escribir(telefono, articulo.Telefono);
        }

        // Escribe el contenido de un campo
        private void Escribir(By selector, string valor)
        {
            var campo = driver.FindElement(selector);

            campo.Clear();

            if (valor != "")
            {
                campo.SendKeys(valor);
            }
        }

        // Selecciona una opción del formulario
        private void Seleccionar(By selector, string valor)
        {
            var opciones = new SelectElement(driver.FindElement(selector));

            opciones.SelectByValue(valor);
        }

        // Envía el formulario
        public void Publicar()
        {
            driver.FindElement(btnPublicar).Click();
        }

        // Quita la restricción de longitud de un campo
        public void QuitarLimiteDelCampo(string campo)
        {
            var elemento = driver.FindElement(By.Id(campo));
            var javascript = (IJavaScriptExecutor)driver;

            javascript.ExecuteScript("arguments[0].removeAttribute('maxlength');", elemento);
        }

        // Agrega una opción inválida para comprobar que se rechace
        public void AgregarOpcionInvalida(string campo, string valor)
        {
            var elemento = driver.FindElement(By.Id(campo));
            var javascript = (IJavaScriptExecutor)driver;

            javascript.ExecuteScript("arguments[0].add(new Option(arguments[1], arguments[1]));", elemento, valor);
        }

        // Devuelve el mensaje de validación de un campo
        public string ObtenerError(string campo)
        {
            var selector = By.CssSelector("[data-valmsg-for='" + campo + "']");

            wait.Until(d => d.FindElement(selector).Text.Trim().Length > 0);

            return driver.FindElement(selector).Text;
        }

        // Devuelve el mensaje de confirmación
        public string ObtenerMensajeExito()
        {
            wait.Until(d => d.FindElement(mensajeExito).Displayed);

            return driver.FindElement(mensajeExito).Text;
        }

        // Comprueba si el usuario sigue estando en el formulario de registro
        public bool EnRegistro()
        {
            string ruta = new Uri(driver.Url).AbsolutePath;

            return ruta.Equals("/Articulos/Create", StringComparison.OrdinalIgnoreCase);
        }

        // Comprueba si una donación fue agregada en el listado
        public bool ExisteEnListado(string nombreArticulo)
        {
            foreach (var fila in driver.FindElements(filas))
            {
                var celdas = fila.FindElements(By.TagName("td"));

                if (celdas.Count > 0)
                {
                    if (celdas[0].Text == nombreArticulo)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // Devuelve la disponibilidad de una donación del listado
        public string ObtenerDisponibilidad(string nombreArticulo)
        {
            foreach (var fila in driver.FindElements(filas))
            {
                var celdas = fila.FindElements(By.TagName("td"));

                if (celdas.Count >= 5)
                {
                    if (celdas[0].Text == nombreArticulo)
                    {
                        return celdas[4].Text;
                    }
                }
            }

            return "";
        }

        // Abre los detalles de una donación desde el listado
        public void VerDetalles(string nombreArticulo)
        {
            foreach (var fila in driver.FindElements(filas))
            {
                var celdas = fila.FindElements(By.TagName("td"));

                if (celdas.Count > 0)
                {
                    if (celdas[0].Text == nombreArticulo)
                    {
                        fila.FindElement(By.LinkText("Ver detalles")).Click();
                        return;
                    }
                }
            }

            throw new NoSuchElementException("No se encontró la donación en el listado.");
        }

        // Abre los detalles de una donación a partir de su id
        public void AbrirDetalles(int id)
        {
            driver.Navigate().GoToUrl(TestPaths.BaseUrl + "/Articulos/Details/" + id);
        }

        // Devuelve el nombre del artículo en la vista de detalles
        public string ObtenerNombreDetalle()
        {
            return driver.FindElement(By.TagName("h1")).Text;
        }

        // Devuelve el valor de un dato mostrado en los detalles
        public string ObtenerDatoDetalle(string campo)
        {
            var selector = By.XPath("//dt[normalize-space(.)='" + campo + "']/following-sibling::dd[1]");

            return driver.FindElement(selector).Text;
        }

        // Devuelve el mensaje informativo del listado
        public string ObtenerMensajeListado()
        {
            return driver.FindElement(By.CssSelector(".alert-info")).Text;
        }

        // Devuelve el texto mostrado en la página
        public string ObtenerTextoPagina()
        {
            return driver.FindElement(By.TagName("body")).Text;
        }

        // Abre el formulario para editar una donación
        public void AbrirEdicion(int id)
        {
            driver.Navigate().GoToUrl(TestPaths.BaseUrl + "/Articulos/Edit/" + id);

            wait.Until(d => d.FindElement(nombre).Displayed);
        }

        // Devuelve el valor actual que tiene un campo del formulario
        public string ObtenerValorCampo(string campo)
        {
            return driver.FindElement(By.Id(campo)).GetDomProperty("value") ?? "";
        }

        // Modifica el nombre de la donación
        public void CambiarNombre(string nuevoNombre)
        {
            Escribir(nombre, nuevoNombre);
        }

        // Modifica la disponibilidad de la donación
        public void CambiarDisponibilidad(string disponibilidad)
        {
            Seleccionar(By.Id("Disponible"), disponibilidad);
        }

        // Guarda los cambios
        public void GuardarCambios()
        {
            driver.FindElement(btnPublicar).Click();
        }

        // Abre el formulario para eliminar una donación
        public void AbrirEliminacion(int id)
        {
            driver.Navigate().GoToUrl(TestPaths.BaseUrl + "/Articulos/Delete/" + id);
            wait.Until(d => d.FindElement(By.CssSelector("button.btn-danger")).Displayed);
        }

        // Confirma o cancela la eliminación de una donación
        public string Eliminar(bool confirmar)
        {
            driver.FindElement(By.CssSelector("button.btn-danger")).Click();

            var alerta = driver.SwitchTo().Alert();
            string mensaje = alerta.Text ?? "";

            if (confirmar)
            {
                alerta.Accept();
            }
            else
            {
                alerta.Dismiss();
            }

            return mensaje;
        }

        // Regresa al listado de donaciones
        public void VolverAlListado()
        {
            driver.FindElement(By.LinkText("Volver al listado")).Click();
        }

        // Busca donaciones y aplica los filtros que se seleccionaron
        public void BuscarYFiltrar(string texto, string categoria = "", string condicion = "", string disponible = "")
        {
            Escribir(By.Id("busqueda"), texto);
            Seleccionar(By.Id("categoria"), categoria);
            Seleccionar(By.Id("condicion"), condicion);
            Seleccionar(By.Id("disponible"), disponible);
            driver.FindElement(By.CssSelector("form[method='get'] button[type='submit']")).Click();
        }

        // Limpia la búsqueda y los filtros que estaban aplicados
        public void LimpiarFiltros()
        {
            driver.FindElement(By.LinkText("Limpiar filtros")).Click();
        }

        // Devuelve el mensaje de validación de la búsqueda
        public string ObtenerErrorBusqueda()
        {
            var selector = By.Id("errorBusqueda");

            wait.Until(d => d.FindElement(selector).Displayed);
            return driver.FindElement(selector).Text;
        }
    }
}