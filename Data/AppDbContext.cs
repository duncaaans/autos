using AutoServiceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<ServiceItem> Services => Set<ServiceItem>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<WorkShift> WorkShifts => Set<WorkShift>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Vehicle -> User (Owner)
        modelBuilder.Entity<Vehicle>()
            .HasOne(v => v.User)
            .WithMany(u => u.Vehicles)
            .HasForeignKey(v => v.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Appointment -> Customer (User)
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.User)
            .WithMany(u => u.AppointmentsAsCustomer)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Appointment -> Mechanic (User) (optional)
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Mechanic)
            .WithMany(u => u.AppointmentsAsMechanic)
            .HasForeignKey(a => a.MechanicId)
            .OnDelete(DeleteBehavior.Restrict);

        // Appointment -> Vehicle
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Vehicle)
            .WithMany(v => v.Appointments)
            .HasForeignKey(a => a.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        // WorkShift -> Mechanic (User)
        modelBuilder.Entity<WorkShift>()
            .HasOne(ws => ws.Mechanic)
            .WithMany(u => u.WorkShifts)
            .HasForeignKey(ws => ws.MechanicId)
            .OnDelete(DeleteBehavior.Restrict);

        // Note: Appointment -> ServiceItem relationship is implicitly configured
        // via ServiceItem.Appointments collection, so no explicit configuration needed
    }
}
