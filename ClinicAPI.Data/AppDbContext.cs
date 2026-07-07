using ClinicAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicAPI.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
       public DbSet<Appointment> Appointments {get;set;}
       public DbSet<Patient> Patients {get;set;}
       public DbSet<Doctor> Doctors {get;set;}
    }
}