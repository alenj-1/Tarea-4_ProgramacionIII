using Pasalo.Models;
using Pasalo.Tests.Data;
using Pasalo.Tests.Helpers;
using Pasalo.Tests.Pages;

namespace Pasalo.Tests.Tests
{
    [TestFixture]
    [Category("HU-02")]
    [HistoriaUsuario("HU-02", "Registrar donaciones")]
    public class CreateTests : TestBase
    {
        // Caso de prueba 04: Comprueba que se haya registrado correctamente una donación
        [Test]
        [Category("CaminoFeliz")]
        [Description("Registro válido de una donación")]
        public void CP04_RegistroValido()
        {
            var formulario = AbrirFormulario();
            var articulo = TestData.Laptop();

            articulo.Telefono = "8099320053";

            formulario.CompletarFormulario(articulo);
            formulario.Publicar();

            ComprobarRegistro(formulario, articulo, "809-932-0053");
            CapturarEvidencia("Registro válido de una donación");

            Driver.Navigate().Refresh();

            Assert.That(formulario.ExisteEnListado(articulo.Nombre), Is.True);
        }

        // Caso de prueba 05: Comprueba que no se registren donaciones con datos inválidos
        [Test]
        [Category("Negativa")]
        [Description("Rechazo de donaciones con datos inválidos")]
        public void CP05_RegistroInvalido()
        {
            var formulario = AbrirFormulario();

            formulario.Publicar();

            Assert.That(formulario.ObtenerError("Nombre"), Does.Contain("Introduce el nombre del artículo."));
            Assert.That(formulario.ObtenerError("Categoria"), Does.Contain("La categoría es obligatoria."));
            Assert.That(formulario.ObtenerError("Descripcion"), Does.Contain("La descripción es obligatoria."));
            Assert.That(formulario.ObtenerError("Condicion"), Does.Contain("La condición es obligatoria."));
            Assert.That(formulario.ObtenerError("Ubicacion"), Does.Contain("La ubicación es obligatoria."));
            Assert.That(formulario.ObtenerError("Telefono"), Does.Contain("El teléfono es obligatorio."));

            ComprobarRechazo(formulario);
            CapturarEvidencia("Campos obligatorios vacíos");

            formulario.AbrirRegistro();

            var articulo = TestData.Laptop();

            articulo.Telefono = "1234567890";

            formulario.CompletarFormulario(articulo);
            formulario.Publicar();

            Assert.That(formulario.ObtenerError("Telefono"), Does.Contain("Introduce un teléfono válido de 10 dígitos."));

            ComprobarRechazo(formulario);
            CapturarEvidencia("Teléfono inválido");

            formulario.AbrirRegistro();

            articulo = TestData.Laptop();

            articulo.Categoria = "Categoria inexistente";
            articulo.Condicion = "Condicion inexistente";

            formulario.AgregarOpcionInvalida("Categoria", articulo.Categoria);
            formulario.AgregarOpcionInvalida("Condicion", articulo.Condicion);

            formulario.CompletarFormulario(articulo);
            formulario.Publicar();

            Assert.That(formulario.ObtenerError("Categoria"), Does.Contain("Selecciona una categoría válida."));
            Assert.That(formulario.ObtenerError("Condicion"), Does.Contain("Selecciona una condición válida."));

            ComprobarRechazo(formulario);
            CapturarEvidencia("Categoría y condición inválidas");
        }

        // Caso de prueba 06: Comprueba la aceptación y el rechazo de los límites de longitud
        [Test]
        [Category("ValoresLimite")]
        [Description("Validación de las longitudes máximas del formulario")]
        public void CP06_LimitesFormulario()
        {
            var formulario = AbrirFormulario();
            var articulo = TestData.Laptop();

            articulo.Nombre = new string('a', 101);
            articulo.Descripcion = new string('b', 501);
            articulo.Ubicacion = new string('c', 151);

            formulario.QuitarLimiteDelCampo("Nombre");
            formulario.QuitarLimiteDelCampo("Descripcion");
            formulario.QuitarLimiteDelCampo("Ubicacion");

            formulario.CompletarFormulario(articulo);
            formulario.Publicar();

            Assert.That(formulario.ObtenerError("Nombre"), Does.Contain("El nombre del artículo no puede superar los 100 caracteres."));
            Assert.That(formulario.ObtenerError("Descripcion"), Does.Contain("La descripción no puede superar los 500 caracteres."));
            Assert.That(formulario.ObtenerError("Ubicacion"), Does.Contain("La ubicación no puede superar los 150 caracteres."));

            ComprobarRechazo(formulario);
            CapturarEvidencia("Campos fuera del límite");

            formulario.AbrirRegistro();

            articulo.Nombre = new string('a', 100);
            articulo.Descripcion = new string('b', 500);
            articulo.Ubicacion = new string('c', 150);

            formulario.CompletarFormulario(articulo);
            formulario.Publicar();

            ComprobarRegistro(formulario, articulo, "829-455-9912");
            CapturarEvidencia("Campos en el límite");
        }

        // Inicia sesión y abre el formulario de registro de donaciones
        private DonacionPage AbrirFormulario()
        {
            var login = new LoginPage(Driver);

            login.Abrir();
            login.IniciarSesion(TestData.Usuario, TestData.Password);
            login.EsperarAcceso();

            var formulario = new DonacionPage(Driver);

            formulario.AbrirRegistro();

            return formulario;
        }

        // Comprueba el registro en el listado y la base de datos
        private void ComprobarRegistro(DonacionPage formulario, Articulo articulo, string telefonoEsperado)
        {
            Assert.That(formulario.ObtenerMensajeExito(), Does.Contain("La donación se ha publicado correctamente."));

            Assert.That(formulario.ExisteEnListado(articulo.Nombre), Is.True);
            Assert.That(formulario.ObtenerDisponibilidad(articulo.Nombre), Is.EqualTo("Disponible"));

            using var contexto = DatabaseHelper.AbrirContexto();

            Assert.That(contexto.Articulos.Count(), Is.EqualTo(1));

            var registrado = contexto.Articulos.Single();

            Assert.That(registrado.Nombre, Is.EqualTo(articulo.Nombre));
            Assert.That(registrado.Categoria, Is.EqualTo(articulo.Categoria));
            Assert.That(registrado.Descripcion, Is.EqualTo(articulo.Descripcion));
            Assert.That(registrado.Condicion, Is.EqualTo(articulo.Condicion));
            Assert.That(registrado.Ubicacion, Is.EqualTo(articulo.Ubicacion));
            Assert.That(registrado.Telefono, Is.EqualTo(telefonoEsperado));
            Assert.That(registrado.Disponible, Is.True);
        }

        // Comprueba que una donación inválida no se almacene en la bd
        private void ComprobarRechazo(DonacionPage formulario)
        {
            Assert.That(formulario.EnRegistro(), Is.True);

            using var contexto = DatabaseHelper.AbrirContexto();

            Assert.That(contexto.Articulos.Count(), Is.Zero);
        }
    }
}