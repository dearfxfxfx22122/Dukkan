using Domain.Models.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Configrurations
{
    public class CustomerConfiguration
    : IEntityTypeConfiguration<Customer>
    {
        public void Configure(
        EntityTypeBuilder<Customer> builder)
        {
            builder.Property(c => c.FullName)
                   .IsRequired().HasMaxLength(150);
            builder.Property(c => c.Email)
                   .IsRequired().HasMaxLength(200);
            builder.HasIndex(c => c.Email).IsUnique();
        }
    }
}
