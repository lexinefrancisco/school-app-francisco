using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Models;

namespace SchoolApp.Data
{
    public class SchoolAppContext : DbContext
    {
        public SchoolAppContext(DbContextOptions<SchoolAppContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Student { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>()
        .Property(s => s.Name)
        .IsRequired(false);

    modelBuilder.Entity<Student>()
        .Property(s => s.Email)
        .IsRequired(false);

    modelBuilder.Entity<Student>()
        .Property(s => s.Phone)
        .IsRequired(false);
        }
    }
}