using HRMS.API.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HRMS.API.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Leave> Leaves { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<SalaryComponent> SalaryComponents { get; set; }
        public DbSet<Document> Documents { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Employee Configuration
            builder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                entity.Property(e => e.Address).HasMaxLength(500);
                entity.Property(e => e.BasicSalary).HasColumnType("decimal(18,2)");
                
                entity.HasOne(e => e.Department)
                    .WithMany(d => d.Employees)
                    .HasForeignKey(e => e.DepartmentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.User)
                    .WithOne()
                    .HasForeignKey<Employee>(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Department Configuration
            builder.Entity<Department>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Name).IsRequired().HasMaxLength(100);
                entity.Property(d => d.Description).HasMaxLength(500);
            });

            // Leave Configuration
            builder.Entity<Leave>(entity =>
            {
                entity.HasKey(l => l.Id);
                entity.Property(l => l.Reason).IsRequired().HasMaxLength(500);
                entity.Property(l => l.Comments).HasMaxLength(1000);
                
                entity.HasOne(l => l.Employee)
                    .WithMany(e => e.Leaves)
                    .HasForeignKey(l => l.EmployeeId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(l => l.LeaveType)
                    .WithMany(lt => lt.Leaves)
                    .HasForeignKey(l => l.LeaveTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // LeaveType Configuration
            builder.Entity<LeaveType>(entity =>
            {
                entity.HasKey(lt => lt.Id);
                entity.Property(lt => lt.Name).IsRequired().HasMaxLength(50);
                entity.Property(lt => lt.Description).HasMaxLength(200);
                entity.Property(lt => lt.DefaultDays).IsRequired();
            });

            // Attendance Configuration
            builder.Entity<Attendance>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.ClockInTime).IsRequired();
                entity.Property(a => a.ClockOutTime);
                entity.Property(a => a.Notes).HasMaxLength(500);
                
                entity.HasOne(a => a.Employee)
                    .WithMany(e => e.Attendances)
                    .HasForeignKey(a => a.EmployeeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Payroll Configuration
            builder.Entity<Payroll>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.BasicSalary).HasColumnType("decimal(18,2)");
                entity.Property(p => p.HRA).HasColumnType("decimal(18,2)");
                entity.Property(p => p.Bonus).HasColumnType("decimal(18,2)");
                entity.Property(p => p.Deductions).HasColumnType("decimal(18,2)");
                entity.Property(p => p.NetPay).HasColumnType("decimal(18,2)");
                entity.Property(p => p.PayPeriod).IsRequired();
                
                entity.HasOne(p => p.Employee)
                    .WithMany(e => e.Payrolls)
                    .HasForeignKey(p => p.EmployeeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // SalaryComponent Configuration
            builder.Entity<SalaryComponent>(entity =>
            {
                entity.HasKey(sc => sc.Id);
                entity.Property(sc => sc.Name).IsRequired().HasMaxLength(100);
                entity.Property(sc => sc.Amount).HasColumnType("decimal(18,2)");
                entity.Property(sc => sc.Type).IsRequired();
                
                entity.HasOne(sc => sc.Payroll)
                    .WithMany(p => p.SalaryComponents)
                    .HasForeignKey(sc => sc.PayrollId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Document Configuration
            builder.Entity<Document>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.FileName).IsRequired().HasMaxLength(255);
                entity.Property(d => d.FilePath).IsRequired().HasMaxLength(500);
                entity.Property(d => d.FileType).IsRequired().HasMaxLength(50);
                entity.Property(d => d.Description).HasMaxLength(500);
                
                entity.HasOne(d => d.Employee)
                    .WithMany(e => e.Documents)
                    .HasForeignKey(d => d.EmployeeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Seed Data
            SeedData(builder);
        }

        private void SeedData(ModelBuilder builder)
        {
            // Seed Departments
            builder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Human Resources", Description = "HR Department" },
                new Department { Id = 2, Name = "Information Technology", Description = "IT Department" },
                new Department { Id = 3, Name = "Finance", Description = "Finance Department" },
                new Department { Id = 4, Name = "Marketing", Description = "Marketing Department" },
                new Department { Id = 5, Name = "Operations", Description = "Operations Department" }
            );

            // Seed Leave Types
            builder.Entity<LeaveType>().HasData(
                new LeaveType { Id = 1, Name = "Annual Leave", Description = "Regular annual leave", DefaultDays = 21 },
                new LeaveType { Id = 2, Name = "Sick Leave", Description = "Medical leave", DefaultDays = 14 },
                new LeaveType { Id = 3, Name = "Maternity Leave", Description = "Maternity leave", DefaultDays = 90 },
                new LeaveType { Id = 4, Name = "Paternity Leave", Description = "Paternity leave", DefaultDays = 14 },
                new LeaveType { Id = 5, Name = "Unpaid Leave", Description = "Leave without pay", DefaultDays = 0 }
            );
        }
    }
} 