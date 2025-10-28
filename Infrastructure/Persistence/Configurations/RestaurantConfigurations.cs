using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    internal class RestaurantConfigurations : IEntityTypeConfiguration<Restaurant>
    {
        public void Configure(EntityTypeBuilder<Restaurant> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Name).IsRequired().HasMaxLength(100);
            builder.Property(r => r.Description).HasMaxLength(500);
            builder.Property(r => r.Category).HasMaxLength(50);
            builder.Property(r => r.ContactEmail).HasMaxLength(100);
            builder.Property(r => r.ContactNumber).HasMaxLength(15);
            builder.Property(r => r.HasDelivery).IsRequired();
            builder.OwnsOne(r => r.Address, a =>
            {
                a.Property(ad => ad.Street).HasMaxLength(100).IsRequired(false).HasColumnName("Street");
                a.Property(ad => ad.City).HasMaxLength(50).IsRequired(false).HasColumnName("City");
                a.Property(ad => ad.PostalCode).HasMaxLength(50).IsRequired(false).HasColumnName("PostalCode");
            });

            builder.HasMany(r => r.Dishes)
                   .WithOne()
                   .HasForeignKey(d => d.RestaurantId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}