using Pasalo.Tests.Data;
using Pasalo.Tests.Helpers;
using Pasalo.Tests.Pages;

namespace Pasalo.Tests.Tests
{
    [TestFixture]
    [Category("HU-03")]
    [HistoriaUsuario("HU-03", "Consultar donaciones")]
    public class ReadTests : TestBase
    {
        // Caso de prueba 07: Comprueba que se consulten correctamente los datos de una donación
        [Test]
        [Category("CaminoFeliz")]
        [Description("Consulta válida de una donación")]
        public void CP07_ConsultaValida()
        {
            var laptop = TestData.Laptop();
            var mochila = TestData.Mochila();

            DatabaseHelper.Preparar(laptop, mochila);

            var donacion = IniciarSesion();

            Assert.That(donacion.ExisteEnListado(laptop.Nombre), Is.True);
            Assert.That(donacion.ExisteEnListado(mochila.Nombre), Is.True);

            CapturarEvidencia("Listado de donaciones registradas");

            donacion.VerDetalles(mochila.Nombre);

            Assert.That(donacion.ObtenerNombreDetalle(), Is.EqualTo(mochila.Nombre));
            Assert.That(donacion.ObtenerDatoDetalle("Categoría"), Is.EqualTo(mochila.Categoria));
            Assert.That(donacion.ObtenerDatoDetalle("Descripción"), Is.EqualTo(mochila.Descripcion));
            Assert.That(donacion.ObtenerDatoDetalle("Condición"), Is.EqualTo(mochila.Condicion));
            Assert.That(donacion.ObtenerDatoDetalle("Ubicación"), Is.EqualTo(mochila.Ubicacion));
            Assert.That(donacion.ObtenerDatoDetalle("Teléfono de contacto"), Is.EqualTo(mochila.Telefono));
            Assert.That(donacion.ObtenerDatoDetalle("Disponibilidad"), Is.EqualTo("Disponible"));

            CapturarEvidencia("Detalles de la donación consultada");
        }

        // Caso de prueba 08: Comprueba el comportamiento cuando no existe la donación que se solicitó
        [Test]
        [Category("Negativa")]
        [Description("Consulta de una donación inexistente")]
        public void CP08_ConsultaInvalida()
        {
            var donacion = IniciarSesion();

            Assert.That(donacion.ObtenerMensajeListado(), Does.Contain("Aún no hay donaciones registradas."));
            CapturarEvidencia("Listado sin donaciones");

            donacion.AbrirDetalles(999);

            Assert.That(donacion.ObtenerTextoPagina(), Does.Contain("No se pudo encontrar la donación solicitada."));
            CapturarEvidencia("Donación inexistente");
        }

        // Caso de prueba 09: Comprueba la aceptación y el rechazo del límite inferior del id
        [Test]
        [Category("ValoresLimite")]
        [Description("Validación del límite inferior del identificador")]
        public void CP09_LimiteIdentificador()
        {
            var articulo = TestData.Laptop();
            DatabaseHelper.Preparar(articulo);

            var donacion = IniciarSesion();

            donacion.AbrirDetalles(1);
            Assert.That(donacion.ObtenerNombreDetalle(), Is.EqualTo(articulo.Nombre));
            CapturarEvidencia("Identificador en el límite");

            donacion.AbrirDetalles(0);
            Assert.That(donacion.ObtenerTextoPagina(),Does.Contain("El id de la donación debe ser mayor que cero."));
            CapturarEvidencia("Identificador fuera del límite");
        }

        // Inicia sesión y permite acceder a las donaciones
        private DonacionPage IniciarSesion()
        {
            var login = new LoginPage(Driver);

            login.Abrir();
            login.IniciarSesion(TestData.Usuario, TestData.Password);
            login.EsperarAcceso();

            return new DonacionPage(Driver);
        }
    }
}