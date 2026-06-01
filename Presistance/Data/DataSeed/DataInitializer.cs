using Domain.Contracts;
using Domain.Entities;
using Domain.Entities.MedicationModule;
using Domain.Entities.OrderModule;
using Microsoft.EntityFrameworkCore;
using Presistance.Data.DBContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Presistance.Data.DataSeed
{
    public class DataInitializer : IDataInitializer
    {
        private readonly MedicineDBContext _dbContext;

        public DataInitializer(MedicineDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task InitializeAsync()
        {
            try
            {
                var hasMedicine = await _dbContext.Medicines.AnyAsync();
                var hasDeliveryMethod = await _dbContext.Set<DelivryMethod>().AnyAsync();

                //if (hasMedicine && hasDeliveryMethod)
                //    return;

                if (!hasMedicine)
                {
                    await SeedDataFromJson<Medicine, int>("Medicines.json", _dbContext.Medicines);
                }

                if (!hasDeliveryMethod)
                {
                    await SeedDataFromJson<DelivryMethod, int>("delivery.json", _dbContext.Set<DelivryMethod>());
                } 

                await _dbContext.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during data seeding : {ex}");
                System.Diagnostics.Debug.WriteLine($"Error during data seeding: {ex.Message}"); //ch
            }
        }

        #region Helper

        private async Task SeedDataFromJson<T, Tkey>(string filename, DbSet<T> dbset) where T : BaseEntity<Tkey>
        {
            var FilePath = Path.Combine(AppContext.BaseDirectory, "Data", "DataSeed", "JSONFiles", filename);

            if (!File.Exists(FilePath))
            {
                System.Diagnostics.Debug.WriteLine($"Path Not Found: {FilePath}");
                return;
            }

            try
            {
                using var datastream = File.OpenRead(FilePath);
                var options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
                options.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());

                var data = await JsonSerializer.DeserializeAsync<List<T>>(datastream, options);

                if (data != null && data.Any())
                {
                    await dbset.AddRangeAsync(data);
                    System.Diagnostics.Debug.WriteLine($"Successfully loaded {data.Count} items.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Serialization Error: {ex.Message}");
            }
        }

        #endregion
    }
}
