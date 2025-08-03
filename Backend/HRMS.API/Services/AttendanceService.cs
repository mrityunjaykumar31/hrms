using HRMS.API.DTOs;
using HRMS.API.Models;
using HRMS.API.Repositories;
using HRMS.API.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace HRMS.API.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;

        public AttendanceService(IAttendanceRepository attendanceRepository, IMapper mapper, ApplicationDbContext context)
        {
            _attendanceRepository = attendanceRepository;
            _mapper = mapper;
            _context = context;
        }

        public async Task<List<AttendanceDto>> GetAllAttendanceAsync()
        {
            var attendance = await _context.Attendances
                .Include(a => a.Employee)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            return _mapper.Map<List<AttendanceDto>>(attendance);
        }

        public async Task<List<AttendanceDto>> GetAttendanceByEmployeeAsync(int employeeId)
        {
            var attendance = await _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.EmployeeId == employeeId)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            return _mapper.Map<List<AttendanceDto>>(attendance);
        }

        public async Task<List<AttendanceDto>> GetAttendanceByDateAsync(DateTime date)
        {
            var attendance = await _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.Date.Date == date.Date)
                .OrderBy(a => a.Employee.FirstName)
                .ToListAsync();

            return _mapper.Map<List<AttendanceDto>>(attendance);
        }

        public async Task<List<AttendanceDto>> GetAttendanceByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var attendance = await _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.Date.Date >= startDate.Date && a.Date.Date <= endDate.Date)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            return _mapper.Map<List<AttendanceDto>>(attendance);
        }

        public async Task<AttendanceDto?> GetAttendanceByIdAsync(int id)
        {
            var attendance = await _context.Attendances
                .Include(a => a.Employee)
                .FirstOrDefaultAsync(a => a.Id == id);

            return _mapper.Map<AttendanceDto>(attendance);
        }

        public async Task<AttendanceDto> ClockInAsync(int employeeId, ClockInDto clockInDto)
        {
            var today = DateTime.Today;
            var existingAttendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date.Date == today);

            if (existingAttendance != null)
            {
                throw new Exception("Already clocked in today");
            }

            var attendance = new Attendance
            {
                EmployeeId = employeeId,
                ClockInTime = DateTime.Now,
                Date = today,
                Notes = clockInDto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            var createdAttendance = await _attendanceRepository.AddAsync(attendance);
            await _context.SaveChangesAsync();

            return await GetAttendanceByIdAsync(createdAttendance.Id);
        }

        public async Task<AttendanceDto> ClockOutAsync(int employeeId, ClockOutDto clockOutDto)
        {
            var today = DateTime.Today;
            var attendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date.Date == today);

            if (attendance == null)
            {
                throw new Exception("No clock-in record found for today");
            }

            if (attendance.ClockOutTime.HasValue)
            {
                throw new Exception("Already clocked out today");
            }

            attendance.ClockOutTime = DateTime.Now;
            attendance.TotalHours = attendance.ClockOutTime.Value - attendance.ClockInTime;
            attendance.Notes = clockOutDto.Notes;
            attendance.UpdatedAt = DateTime.UtcNow;

            var updatedAttendance = await _attendanceRepository.UpdateAsync(attendance);
            await _context.SaveChangesAsync();

            return await GetAttendanceByIdAsync(updatedAttendance.Id);
        }

        public async Task<List<AttendanceReportDto>> GetAttendanceReportAsync(DateTime startDate, DateTime endDate, int? employeeId = null)
        {
            var query = _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.Date.Date >= startDate.Date && a.Date.Date <= endDate.Date);

            if (employeeId.HasValue)
            {
                query = query.Where(a => a.EmployeeId == employeeId.Value);
            }

            var attendance = await query.OrderBy(a => a.Date).ToListAsync();

            var report = attendance.Select(a => new AttendanceReportDto
            {
                EmployeeId = a.EmployeeId,
                EmployeeName = a.Employee.FullName,
                Date = a.Date,
                ClockInTime = a.ClockInTime,
                ClockOutTime = a.ClockOutTime,
                TotalHours = a.TotalHours,
                IsPresent = a.ClockInTime != default,
                IsLate = a.ClockInTime.TimeOfDay > TimeSpan.FromHours(9), // 9 AM
                IsEarlyDeparture = a.ClockOutTime.HasValue && a.ClockOutTime.Value.TimeOfDay < TimeSpan.FromHours(17) // 5 PM
            }).ToList();

            return report;
        }

        public async Task<List<AttendanceSummaryDto>> GetAttendanceSummaryAsync(DateTime startDate, DateTime endDate)
        {
            var employees = await _context.Employees.ToListAsync();
            var summaries = new List<AttendanceSummaryDto>();

            foreach (var employee in employees)
            {
                var attendance = await _context.Attendances
                    .Where(a => a.EmployeeId == employee.Id && a.Date.Date >= startDate.Date && a.Date.Date <= endDate.Date)
                    .ToListAsync();

                var totalDays = (endDate - startDate).Days + 1;
                var presentDays = attendance.Count(a => a.ClockInTime != default);
                var absentDays = totalDays - presentDays;
                var lateDays = attendance.Count(a => a.ClockInTime.TimeOfDay > TimeSpan.FromHours(9));
                var totalWorkHours = TimeSpan.FromTicks(attendance.Where(a => a.TotalHours.HasValue).Sum(a => a.TotalHours.Value.Ticks));
                var averageWorkHours = attendance.Any() ? TimeSpan.FromTicks(totalWorkHours.Ticks / attendance.Count) : TimeSpan.Zero;

                summaries.Add(new AttendanceSummaryDto
                {
                    EmployeeId = employee.Id,
                    EmployeeName = employee.FullName,
                    TotalDays = totalDays,
                    PresentDays = presentDays,
                    AbsentDays = absentDays,
                    LateDays = lateDays,
                    TotalWorkHours = totalWorkHours,
                    AverageWorkHours = averageWorkHours
                });
            }

            return summaries;
        }

        public async Task<AttendanceSummaryDto> GetEmployeeAttendanceSummaryAsync(int employeeId, DateTime startDate, DateTime endDate)
        {
            var employee = await _context.Employees.FindAsync(employeeId);
            if (employee == null)
            {
                throw new Exception("Employee not found");
            }

            var attendance = await _context.Attendances
                .Where(a => a.EmployeeId == employeeId && a.Date.Date >= startDate.Date && a.Date.Date <= endDate.Date)
                .ToListAsync();

            var totalDays = (endDate - startDate).Days + 1;
            var presentDays = attendance.Count(a => a.ClockInTime != default);
            var absentDays = totalDays - presentDays;
            var lateDays = attendance.Count(a => a.ClockInTime.TimeOfDay > TimeSpan.FromHours(9));
            var totalWorkHours = TimeSpan.FromTicks(attendance.Where(a => a.TotalHours.HasValue).Sum(a => a.TotalHours.Value.Ticks));
            var averageWorkHours = attendance.Any() ? TimeSpan.FromTicks(totalWorkHours.Ticks / attendance.Count) : TimeSpan.Zero;

            return new AttendanceSummaryDto
            {
                EmployeeId = employee.Id,
                EmployeeName = employee.FullName,
                TotalDays = totalDays,
                PresentDays = presentDays,
                AbsentDays = absentDays,
                LateDays = lateDays,
                TotalWorkHours = totalWorkHours,
                AverageWorkHours = averageWorkHours
            };
        }
    }
} 