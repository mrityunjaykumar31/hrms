using AutoMapper;
using HRMS.API.Models;
using HRMS.API.DTOs;

namespace HRMS.API.Helpers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // User mappings
            CreateMap<ApplicationUser, UserDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));

            // Employee mappings
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
                .ForMember(dest => dest.YearsOfService, opt => opt.MapFrom(src => src.YearsOfService));

            CreateMap<CreateEmployeeDto, Employee>();
            CreateMap<UpdateEmployeeDto, Employee>();

            // Department mappings
            CreateMap<Department, DepartmentDto>()
                .ForMember(dest => dest.EmployeeCount, opt => opt.MapFrom(src => src.Employees.Count));

            // Leave mappings
            CreateMap<Leave, LeaveDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.FullName))
                .ForMember(dest => dest.LeaveTypeName, opt => opt.MapFrom(src => src.LeaveType.Name));

            CreateMap<CreateLeaveDto, Leave>();
            CreateMap<LeaveType, LeaveTypeDto>();

            // Attendance mappings
            CreateMap<Attendance, AttendanceDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.FullName))
                .ForMember(dest => dest.IsClockedOut, opt => opt.MapFrom(src => src.IsClockedOut))
                .ForMember(dest => dest.WorkedHours, opt => opt.MapFrom(src => src.WorkedHours));

            CreateMap<ClockInDto, Attendance>();
            CreateMap<ClockOutDto, Attendance>();

            // Payroll mappings
            CreateMap<Payroll, PayrollDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.FullName));

            CreateMap<CreatePayrollDto, Payroll>();
            CreateMap<SalaryComponent, SalaryComponentDto>();

            // Document mappings
            CreateMap<Document, DocumentDto>();
        }
    }
} 