using AracKiralama.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Extra> Extras => Set<Extra>();
    public DbSet<CarBooking> Bookings => Set<CarBooking>();
    public DbSet<BookingExtra> BookingExtras => Set<BookingExtra>();
    public DbSet<MaintenancePeriod> MaintenancePeriods => Set<MaintenancePeriod>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);   // Identity tabloları

        b.Entity<Car>(e =>
        {
            e.Property(x => x.Id).HasMaxLength(20);
            e.Property(x => x.Brand).HasMaxLength(50);
            e.Property(x => x.Model).HasMaxLength(50);
            e.Property(x => x.Category).HasMaxLength(30);
            e.Property(x => x.FuelType).HasMaxLength(20);
            e.Property(x => x.Transmission).HasMaxLength(20);
            e.Property(x => x.ImageUrl).HasMaxLength(300);
            e.Property(x => x.DailyPrice).HasPrecision(10, 2);
            e.ToTable(t => t.HasCheckConstraint("CK_Cars_Values", "[DailyPrice] > 0 AND [Seats] > 0"));
        });

        b.Entity<Extra>(e =>
        {
            e.Property(x => x.Id).HasMaxLength(20);
            e.Property(x => x.Name).HasMaxLength(50);
            e.Property(x => x.DailyPrice).HasPrecision(10, 2);
            e.ToTable(t => t.HasCheckConstraint("CK_Extras_Price", "[DailyPrice] >= 0"));
        });

        b.Entity<CarBooking>(e =>
        {
            e.ToTable("Bookings", t =>
            {
                t.HasCheckConstraint("CK_Bookings_Dates", "[ReturnDate] > [PickupDate]");
                t.HasCheckConstraint("CK_Bookings_Total", "[TotalAmount] >= 0");
            });
            e.Property(x => x.Id).HasMaxLength(36);
            e.Property(x => x.Code).HasMaxLength(20);
            e.HasIndex(x => x.Code).IsUnique();
            e.HasIndex(x => new { x.CarId, x.PickupDate, x.ReturnDate });
            e.Property(x => x.CustomerName).HasMaxLength(100);
            e.Property(x => x.Email).HasMaxLength(150);
            e.Property(x => x.Phone).HasMaxLength(20);
            e.Property(x => x.PickupDate).HasColumnType("date");
            e.Property(x => x.ReturnDate).HasColumnType("date");
            e.Property(x => x.TotalAmount).HasPrecision(12, 2);
            e.HasOne(x => x.Car).WithMany().HasForeignKey(x => x.CarId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasMany(x => x.Extras).WithOne().HasForeignKey(x => x.BookingId);
        });

        b.Entity<BookingExtra>(e =>
        {
            e.HasKey(x => new { x.BookingId, x.ExtraId });
            e.Property(x => x.DailyPriceAtBooking).HasPrecision(10, 2);
            e.HasOne(x => x.Extra).WithMany().HasForeignKey(x => x.ExtraId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<MaintenancePeriod>(e =>
        {
            e.ToTable(t => t.HasCheckConstraint("CK_Maint_Dates", "[EndDate] >= [StartDate]"));
            e.Property(x => x.StartDate).HasColumnType("date");
            e.Property(x => x.EndDate).HasColumnType("date");
            e.Property(x => x.Description).HasMaxLength(200);
            e.HasOne(x => x.Car).WithMany().HasForeignKey(x => x.CarId);
        });
    }
}