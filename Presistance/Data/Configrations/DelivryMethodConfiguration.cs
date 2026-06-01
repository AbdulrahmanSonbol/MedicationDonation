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
    public class DelivryMethodConfiguration : IEntityTypeConfiguration<DelivryMethod>
    {
        public void Configure(EntityTypeBuilder<DelivryMethod> builder)
        {
           builder.Property(X => X.Price)
                    .HasPrecision(8, 2);


            builder.Property(X => X.ShortName)
                    .HasMaxLength(50);

            builder.Property(X => X.DeliveryTime)
                   .HasMaxLength(50);

            builder.Property(X => X.Description)
                   .HasMaxLength(100);

        }
    }
}
