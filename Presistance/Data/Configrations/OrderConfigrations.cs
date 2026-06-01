using Domain.Entities.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistance.Data.Configrations
{
    public class OrderConfigrations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(X => X.SubTotal)
                    .HasPrecision(8, 2);

            builder.OwnsOne(X=>X.Adderess, OEntity =>
            {
                OEntity.Property(X => X.FirstName).HasMaxLength(50);
                OEntity.Property(X => X.FirstName).HasMaxLength(50);
                OEntity.Property(X => X.City).HasMaxLength(50);
                OEntity.Property(X => X.Country).HasMaxLength(50);
                OEntity.Property(X => X.Street).HasMaxLength(50);

            });
        }
    }
}
