using EmployeeTaskManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace EmployeeTaskManagement.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public DbSet<Employee> Employees { get; set; } // EF I want an Employee table
        public DbSet<EmployeeTask> EmployeeTasks { get; set; } // same concept

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Employee is connected through AssignedEmployeeId
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Employee>()
                .HasOne<IdentityUser>()
                .WithOne()
                .HasForeignKey<Employee>(e => e.IdentityUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EmployeeTask>()
                .HasOne(task => task.Employee)
                .WithMany()
                .HasForeignKey(task => task.AssignedEmployeeId);
        }

    }
}
