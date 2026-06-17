using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Data.Entities;

namespace TaskManagement.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Tasks> Tasks { get; set; }
        public DbSet<TasksItem> TaskItems { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Tasks Configuration
            modelBuilder.Entity<Tasks>()
                .HasKey(t => t.TaskId);

            modelBuilder.Entity<Tasks>()
                .Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Tasks>()
                .Property(t => t.Description)
                .HasMaxLength(500);

            // TaskItem Configuration
            modelBuilder.Entity<TasksItem>()
                .HasKey(ti => ti.TaskItemId);

            modelBuilder.Entity<TasksItem>()
                .Property(ti => ti.ItemName)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<TasksItem>()
                .HasOne(ti => ti.Task)
                .WithMany(t => t.TaskItems)
                .HasForeignKey(ti => ti.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TasksItem>()
                .HasOne(ti => ti.Employee)
                .WithMany(e => e.TaskItems)
                .HasForeignKey(ti => ti.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);

            // Employee Configuration
            modelBuilder.Entity<Employee>()
                .HasKey(e => e.EmployeeId);

            modelBuilder.Entity<Employee>()
                .Property(e => e.EmployeeNo)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Employee>()
                .Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Employee>()
                .Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Employee>()
                .Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Email)
                .IsUnique();

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.EmployeeNo)
                .IsUnique();
        }
    }
}
