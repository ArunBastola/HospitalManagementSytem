using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HospitalMangementSytem.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Patient> Patients { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Patient>().ToTable("tblPatient");
        }

    }
}