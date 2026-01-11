using Microsoft.EntityFrameworkCore;
using practice_login1.Application.Commons.Interfaces;
using practice_login1.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practice_login1.Infrastructure.Data
{
    public class AppDbContext : DbContext, IApplicationDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("practice_login1");
            modelBuilder.Entity<User>(entities =>
            {
                entities.HasKey(e => e.Id);
                entities.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entities.Property(e => e.PasswordHash).IsRequired();
                entities.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entities.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(15);
                entities.Property(e => e.CreatedAt).IsRequired().HasDefaultValueSql("GETDATE()");
                entities.Property(e => e.UpdatedAt).IsRequired().HasDefaultValueSql("GETDATE()");
                entities.Property(e => e.LastUpdatedAt).IsRequired().HasDefaultValueSql("GETDATE()");
                entities.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
            });
                 
               
          
        }
        public DbSet<User> Users { get; set; }

    }
}
