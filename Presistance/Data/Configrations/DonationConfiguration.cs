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
    public class DonationConfiguration : IEntityTypeConfiguration<Donation>
    {
        public void Configure(EntityTypeBuilder<Donation> builder)
        {
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Quantity)
                   .IsRequired();

            builder.Property(d => d.Status)
                   .HasConversion<string>()   
                   .IsRequired();

            builder.Property(d => d.RejectionReason)
                   .HasMaxLength(200);

            builder.Property(d => d.CreatedAt)
                   .IsRequired();

            builder.HasOne(d => d.User)
                   .WithMany()
                   .HasForeignKey(d => d.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.User)
                   .WithMany()
                   .HasForeignKey(d => d.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.ApprovedBy)
                   .WithMany()
                   .HasForeignKey(d => d.ApprovedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.Medicine)
                   .WithMany()
                   .HasForeignKey(d => d.MedicineId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
