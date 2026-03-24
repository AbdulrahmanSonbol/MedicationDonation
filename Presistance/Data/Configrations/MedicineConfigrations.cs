using Domain.Entities.MedicationModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistance.Data.Configrations
{
    internal class MedicineConfigrations : IEntityTypeConfiguration<Medicine>
    {
        public void Configure(EntityTypeBuilder<Medicine> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(M => M.Name)
                .IsRequired()
                .HasMaxLength(70);

            builder.Property(M => M.Description)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(M => M.Quantity)
                .IsRequired();

            builder.Property(M => M.PictureUrl)
                .IsRequired()
              .HasMaxLength(700);

            builder.Property(M => M.CreatedAt)
               .IsRequired();

            builder.Property(M => M.MedicationCategory)
               .IsRequired();

            builder.Property(M => M.MedicineStatus)
               .IsRequired();

            builder.Property(M => M.ExpiryDate)
               .IsRequired();

            builder.Property(M => M.Form)
               .IsRequired();

            builder.Property(M => M.IsDeleted)
                .HasDefaultValue("false");

        }
    }
}
