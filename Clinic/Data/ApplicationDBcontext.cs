using Clinic.model;
using Clinic.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Clinic.Data
{
    public class ApplicationDBcontext : DbContext
    {
        public ApplicationDBcontext(DbContextOptions<ApplicationDBcontext> options) : base(options) { }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Admin> Admins { get; set; }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Reservation>Reservations  { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ContactUs> ContactUs { get; set; }
        public DbSet<Specialization> Specializations { get; set; }

   }
}
