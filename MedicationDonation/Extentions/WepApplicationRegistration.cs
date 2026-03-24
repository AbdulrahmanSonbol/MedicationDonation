using Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using Presistance.Data.DBContexts;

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


        public static async Task<WebApplication> SeedDataAsync(this WebApplication app)
        {
            await using var scop = app.Services.CreateAsyncScope();

            var datainitializer = scop.ServiceProvider.GetRequiredService<IDataInitializer>();

            await datainitializer.InitializeAsync();

            return app;

        }

    }
}
