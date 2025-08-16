using System.Reflection;
using ChilliCafe.Application.Interfaces;
using ChilliCafe.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChilliCafe.Infrastructure.Data;

//dotnet ef migrations add InitialCreate --project backend/Infrastructure/ChilliCafe.Infrastructure --startup-project backend/Presentation/ChilliCafe.Api
//dotnet ef database update --project backend/Infrastructure/ChilliCafe.Infrastructure --startup-project backend/Presentation/ChilliCafe.Api
public class ChilliCafeDbContext(DbContextOptions<ChilliCafeDbContext> options) : DbContext(options), IUnitOfWork
{
    // Represents the collection of all Reservation entities in the database.
    public DbSet<Reservation> Reservations { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // This line scans the current assembly (Infrastructure project) for any
        // classes that implement IEntityTypeConfiguration and applies them automatically.
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }
}