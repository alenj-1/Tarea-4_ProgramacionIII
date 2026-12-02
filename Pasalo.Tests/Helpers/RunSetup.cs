using Pasalo.Tests.Helpers;

namespace Pasalo.Tests
{
    [SetUpFixture]
    public class RunSetup
    {
        // Genera un reporte nuevo al comenzar cada ejecución de pruebas
        [OneTimeSetUp]
        public void IniciarEjecucion()
        {
            ReportHelper.Iniciar();
        }
    }
}