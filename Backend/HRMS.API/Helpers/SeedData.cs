using HRMS.API.Data;
using HRMS.API.Models;
using Microsoft.AspNetCore.Identity;

namespace HRMS.API.Helpers
{
    public static class SeedData
    {
        public static async Task Initialize(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Create roles if they don't exist
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }
            if (!await roleManager.RoleExistsAsync("HR"))
            {
                await roleManager.CreateAsync(new IdentityRole("HR"));
            }
            if (!await roleManager.RoleExistsAsync("Employee"))
            {
                await roleManager.CreateAsync(new IdentityRole("Employee"));
            }

            // Create Admin user
            var adminUser = await userManager.FindByEmailAsync("admin@hrms.com");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin@hrms.com",
                    Email = "admin@hrms.com",
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Create HR user
            var hrUser = await userManager.FindByEmailAsync("hr@hrms.com");
            if (hrUser == null)
            {
                hrUser = new ApplicationUser
                {
                    UserName = "hr@hrms.com",
                    Email = "hr@hrms.com",
                    FirstName = "HR",
                    LastName = "Manager",
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(hrUser, "HR123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(hrUser, "HR");
                }
            }

            // Create Employee user
            var employeeUser = await userManager.FindByEmailAsync("employee@hrms.com");
            if (employeeUser == null)
            {
                employeeUser = new ApplicationUser
                {
                    UserName = "employee@hrms.com",
                    Email = "employee@hrms.com",
                    FirstName = "John",
                    LastName = "Doe",
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(employeeUser, "Employee123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(employeeUser, "Employee");
                }
            }

            // Create sample employees
            if (!context.Employees.Any())
            {
                var adminEmployee = new Employee
                {
                    FirstName = "Admin",
                    LastName = "User",
                    Email = "admin@hrms.com",
                    PhoneNumber = "+1234567890",
                    Address = "123 Admin Street, City, State 12345",
                    DateOfBirth = new DateTime(1985, 1, 1),
                    JoiningDate = new DateTime(2020, 1, 1),
                    Position = "System Administrator",
                    BasicSalary = 80000,
                    DepartmentId = 1, // HR Department
                    UserId = adminUser.Id,
                    IsActive = true
                };

                var hrEmployee = new Employee
                {
                    FirstName = "HR",
                    LastName = "Manager",
                    Email = "hr@hrms.com",
                    PhoneNumber = "+1234567891",
                    Address = "456 HR Avenue, City, State 12345",
                    DateOfBirth = new DateTime(1988, 5, 15),
                    JoiningDate = new DateTime(2021, 3, 1),
                    Position = "HR Manager",
                    BasicSalary = 75000,
                    DepartmentId = 1, // HR Department
                    UserId = hrUser.Id,
                    IsActive = true
                };

                var regularEmployee = new Employee
                {
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "employee@hrms.com",
                    PhoneNumber = "+1234567892",
                    Address = "789 Employee Road, City, State 12345",
                    DateOfBirth = new DateTime(1990, 8, 20),
                    JoiningDate = new DateTime(2022, 6, 1),
                    Position = "Software Developer",
                    BasicSalary = 65000,
                    DepartmentId = 2, // IT Department
                    UserId = employeeUser.Id,
                    IsActive = true
                };

                context.Employees.AddRange(adminEmployee, hrEmployee, regularEmployee);
                await context.SaveChangesAsync();
            }

            // Create sample attendance records
            if (!context.Attendances.Any())
            {
                var today = DateTime.Today;
                var employees = context.Employees.ToList();

                foreach (var employee in employees)
                {
                    // Create attendance for the last 7 days
                    for (int i = 6; i >= 0; i--)
                    {
                        var date = today.AddDays(-i);
                        var clockInTime = date.AddHours(9); // 9 AM
                        var clockOutTime = date.AddHours(17); // 5 PM

                        var attendance = new Attendance
                        {
                            EmployeeId = employee.Id,
                            ClockInTime = clockInTime,
                            ClockOutTime = clockOutTime,
                            TotalHours = clockOutTime - clockInTime,
                            Date = date,
                            Notes = "Regular work day"
                        };

                        context.Attendances.Add(attendance);
                    }
                }

                await context.SaveChangesAsync();
            }

            // Create sample leaves
            if (!context.Leaves.Any())
            {
                var employees = context.Employees.ToList();
                var leaveTypes = context.LeaveTypes.ToList();

                if (employees.Any() && leaveTypes.Any())
                {
                    var sampleLeave = new Leave
                    {
                        EmployeeId = employees.First().Id,
                        LeaveTypeId = leaveTypes.First().Id,
                        StartDate = DateTime.Today.AddDays(7),
                        EndDate = DateTime.Today.AddDays(9),
                        NumberOfDays = 3,
                        Reason = "Annual vacation",
                        Status = Models.LeaveStatus.Pending,
                        CreatedAt = DateTime.UtcNow
                    };

                    context.Leaves.Add(sampleLeave);
                    await context.SaveChangesAsync();
                }
            }

            // Create sample payroll records
            if (!context.Payrolls.Any())
            {
                var employees = context.Employees.ToList();
                var currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

                foreach (var employee in employees)
                {
                    var payroll = new Payroll
                    {
                        EmployeeId = employee.Id,
                        PayPeriod = currentMonth,
                        BasicSalary = employee.BasicSalary,
                        HRA = employee.BasicSalary * 0.4m, // 40% of basic salary
                        Bonus = 0,
                        Deductions = employee.BasicSalary * 0.1m, // 10% deductions
                        NetPay = employee.BasicSalary + (employee.BasicSalary * 0.4m) - (employee.BasicSalary * 0.1m),
                        WorkingDays = 22,
                        LeaveDays = 0,
                        LeaveWithoutPay = 0,
                        TaxAmount = employee.BasicSalary * 0.05m, // 5% tax
                        GeneratedAt = DateTime.UtcNow,
                        GeneratedBy = "System",
                        IsPaid = false
                    };

                    context.Payrolls.Add(payroll);
                }

                await context.SaveChangesAsync();
            }
        }
    }
} 