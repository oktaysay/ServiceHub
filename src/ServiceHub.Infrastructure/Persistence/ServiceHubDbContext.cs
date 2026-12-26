using ServiceHub.Domain.ErpTransfers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Domain.Customers;
using ServiceHub.Domain.Devices;
using ServiceHub.Domain.Parts;
using ServiceHub.Domain.ServiceTickets;
using ServiceHub.Infrastructure.Identity;

namespace ServiceHub.Infrastructure.Persistence;

public class ServiceHubDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    public ServiceHubDbContext(DbContextOptions<ServiceHubDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<Part> Parts => Set<Part>();
    public DbSet<ServiceTicket> ServiceTickets => Set<ServiceTicket>();
    public DbSet<ServiceTicketPart> ServiceTicketParts => Set<ServiceTicketPart>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<ErpTransfer> ErpTransfers => Set<ErpTransfer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ServiceTicket>()
            .HasIndex(ticket => ticket.TrackingCode)
            .IsUnique();

        modelBuilder.Entity<ServiceTicket>()
            .HasIndex(ticket => new { ticket.Status, ticket.CreatedAtUtc });

        modelBuilder.Entity<ErpTransfer>()
            .HasIndex(transfer => transfer.ServiceTicketId)
            .IsUnique();

        modelBuilder.Entity<ErpTransfer>()
            .HasOne<ServiceTicket>()
            .WithMany()
            .HasForeignKey(transfer => transfer.ServiceTicketId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RefreshToken>()
            .HasIndex(token => token.TokenHash)
            .IsUnique();

        modelBuilder.Entity<RefreshToken>()
            .HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(token => token.UserId);

        modelBuilder.Entity<Part>()
            .Property<uint>("Version")
            .IsRowVersion();

        modelBuilder.Entity<Device>()
            .HasOne<Customer>()
            .WithMany()
            .HasForeignKey(device => device.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ServiceTicket>()
            .HasOne<Device>()
            .WithMany()
            .HasForeignKey(ticket => ticket.DeviceId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ServiceTicketPart>()
            .HasOne<ServiceTicket>()
            .WithMany()
            .HasForeignKey(usedPart => usedPart.ServiceTicketId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ServiceTicketPart>()
            .HasOne<Part>()
            .WithMany()
            .HasForeignKey(usedPart => usedPart.PartId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}