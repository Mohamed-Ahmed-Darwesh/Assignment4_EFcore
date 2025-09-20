
using Microsoft.EntityFrameworkCore;
using SectionC_EFcore_4.models.Q1;
using SectionC_EFcore_4.models.Q2;
using SectionC_EFcore_4.models.Q3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SectionC_EFcore_4
{
    public class SectionCDbcontext : DbContext
    {
        public SectionCDbcontext():base()
        {
        }
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=SectionC_EFcore_4;Trusted_Connection = true ; TrustServerCertificate = true");
        }
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vehicle>()
                .HasDiscriminator<int>("VehicleTypeId")
                .HasValue<Vehicle>(0)
                .HasValue<Car>(1)
                .HasValue<Bus>(2);

            modelBuilder.Entity<Payment>().ToTable("payments");
            modelBuilder.Entity<CreditCardPayment>().ToTable("creditPayments");
            modelBuilder.Entity<CashPayment>().ToTable("CashPayments");

        }
        public DbSet<Vehicle> Vehicles { get; set; }


        public DbSet<Payment> Payments { get; set; }
        public DbSet<CreditCardPayment> CreditCardPayments { get; set; }
        public DbSet<CashPayment> CashPayments { get; set; }


        public DbSet<Book> Books { get; set; }
        public DbSet<Electronics> Electronics { get; set; }
    }
}
