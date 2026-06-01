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
    public class RequestConfigrations
    {

        public void Configure(EntityTypeBuilder<Request> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.RequestedQuantity)
                .IsRequired();

            builder.Property(r => r.Status)
               .HasConversion<string>()
               .IsRequired();

            builder.Property(r => r.RejectionReason)
              .HasMaxLength(200);

            builder.Property(r => r.CreatedAt)
                .IsRequired();


            builder.HasOne(r => r.User)
                   .WithMany()
                   .HasForeignKey(r => r.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.ApprovedBy)
                   .WithMany()
                   .HasForeignKey(r => r.ApprovedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Medicine)
                   .WithMany()
                   .HasForeignKey(r => r.MedicineId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
