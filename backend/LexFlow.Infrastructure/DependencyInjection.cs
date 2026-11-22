using LexFlow.Application.Interfaces;
using LexFlow.Infrastructure.Persistence;
using LexFlow.Infrastructure.Persistence.Queries;
using LexFlow.Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LexFlow.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers EF Core (SQL Server) and the Infrastructure implementations of Application interfaces.
    /// </summary>
    /// <param name="services">The DI container.</param>
    /// <param name="connectionString">SQL Server connection string (user secrets locally, env vars in AWS).</param>
    /// <param name="isDevelopment">
    /// Enables development-only behaviour: sample-data seeding, detailed errors and parameter values in SQL logs.
    /// </param>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        bool isDevelopment)
    {
        // AddDbContext registers LexFlowDbContext as Scoped: one instance per HTTP request.
        services.AddDbContext<LexFlowDbContext>(options =>
        {
            options.UseSqlServer(connectionString);

            if (isDevelopment)
            {
                // Show parameter values in logged SQL. Never in Production: they can contain personal data.
                options.EnableSensitiveDataLogging().EnableDetailedErrors();

                var seeder = new DevelopmentDataSeeder(TimeProvider.System);
                options.UseSeeding((context, _) => seeder.Seed(context));
                options.UseAsyncSeeding((context, _, cancellationToken) => seeder.SeedAsync(context, cancellationToken));
            }
        });

        services.AddScoped<IMatterReportQueries, MatterReportQueries>();

        return services;
    }
}
