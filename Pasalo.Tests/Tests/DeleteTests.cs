using Pasalo.Tests.Data;
using Pasalo.Tests.Helpers;
using Pasalo.Tests.Pages;

namespace Pasalo.Tests.Tests
{
    [TestFixture]
    [Category("HU-05")]
    [HistoriaUsuario("HU-05", "Eliminar donaciones")]
    public class DeleteTests : TestBase
    {
        // Caso de prueba 13: Comprueba la eliminación correcta de una donación
        [Test]
        [Category("CaminoFeliz")]
        [Description("Eliminación válida de una donación")]
        public void CP13_EliminacionValida()
        {
            var laptop = TestData.Laptop();
            var mochila = TestData.Mochila();
            DatabaseHelper.Preparar(laptop, mochila);

            var donacion = AbrirFormulario(laptop.Id);
            Assert.That(donacion.ObtenerDatoDetalle("Nombre del artículo"), Is.EqualTo(laptop.Nombre));

            string confirmacion = donacion.Eliminar(true);

            Assert.That(confirmacion, Does.Contain("¿Estás seguro de que deseas eliminar esta donación?"));
            Assert.That(donacion.ObtenerMensajeExito(), Does.Contain("La donación se ha eliminado correctamente."));
            Assert.That(donacion.ExisteEnListado(laptop.Nombre), Is.False);
            Assert.That(donacion.ExisteEnListado(mochila.Nombre), Is.True);

            using var contexto = DatabaseHelper.AbrirContexto();

            Assert.That(contexto.Articulos.Count(), Is.EqualTo(1));
            Assert.That(contexto.Articulos.Single().Id, Is.EqualTo(mochila.Id));
        }

        // Caso de prueba 14: Comprueba que una donación se conserve al cancelar su eliminación
        [Test]
        [Category("Negativa")]
        [Description("Cancelación de la eliminación")]
        public void CP14_EliminacionCancelada()
        {
            var articulo = TestData.Laptop();
            DatabaseHelper.Preparar(articulo);

            var donacion = AbrirFormulario(articulo.Id);

            donacion.Eliminar(false);
            Assert.That(donacion.ObtenerDatoDetalle("Nombre del artículo"), Is.EqualTo(articulo.Nombre));

            donacion.VolverAlListado();
            Assert.That(donacion.ExisteEnListado(articulo.Nombre), Is.True);

            using var contexto = DatabaseHelper.AbrirContexto();

            Assert.That(contexto.Articulos.Count(), Is.EqualTo(1));
            Assert.That(contexto.Articulos.Single().Nombre, Is.EqualTo(articulo.Nombre));
        }

        // Caso de prueba 15: Comprueba la eliminación de la última donación registrada
        [Test]
        [Category("ValoresLimite")]
        [Description("Eliminación de la última donación registrada")]
        public void CP15_EliminacionUltimoRegistro()
        {
            var articulo = TestData.Laptop();
            DatabaseHelper.Preparar(articulo);

            var donacion = AbrirFormulario(articulo.Id);

            donacion.Eliminar(true);
            Assert.That(donacion.ObtenerMensajeExito(), Does.Contain("La donación se ha eliminado correctamente."));
            Assert.That(donacion.ObtenerMensajeListado(),Does.Contain("Aún no hay donaciones registradas."));
            Assert.That(donacion.ExisteEnListado(articulo.Nombre), Is.False);

            using var contexto = DatabaseHelper.AbrirContexto();
            Assert.That(contexto.Articulos.Count(), Is.Zero);
        }

        // Inicia sesión y abre el formulario de eliminación
        private DonacionPage AbrirFormulario(int id)
        {
            var login = new LoginPage(Driver);

            login.Abrir();
            login.IniciarSesion(TestData.Usuario, TestData.Password);
            login.EsperarAcceso();

            var donacion = new DonacionPage(Driver);

            donacion.AbrirEliminacion(id);

            return donacion;
        }
    }
}