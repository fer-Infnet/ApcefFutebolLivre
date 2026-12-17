using ApcefFutebolLivre.Services;
using Microsoft.Azure.Cosmos;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace ApcefFutebolLivre
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Registro do Azure Cosmos DB (obrigatório para os Controllers funcionarem)
            builder.Services.AddSingleton<CosmosDbService>(sp =>
            {
                var config = sp.GetRequiredService<IConfiguration>();
                string connectionString = config["CosmosDb:ConnectionString"]
                    ?? throw new InvalidOperationException("ConnectionString do CosmosDb não configurada.");
                string databaseName = config["CosmosDb:DatabaseName"] ?? "ApcefFutebolDb";

                var cosmosClient = new CosmosClient(connectionString);
                return new CosmosDbService(cosmosClient, databaseName);
            });

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Conta/Login";
                    options.LogoutPath = "/Conta/Logout";
                    options.AccessDeniedPath = "/Conta/AcessoNegado";
                    options.ExpireTimeSpan = TimeSpan.FromDays(7); // Mantém logado por 7 dias no celular/PC
                    options.SlidingExpiration = true;
                });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var cosmosService = scope.ServiceProvider.GetRequiredService<CosmosDbService>();
                var adminLogin = "fertavares"; // Seu login de acesso
                var adminExistente = await cosmosService.ObterUsuarioPorLoginAsync(adminLogin);

                if (adminExistente == null)
                {
                    var admin = new Models.Usuario
                    {
                        Nome = "Fer Tavares",
                        Login = adminLogin,
                        Perfil = "Admin",
                        Ativo = true
                    };
                    var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<Models.Usuario>();
                    admin.SenhaHash = hasher.HashPassword(admin, "Apcef@2026"); // Troque em "Meu Perfil" após o 1º login!

                    await cosmosService.SalvarUsuarioAsync(admin);
                }
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication(); // <--- Obrigatório vir ANTES de UseAuthorization
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            await app.RunAsync();
        }
    }
}