using CustomerManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerManagement.Infraestructure.Persistence
{
    public class CustomerDbContext : DbContext
    {
        public CustomerDbContext(DbContextOptions<CustomerDbContext> options) : base(options)
        {
        }

        public DbSet<Domain.Entities.Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => new { e.Id, e.DocType, e.DocNumber });
                entity.Property(e => e.DocType).IsRequired();
                entity.Property(e => e.DocNumber).IsRequired();
                entity.OwnsOne(e => e.FirstName, firstName =>
                {
                    firstName.Property(f => f.Value).IsRequired();
                });
                entity.OwnsOne(e => e.LastName, lastName =>
                {
                    lastName.Property(f => f.Value).IsRequired();
                });
                entity.OwnsOne(e => e.Age, age =>
                {
                    age.Property(f => f.Value).IsRequired();
                });
            });
        }
    }
}
