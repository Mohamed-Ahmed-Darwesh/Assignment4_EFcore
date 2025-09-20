
using EFcore_4.Airline_Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFcore_4.DB_Contexts
{
    public class AirlinDBContext : DbContext
    {
        public AirlinDBContext() : base()
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = .; Database = AirlinesDataBase ; Trusted_Connection = true ; TrustServerCertificate = true ");

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Aircraft>()
                .HasOne(a=> a.Airline)
                .WithMany(ar=>ar.Aircrafts)
                .HasForeignKey(a=> a.AL_Id);

            modelBuilder.Entity<Aircraft>()
                .OwnsOne(a => a.Crew, crew =>
                {
                    crew.Property(c => c.Maj_pilot).HasColumnName("Maj_pilot");
                    crew.Property(c => c.Assistant).HasColumnName("Assistant");
                    crew.Property(c => c.Host1).HasColumnName("Host1");
                    crew.Property(c => c.Host2).HasColumnName("Host2");
                });


            modelBuilder.Entity<Aircraft_Routes>()
                .HasOne(acr=> acr.Aircraft)
                .WithMany(ar=>ar.Aircraft_Routes)
                .HasForeignKey(ar => ar.AC_Id);
            modelBuilder.Entity<Aircraft_Routes>()
                .HasOne(acr=> acr.Route)
                .WithMany(r=> r.Aircraft_Routes)
                .HasForeignKey(ar => ar.Route_Id);


        }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Emp_Qualifications> Emp_Qualifications { get; set; }
        public DbSet<Aircraft_Routes> Aircraft_Routes { get; set; }
        public DbSet<Airline_Phones> Airline_Phones { get; set; }

        public DbSet<Crew> Crews { get; set; }
        }
}
