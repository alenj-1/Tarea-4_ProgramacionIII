using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pasalo.Data;
using Pasalo.Models;

namespace Pasalo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Sirve para cargar los archivos CSS, Bootstrap y JS durante las pruebas
            if (builder.Environment.IsEnvironment("Testing"))
            {
                builder.WebHost.UseStaticWebAssets();
            }

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Configuración del DbContext con base de datos SQLite
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Servicio para que las contraseñas queden protegidas con hash
            builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

            // Configuración de la autenticación usando cookies
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.Cookie.Name = "Pasalo.Auth";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Cookie.SameSite = SameSiteMode.Lax;
                    options.ExpireTimeSpan = TimeSpan.FromHours(2);
                    options.SlidingExpiration = true;
                });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            // Aplica las migraciones de la base de datos
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                context.Database.Migrate();

                // Crea un usuario de demostración
                if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing"))
                {
                    if (!context.Usuarios.Any(u => u.NombreUsuario == "Alen"))
                    {
                        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();

                        var usuario = new Usuario
                        {
                            NombreUsuario = "Alen"
                        };

                        usuario.PasswordHash = passwordHasher.HashPassword(usuario, "Pasalo1");
                        context.Usuarios.Add(usuario);
                        context.SaveChanges();
                    }
                }
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
