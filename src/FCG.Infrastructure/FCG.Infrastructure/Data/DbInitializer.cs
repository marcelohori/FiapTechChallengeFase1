using FCG.Domain.Entities;
using FCG.Domain.Enums;

namespace FCG.Infrastructure.Data;

public static class DbInitializer
{
    public static void Initialize(FcgDbContext context)
    {
       
        // Verifica se o BD possui dados
        if (context.Users.Any())
        {
            return; // Retorna dados
        }

        // Dados do Administrador
        var admin = User.CreateAdmin(
            "FCG Administrator",
            "admin@fiap.com.br",
            "Admin@2024!");

        context.Users.Add(admin);

        // Dados aleatorios de jogos
        var games = new[]
        {
            Game.Create(
                "Code Warriors",
                "Learn programming concepts through epic coding battles. Master algorithms and data structures.",
                GameCategory.Programming,
                49.90m,
                new DateTime(2024, 1, 15)),

            Game.Create(
                "Algorithm Quest",
                "Journey through the world of algorithms. Solve puzzles using sorting, searching, and optimization techniques.",
                GameCategory.Algorithms,
                59.90m,
                new DateTime(2024, 3, 10)),

            Game.Create(
                "Data Structure Dungeon",
                "Explore dungeons filled with arrays, linked lists, trees, and graphs. Build efficient data structures to progress.",
                GameCategory.DataStructures,
                54.90m,
                new DateTime(2024, 5, 20)),

            Game.Create(
                "Neural Network Nexus",
                "Dive into the world of machine learning and AI. Train models and understand neural networks.",
                GameCategory.MachineLearning,
                69.90m,
                new DateTime(2024, 7, 1)),

            Game.Create(
                "Cyber Defense Academy",
                "Learn cybersecurity fundamentals while defending against virtual attacks. Understand encryption and security protocols.",
                GameCategory.Cybersecurity,
                64.90m,
                new DateTime(2024, 9, 15))
        };

        context.Games.AddRange(games);

        // Salva mudancas
        context.SaveChanges();
    }
}