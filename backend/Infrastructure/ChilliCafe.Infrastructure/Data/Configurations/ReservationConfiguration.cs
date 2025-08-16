using ChilliCafe.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChilliCafe.Infrastructure.Data.Configurations;

/// <summary>
/// Configures the database schema for the Reservation entity.
/// </summary>
public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        // Set the primary key
        builder.HasKey(r => r.Id);

        // Configure properties
        builder.Property(r => r.CustomerName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.CustomerEmail)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(r => r.NumberOfGuests)
            .IsRequired();

        builder.Property(r => r.ReservationDateTime)
            .IsRequired();

        // Configure the enum to be stored as a string in the database for readability
        builder.Property(r => r.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);
    }
}