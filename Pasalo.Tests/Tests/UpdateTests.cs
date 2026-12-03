using Pasalo.Tests.Data;
using Pasalo.Tests.Helpers;
using Pasalo.Tests.Pages;

namespace Pasalo.Tests.Tests
{
    [TestFixture]
    [Category("HU-04")]
    [HistoriaUsuario("HU-04", "Editar donaciones")]
    public class UpdateTests : TestBase
    {
        // Caso de prueba 10: Comprueba que se modifique correctamente una donación
        [Test]
        [Category("CaminoFeliz")]
        [Description("Modificación válida de una donación")]
        public void CP10_ModificacionValida()
        {
            var articulo = TestData.Laptop();
            DatabaseHelper.Preparar(articulo);

            var donacion = AbrirFormulario(articulo.Id);

            Assert.That(donacion.ObtenerValorCampo("Nombre"), Is.EqualTo(articulo.Nombre));
            donacion.CambiarNombre("Laptop Lenovo Thinkpad");
            donacion.CambiarDisponibilidad("false");
            donacion.GuardarCambios();

            Assert.That(donacion.ObtenerMensajeExito(), Does.Contain("La donación se ha modificado correctamente."));
            Assert.That(donacion.ExisteEnListado("Laptop Lenovo Thinkpad"), Is.True);
            Assert.That(donacion.ExisteEnListado(articulo.Nombre), Is.False);
            Assert.That(donacion.ObtenerDisponibilidad("Laptop Lenovo Thinkpad"), Is.EqualTo("Donado"));

            using var contexto = DatabaseHelper.AbrirContexto();

            var actualizado = contexto.Articulos.Single();

            Assert.That(actualizado.Nombre, Is.EqualTo("Laptop Lenovo Thinkpad"));
            Assert.That(actualizado.Disponible, Is.False);
            Assert.That(actualizado.Descripcion, Is.EqualTo(articulo.Descripcion));
        }

        // Caso de prueba 11: Comprueba que no se guarde una donación sin nombre
        [Test]
        [Category("Negativa")]
        [Description("Modificación con el nombre vacío")]
        public void CP11_ModificacionInvalida()
        {
            var articulo = TestData.Laptop();
            DatabaseHelper.Preparar(articulo);

            var donacion = AbrirFormulario(articulo.Id);

            donacion.CambiarNombre("");
            donacion.GuardarCambios();
            Assert.That(donacion.ObtenerError("Nombre"), Does.Contain("Introduce el nombre del artículo."));

            using var contexto = DatabaseHelper.AbrirContexto();

            var registrado = contexto.Articulos.Single();
            Assert.That(registrado.Nombre, Is.EqualTo(articulo.Nombre));
        }

        // Caso de prueba 12: Comprueba la longitud máxima del nombre
        [Test]
        [Category("ValoresLimite")]
        [Description("Validación de la longitud máxima del nombre")]
        public void CP12_LimiteNombre()
        {
            var articulo = TestData.Laptop();
            DatabaseHelper.Preparar(articulo);

            var donacion = AbrirFormulario(articulo.Id);
            string nombreValido = new string('a', 100);

            donacion.CambiarNombre(nombreValido);
            donacion.GuardarCambios();

            Assert.That(donacion.ObtenerMensajeExito(), Does.Contain("La donación se ha modificado correctamente."));
            Assert.That(donacion.ExisteEnListado(nombreValido), Is.True);

            CapturarEvidencia("Nombre en el límite");

            donacion.AbrirEdicion(articulo.Id);
            donacion.QuitarLimiteDelCampo("Nombre");
            donacion.CambiarNombre(new string('a', 101));
            donacion.GuardarCambios();

            Assert.That(donacion.ObtenerError("Nombre"), Does.Contain("El nombre del artículo no puede superar los 100 caracteres."));

            using var contexto = DatabaseHelper.AbrirContexto();
            var registrado = contexto.Articulos.Single();

            Assert.That(registrado.Nombre, Is.EqualTo(nombreValido));

            CapturarEvidencia("Nombre fuera del límite");
        }

        // Inicia sesión y abre el formulario de edición
        private DonacionPage AbrirFormulario(int id)
        {
            var login = new LoginPage(Driver);

            login.Abrir();
            login.IniciarSesion(TestData.Usuario, TestData.Password);
            login.EsperarAcceso();

            var donacion = new DonacionPage(Driver);

            donacion.AbrirEdicion(id);

            return donacion;
        }
    }
}