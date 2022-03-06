using Microsoft.EntityFrameworkCore;
using Patients.Domain.Models;

namespace Patients.Infrastructure;

public class PatientsContext : DbContext
{
    public PatientsContext(DbContextOptions<PatientsContext> options) : base(options) { }

    public DbSet<Patient> Patients { get; set; }
    public DbSet<MedicalRecord> MedicalRecords { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>().OwnsOne(p => p.Address);
        modelBuilder.Entity<Patient>().HasMany(p => p.MedicalRecords).WithOne().HasForeignKey("PatientId");
    }
}