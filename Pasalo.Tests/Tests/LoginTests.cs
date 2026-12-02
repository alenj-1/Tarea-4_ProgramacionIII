using Microsoft.AspNetCore.Identity;
using Pasalo.Models;
using Pasalo.Tests.Data;
using Pasalo.Tests.Helpers;
using Pasalo.Tests.Pages;

namespace Pasalo.Tests.Tests
{
    [TestFixture]
    [Category("HU-01")]
    [HistoriaUsuario("HU-01", "Iniciar sesión")]
    public class LoginTests : TestBase
    {
        // Caso de prueba 01: Comprueba que el acceso al sistema sea con las credenciales correctas
        [Test]
        [Category("CaminoFeliz")]
        [Description("Login válido")]
        public void CP01_LoginValido()
        {
            var login = new LoginPage(Driver);

            login.Abrir();
            login.IniciarSesion(TestData.Usuario, TestData.Password);
            login.EsperarAcceso();

            Assert.That(login.EnDonaciones(), Is.True);
            Assert.That(login.ObtenerSaludo(), Does.Contain(TestData.Usuario));
            Assert.That(login.SesionActiva(), Is.True);

            CapturarEvidencia("Login válido");

            login.CerrarSesion();

            Assert.That(login.EnLogin(), Is.True);
            Assert.That(login.SesionActiva(), Is.False);
        }

        // Caso de prueba 02: Comprueba que se rechacen las credenciales incorrectas
        [Test]
        [Category("Negativa")]
        [Description("Login incorrecto")]
        public void CP02_LoginIncorrecto()
        {
            var login = new LoginPage(Driver);

            login.Abrir();
            login.IniciarSesion(TestData.Usuario, "Incorrecta123");

            Assert.That(login.ObtenerErrorCredenciales(), Does.Contain("El nombre de usuario o la contraseña son incorrectos."));

            Assert.That(login.EnLogin(), Is.True);
            Assert.That(login.SesionActiva(), Is.False);

            CapturarEvidencia("Login incorrecto");

            Driver.Navigate().GoToUrl(TestPaths.BaseUrl + "/Articulos");

            Assert.That(login.EnLogin(), Is.True);
            Assert.That(login.SesionActiva(), Is.False);
        }

        // Caso de prueba 02: Comprueba que las credenciales sean obligatorias
        [Test]
        [Category("Negativa")]
        [Description("Campos obligatorios vacíos")]
        public void CP02_CamposVacios()
        {
            var login = new LoginPage(Driver);

            login.Abrir();
            login.IniciarSesion("", "");

            Assert.That(login.ObtenerErrorUsuario(), Does.Contain("El nombre de usuario es obligatorio."));

            Assert.That(login.ObtenerErrorPassword(), Does.Contain("La contraseña es obligatoria."));

            Assert.That(login.SesionActiva(), Is.False);
        }

        // Caso de prueba 03: Comprueba las longitudes permitidas de las credenciales
        [TestCase(49, 99, TestName = "CP03_CredencialesProximasAlLimite", Description = "Credenciales próximas al límite")]
        [TestCase(50, 100, TestName = "CP03_CredencialesEnElLimite", Description = "Credenciales en el límite")]
        [Category("ValoresLimite")]
        public void CP03_CredencialesValidas(int longitudUsuario, int longitudPassword)
        {
            var login = new LoginPage(Driver);

            string usuario = TestData.UsuarioLimite(longitudUsuario);
            string password = new string('a', longitudPassword);

            PrepararPassword(usuario, password);

            login.Abrir();
            login.IniciarSesion(usuario, password);
            login.EsperarAcceso();

            Assert.That(login.EnDonaciones(), Is.True);
            Assert.That(login.ObtenerSaludo(), Does.Contain(usuario));
            Assert.That(login.SesionActiva(), Is.True);
        }

        // Caso de prueba 03: Comprueba que se rechace un nombre de usuario que sea demasiado largo
        [Test]
        [Category("ValoresLimite")]
        [Description("Nombre de usuario demasiado largo")]
        public void CP03_UsuarioFueraDelLimite()
        {
            var login = new LoginPage(Driver);

            login.Abrir();
            login.QuitarLimiteDelCampoUsuario();

            login.IniciarSesion(TestData.UsuarioLimite(51), TestData.Password);

            Assert.That(login.ObtenerErrorUsuario(), Does.Contain("El nombre de usuario no puede superar los 50 caracteres."));

            Assert.That(login.EnLogin(), Is.True);
            Assert.That(login.SesionActiva(), Is.False);
        }

        // Caso de prueba 03: Comprueba que se rechace una contraseña que sea demasiado larga
        [Test]
        [Category("ValoresLimite")]
        [Description("Contraseña demasiado larga")]
        public void CP03_PasswordFueraDelLimite()
        {
            var login = new LoginPage(Driver);

            login.Abrir();
            login.QuitarLimiteDelCampoPassword();

            string password = new string('a', 101);

            login.IniciarSesion(TestData.Usuario, password);

            Assert.That(login.ObtenerErrorPassword(), Does.Contain("La contraseña no puede superar los 100 caracteres."));

            Assert.That(login.EnLogin(), Is.True);
            Assert.That(login.SesionActiva(), Is.False);
        }

        // Prepara la contraseña del usuario para las pruebas de límites
        private void PrepararPassword(string nombreUsuario, string password)
        {
            using var contexto = DatabaseHelper.AbrirContexto();

            var usuario = contexto.Usuarios.First(u => u.NombreUsuario == nombreUsuario);

            var passwordHasher = new PasswordHasher<Usuario>();

            usuario.PasswordHash = passwordHasher.HashPassword(usuario, password);

            contexto.SaveChanges();
        }
    }
}