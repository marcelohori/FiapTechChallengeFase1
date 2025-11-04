using FCG.Application.Services;
using FCG.Infrastructure.Data;
using HotChocolate;
using HotChocolate.AspNetCore;
using HotChocolate.Data;
using HotChocolate.Execution.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using static FCG.API.GraphQL.GameQueries;

namespace FCG.API.GraphQL;

public static class GraphQLExtensions
{
    public static IServiceCollection AddGraphQLServices(this IServiceCollection services)
    {
        services
            .AddGraphQLServer()
            .AddQueryType<GameQueries>()               // Suas queries
            .AddFiltering()
            .AddSorting()
            .AddProjections()                          // ✅ importante para DTOs
            .AddErrorFilter<GraphQLErrorFilter>();     // ✅ adiciona log de erros

        return services;
    }

    public static WebApplication UseGraphQLPipeline(this WebApplication app)
    {
        app.MapGraphQL("/graphql");
        return app;
    }
}
