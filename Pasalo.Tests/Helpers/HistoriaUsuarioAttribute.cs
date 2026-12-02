namespace Pasalo.Tests.Helpers
{
    // Identifica la historia de usuario asociada a una clase de pruebas
    [AttributeUsage(AttributeTargets.Class, Inherited = true)]
    public sealed class HistoriaUsuarioAttribute : Attribute
    {
        public string Codigo { get; }
        public string Titulo { get; }

        public HistoriaUsuarioAttribute(string codigo, string titulo)
        {
            Codigo = codigo;
            Titulo = titulo;
        }
    }
}