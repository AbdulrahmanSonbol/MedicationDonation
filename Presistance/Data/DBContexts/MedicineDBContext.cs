using Domain.Entities.MedicationModule;
using Microsoft.EntityFrameworkCore;
using Presistance.Data.Configrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Presistance.Data.DBContexts
{
    public class MedicineDBContext : DbContext 
    {

        public MedicineDBContext(DbContextOptions<MedicineDBContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MedicineConfigrations).Assembly);
        }


        #region DBSet
        
        public DbSet <Medicine> Medicines { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<Donation> Donations { get; set; }

        #endregion

    }
}
