using ApcefFutebolLivre.Services;
using Microsoft.Azure.Cosmos;

namespace ApcefFutebolLivre
{
    public class Program
    {
        public static void Main(string[] args)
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

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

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
