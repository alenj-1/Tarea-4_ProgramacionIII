using Pasalo.Tests.Data;
using Pasalo.Tests.Helpers;
using Pasalo.Tests.Pages;

namespace Pasalo.Tests.Tests
{
    [TestFixture]
    [Category("HU-06")]
    [HistoriaUsuario("HU-06", "Buscar y filtrar donaciones")]
    public class SearchTests : TestBase
    {
        // Caso de prueba 16: Comprueba la búsqueda y el filtrado de donaciones
        [Test]
        [Category("CaminoFeliz")]
        [Description("Búsqueda y filtrado de donaciones")]
        public void CP16_BusquedaValida()
        {
            var laptop = TestData.Laptop();
            var mochila = TestData.Mochila();

            mochila.Nombre = "Mochila para laptop";
            DatabaseHelper.Preparar(laptop, mochila);

            var donacion = IniciarSesion();

            donacion.BuscarYFiltrar("Laptop");
            Assert.That(donacion.ExisteEnListado(laptop.Nombre), Is.True);
            Assert.That(donacion.ExisteEnListado(mochila.Nombre), Is.True);

            donacion.BuscarYFiltrar("Laptop", "Tecnología", "Buen estado", "true");
            Assert.That(donacion.ExisteEnListado(laptop.Nombre), Is.True);
            Assert.That(donacion.ExisteEnListado(mochila.Nombre), Is.False);

            CapturarEvidencia("Búsqueda con filtros aplicados");

            donacion.LimpiarFiltros();
            Assert.That(donacion.ExisteEnListado(laptop.Nombre), Is.True);
            Assert.That(donacion.ExisteEnListado(mochila.Nombre), Is.True);

            CapturarEvidencia("Listado sin filtros");
        }

        // Caso de prueba 17: Comprueba cómo actúa una búsqueda sin resultados
        [Test]
        [Category("Negativa")]
        [Description("Búsqueda sin coincidencias")]
        public void CP17_BusquedaSinResultados()
        {
            var laptop = TestData.Laptop();
            var mochila = TestData.Mochila();

            DatabaseHelper.Preparar(laptop, mochila);

            var donacion = IniciarSesion();
            donacion.BuscarYFiltrar("Televisor");

            Assert.That(donacion.ObtenerMensajeListado(), Does.Contain("No se encontraron donaciones que coincidan con tu búsqueda."));
            Assert.That(donacion.ExisteEnListado(laptop.Nombre), Is.False);
            Assert.That(donacion.ExisteEnListado(mochila.Nombre), Is.False);

            using var contexto = DatabaseHelper.AbrirContexto();

            Assert.That(contexto.Articulos.Count(), Is.EqualTo(2));
        }

        // Caso de prueba 18: Comprueba la longitud máxima de la búsqueda
        [Test]
        [Category("ValoresLimite")]
        [Description("Validación de la longitud máxima de búsqueda")]
        public void CP18_LimiteBusqueda()
        {
            var articulo = TestData.Laptop();

            articulo.Nombre = new string('a', 100);
            DatabaseHelper.Preparar(articulo);

            var donacion = IniciarSesion();
            donacion.BuscarYFiltrar(new string('a', 100));

            Assert.That(donacion.ExisteEnListado(articulo.Nombre), Is.True);

            CapturarEvidencia("Búsqueda en el límite");

            donacion.QuitarLimiteDelCampo("busqueda");
            donacion.BuscarYFiltrar(new string('a', 101));

            Assert.That(donacion.ObtenerErrorBusqueda(), Does.Contain("La búsqueda no puede superar los 100 caracteres."));
            Assert.That(donacion.ExisteEnListado(articulo.Nombre), Is.False);

            CapturarEvidencia("Búsqueda fuera del límite");
        }

        // Inicia sesión y permite acceder al listado de donaciones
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