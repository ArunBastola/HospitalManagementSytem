using System.Collections.Generic;
using HospitalManagementSytem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalMangementSytem.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Login> Logins { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Patient>().ToTable("tblPatient");
            modelBuilder.Entity<Login>().ToTable("tblLogin"); 
        }

    }
}