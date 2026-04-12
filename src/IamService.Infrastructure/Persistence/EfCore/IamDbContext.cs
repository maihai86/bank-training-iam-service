using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.Consent;
using IamService.Domain.Aggregates.DeviceTrust;
using IamService.Domain.Aggregates.Session;
using IamService.Domain.Aggregates.User;
using Microsoft.EntityFrameworkCore;

namespace IamService.Infrastructure.Persistence.EfCore;

public sealed class IamDbContext : DbContext, IUnitOfWork
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<DeviceTrust> DeviceTrusts => Set<DeviceTrust>();
    public DbSet<Consent> Consents => Set<Consent>();

    public IamDbContext(DbContextOptions<IamDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IamDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
