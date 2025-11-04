using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FCG.Infrastructure.Data;

/// <summary>
/// Esta fábrica é usada pela ferramenta de linha de comando 'dotnet ef' (para migrações)
/// Ela precisa encontrar o appsettings.json para obter a string de conexão.
/// </summary>
public class FcgDbContextFactory : IDesignTimeDbContextFactory<FcgDbContext>
{
    public FcgDbContext CreateDbContext(string[] args)
    {
        // O 'dotnet ef' roda a partir do diretório do projeto (FCG.Infrastructure\FCG.Infrastructure)

        // --- TODO ---
        // Com base na sua estrutura de pastas (ex: .../src/FCG.Infrastructure/FCG.Infrastructure),
        // precisamos subir DOIS níveis para 'src/' e então descer para 'FCG.API/FCG.API/'.
        string apiProjectPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "FCG.API", "FCG.API"));

        if (!Directory.Exists(apiProjectPath))
        {
            // Fallback se a estrutura for diferente (ex: /src/FCG.Infrastructure e /src/FCG.API)
            apiProjectPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "FCG.API"));
        }

        if (!Directory.Exists(apiProjectPath))
        {
            // Fallback final se nenhuma das anteriores funcionar
            apiProjectPath = Directory.GetCurrentDirectory();
        }


        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(apiProjectPath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true) // Tornamos 'optional: false' para falhar se não encontrar
            .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true) // Prioriza o Development
            .AddEnvironmentVariables()
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<FcgDbContext>();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
        {
            // Lança um erro mais detalhado
            throw new InvalidOperationException($"Connection string 'DefaultConnection' not found. " +
                $"Make sure appsettings.json is in the FCG.API project and set to 'Copy if newer'. " +
                $"Path searched: {apiProjectPath}");
        }

        optionsBuilder.UseSqlServer(connectionString,
            // Informa ao EF que o assembly das migrações é este (FCG.Infrastructure)
            b => b.MigrationsAssembly(typeof(FcgDbContextFactory).Assembly.FullName));

        return new FcgDbContext(optionsBuilder.Options);
    }
}

