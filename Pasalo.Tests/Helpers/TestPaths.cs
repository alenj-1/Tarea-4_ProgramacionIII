namespace Pasalo.Tests.Helpers
{
    public static class TestPaths
    {
        public const string BaseUrl = "https://localhost:7196";

        public static string TestProject { get; } = BuscarProyecto();

        public static string Database => Path.GetFullPath(Path.Combine(TestProject, "..", "Pasalo", "PasaloTestDb"));

        public static string Reports => Path.Combine(TestProject, "Reports");

        public static string Screenshots => Path.Combine(Reports, "Screenshots");

        // Busca el proyecto desde la carpeta donde se ejecutan las pruebas
        private static string BuscarProyecto()
        {
            DirectoryInfo? carpeta = new DirectoryInfo(AppContext.BaseDirectory);

            while (carpeta != null)
            {
                if (File.Exists(Path.Combine(carpeta.FullName, "Pasalo.Tests.csproj")))
                {
                    return carpeta.FullName;
                }

                carpeta = carpeta.Parent;
            }

            throw new DirectoryNotFoundException("No se encontró el proyecto Pasalo.Tests.");
        }
    }
}