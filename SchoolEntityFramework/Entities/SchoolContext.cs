using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolEntityFramework.Entities
{
    public class SchoolContext : DbContext
    {
        public DbSet<Teacher> Teachers { get; set; } = null!;
        public DbSet<Pupil> Pupils { get; set; } = null!;
        public SchoolContext() : base() { }

        public SchoolContext(DbContextOptions<SchoolContext> options) : base(options) { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=(localdb)\MSSQLLocalDB;Database=SchoolDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Teacher>()
                .HasMany(t => t.Pupils)
                .WithMany(p => p.Teachers)
                .UsingEntity(j => j.ToTable("TeacherPupil"));

            modelBuilder.Entity<Teacher>().Property(x => x.FirstName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Teacher>().Property(x => x.LastName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Teacher>().Property(x => x.Gender).IsRequired();
            modelBuilder.Entity<Teacher>().Property(x => x.Subject).IsRequired().HasMaxLength(100);

            modelBuilder.Entity<Pupil>().Property(x => x.FirstName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Pupil>().Property(x => x.LastName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Pupil>().Property(x => x.Gender).IsRequired();
            modelBuilder.Entity<Pupil>().Property(x => x.Class).IsRequired().HasMaxLength(20);
        }
    }
}
