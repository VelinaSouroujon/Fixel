using Fixel.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Fixel.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }

        public DbSet<RepairTicket> RepairTickets { get; set; }

        public DbSet<Device> Devices { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<DeviceModel> DeviceModels { get; set; }

        public DbSet<DeviceType> DeviceTypes { get; set; }

        public DbSet<Manufacturer> Manufacturers { get; set; }

        public DbSet<Technician> Technicians { get; set; }

        public DbSet<TechnicianSpecialty> TechnicianSpecialties { get; set; }

        public DbSet<SparePart> SpareParts { get; set; }

        public DbSet<SparePartDeviceType> SparePartDeviceTypes { get; set; }

        public DbSet<Approval> Approvals { get; set; }

        public DbSet<DeviceCollection> DeviceCollections { get; set; }

        public DbSet<DiagnosticFee> DiagnosticFees { get; set; }

        public DbSet<Pricing> Pricing { get; set; }

        public DbSet<HourlyPricing> HourlyPricing { get; set; }

        public DbSet<FixedPricing> FixedPricing { get; set; }

        public DbSet<Payment> Payments { get; set; }

        public DbSet<Test> Tests { get; set; }

        public DbSet<Warranty> Warranties { get; set; }

        public DbSet<RepairTicketSparePart> RepairTicketSpareParts { get; set; }

        public DbSet<StatusHistory> StatusHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
