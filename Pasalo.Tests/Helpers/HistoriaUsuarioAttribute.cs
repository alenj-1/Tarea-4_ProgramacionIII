namespace Pasalo.Tests.Helpers
{
    // Identifica la historia de usuario asociada a una clase de pruebas
    [AttributeUsage(AttributeTargets.Class, Inherited = true)]
    public sealed class HistoriaUsuarioAttribute : Attribute
    {
        public string Codigo { get; }
        public string Jira { get; }
        public string Titulo { get; }
        public string Descripcion { get; }

        public HistoriaUsuarioAttribute(string codigo, string jira, string titulo, string descripcion)
        {
            Codigo = codigo;
            Jira = jira;
            Titulo = titulo;
            Descripcion = descripcion;
        }
    }
}