using Pasalo.Models;

namespace Pasalo.Tests.Data
{
    public static class TestData
    {
        public const string Usuario = "Alen";
        public const string Password = "Pasalo1";

        // Genera un nombre de usuario con el límite de caracteres especificado
        public static string UsuarioLimite(int longitud)
        {
            char caracter = longitud switch
            {
                49 => 'a',
                50 => 'b',
                _ => 'c'
            };

            return new string(caracter, longitud);
        }

        // Registro de una laptop de ejemplo para las pruebas
        public static Articulo Laptop()
        {
            return new Articulo
            {
                Id = 1,
                Nombre = "Laptop Lenovo",
                Categoria = "Tecnología",
                Descripcion = "Laptop perfecta para realizar trabajos y asignaciones.",
                Condicion = "Buen estado",
                Ubicacion = "Puerto Plata",
                Telefono = "829-455-9912",
                Disponible = true
            };
        }

        // Registro de una mochila de ejemplo para las pruebas
        public static Articulo Mochila()
        {
            return new Articulo
            {
                Id = 2,
                Nombre = "Mochila escolar",
                Categoria = "Educación",
                Descripcion = "Mochila grande de tres compartimentos ideal para estudiantes.",
                Condicion = "Como nuevo",
                Ubicacion = "Santo Domingo",
                Telefono = "809-932-0053",
                Disponible = true
            };
        }
    }
}