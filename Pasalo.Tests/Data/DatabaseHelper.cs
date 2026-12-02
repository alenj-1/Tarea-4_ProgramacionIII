using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Pasalo.Data;
using Pasalo.Models;
using Pasalo.Tests.Helpers;

namespace Pasalo.Tests.Data
{
    public static class DatabaseHelper
    {
        public static ApplicationDbContext AbrirContexto()
        {
            if (!File.Exists(TestPaths.Database))
            {
                throw new FileNotFoundException("Inicia Pásalo con el perfil Testing.", TestPaths.Database);
            }

            var conexion = new SqliteConnectionStringBuilder
            {
                DataSource = TestPaths.Database,
                Mode = SqliteOpenMode.ReadWrite
            };

            var opciones = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(conexion.ToString()).Options;

            return new ApplicationDbContext(opciones);
        }

        // Prepara los usuarios y artículos para que estén listos antes de cada escenario de prueba
        public static void Preparar(params Articulo[] articulos)
        {
            using var context = AbrirContexto();
            using var transaccion = context.Database.BeginTransaction();

            // Solo limpia la base de datos de pruebas
            context.Articulos.ExecuteDelete();
            context.Usuarios.ExecuteDelete();

            // Prepara los usuarios necesarios
            var passwordHasher = new PasswordHasher<Usuario>();

            string[] nombres =
            {
                TestData.Usuario,
                TestData.UsuarioLimite(49),
                TestData.UsuarioLimite(50)
            };

            foreach (var nombre in nombres)
            {
                var usuario = new Usuario
                {
                    NombreUsuario = nombre
                };

                usuario.PasswordHash = passwordHasher.HashPassword(usuario, TestData.Password);
                context.Usuarios.Add(usuario);
            }

            // Prepara los artículos que son requeridos para cada escenario
            context.Articulos.AddRange(articulos);

            context.SaveChanges();
            transaccion.Commit();
        }
    }
}