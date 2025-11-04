using FCG.API;
using FCG.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FCG.Tests.Integration.WebApplicationFactory;

public class FcgWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureTestServices(services =>
        {
            // Remove o contexto SQL Server original
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<FcgDbContext>));

            if (descriptor != null)
                services.Remove(descriptor);

            // Usa InMemory para os testes
            services.AddDbContext<FcgDbContext>(options =>
            {
                options.UseInMemoryDatabase("FcgTestDb");
            });

            // Inicializa banco
            var sp = services.BuildServiceProvider();

            using var scope = sp.CreateScope();
            var scopedServices = scope.ServiceProvider;
            var db = scopedServices.GetRequiredService<FcgDbContext>();
            var logger = scopedServices.GetRequiredService<ILogger<FcgWebApplicationFactory>>();

            try
            {
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();
                DbInitializer.Initialize(db);
                logger.LogInformation("Banco de dados InMemory inicializado com sucesso para testes.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao inicializar banco de testes: {Message}", ex.Message);
                throw;
            }
        });
    }
}
