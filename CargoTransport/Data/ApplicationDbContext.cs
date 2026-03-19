using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CargoTransport.Models;

namespace CargoTransport.Data
{
    public class ApplicationDbContext : IdentityDbContext<User, Role, int>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<CargoTransport.Models.Route> Routes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Уникальные индексы
            modelBuilder.Entity<Client>()
                .HasIndex(c => c.INN)
                .IsUnique();

            modelBuilder.Entity<Vehicle>()
                .HasIndex(v => v.LicensePlate)
                .IsUnique();

            modelBuilder.Entity<Driver>()
                .HasIndex(d => d.LicenseNumber)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            // Настройка связей для Order - все НЕ обязательные для валидации
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Client)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.ClientId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);  // Добавлено

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Driver)
                .WithMany(d => d.Orders)
                .HasForeignKey(o => o.DriverId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);  // Добавлено

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Vehicle)
                .WithMany(v => v.Orders)
                .HasForeignKey(o => o.VehicleId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);  // Добавлено

            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);  // Добавлено

            modelBuilder.Entity<Order>()
                .HasMany(o => o.Routes)
                .WithOne(r => r.Order)
                .HasForeignKey(r => r.OrderId)
                .IsRequired(false);  // Добавлено

            // Настройка связи Driver - Vehicle
            modelBuilder.Entity<Driver>()
                .HasOne(d => d.Vehicle)
                .WithMany(v => v.Drivers)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);  // Добавлено

            // Настройка для Client
            modelBuilder.Entity<Client>()
                .HasMany(c => c.Orders)
                .WithOne(o => o.Client)
                .HasForeignKey(o => o.ClientId)
                .IsRequired(false);

            // Настройка для Vehicle
            modelBuilder.Entity<Vehicle>()
                .HasMany(v => v.Drivers)
                .WithOne(d => d.Vehicle)
                .HasForeignKey(d => d.VehicleId)
                .IsRequired(false);

            modelBuilder.Entity<Vehicle>()
                .HasMany(v => v.Orders)
                .WithOne(o => o.Vehicle)
                .HasForeignKey(o => o.VehicleId)
                .IsRequired(false);

            // Настройка для Driver
            modelBuilder.Entity<Driver>()
                .HasMany(d => d.Orders)
                .WithOne(o => o.Driver)
                .HasForeignKey(o => o.DriverId)
                .IsRequired(false);
        }
    }
}