using Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using Presistance.Data.DBContexts;
using Presistance.IdentityData.DBContexts;

namespace MedicationDonationWeb.Extentions
{
    public static class WepApplicationRegistration
    {
        public static async Task<WebApplication> MigrateDatabaseAsync(this WebApplication app)
        {
            await using var scop = app.Services.CreateAsyncScope();

            var dbcontextservse = scop.ServiceProvider.GetRequiredService<MedicineDBContext>();

            var pendingmigrations = await dbcontextservse.Database.GetPendingMigrationsAsync();

            if (pendingmigrations.Any())
                await dbcontextservse.Database.MigrateAsync();

            return app;
        }
        public static async Task<WebApplication> MigrateIdentityDatabaseAsync(this WebApplication app)
        {
            await using var scop = app.Services.CreateAsyncScope();

            var dbcontextservse = scop.ServiceProvider.GetRequiredService<MedeicineIdentityDBContexts>();

            var pendingmigrations = await dbcontextservse.Database.GetPendingMigrationsAsync();

            if (pendingmigrations.Any())
                await dbcontextservse.Database.MigrateAsync();

            return app;
        }

        public static async Task<WebApplication> SeedDatabaseAsync(this WebApplication app)
        {
            await using var scop = app.Services.CreateAsyncScope();

            var datainitializer = scop.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Default");

            await datainitializer.InitializeAsync();

            return app;

        }

        public static async Task<WebApplication> SeedIdentityDatabaseAsync(this WebApplication app)
        {
            await using var scop = app.Services.CreateAsyncScope();

            var datainitializer = scop.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Identity");

            await datainitializer.InitializeAsync();

            return app;

        }

    }
}
