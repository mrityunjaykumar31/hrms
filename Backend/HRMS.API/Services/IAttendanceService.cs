using HRMS.API.DTOs;

namespace HRMS.API.Services
{
    public interface IAttendanceService
    {
        Task<List<AttendanceDto>> GetAllAttendanceAsync();
        Task<List<AttendanceDto>> GetAttendanceByEmployeeAsync(int employeeId);
        Task<List<AttendanceDto>> GetAttendanceByDateAsync(DateTime date);
        Task<List<AttendanceDto>> GetAttendanceByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<AttendanceDto?> GetAttendanceByIdAsync(int id);
        Task<AttendanceDto> ClockInAsync(int employeeId, ClockInDto clockInDto);
        Task<AttendanceDto> ClockOutAsync(int employeeId, ClockOutDto clockOutDto);
        Task<List<AttendanceReportDto>> GetAttendanceReportAsync(DateTime startDate, DateTime endDate, int? employeeId = null);
        Task<List<AttendanceSummaryDto>> GetAttendanceSummaryAsync(DateTime startDate, DateTime endDate);
        Task<AttendanceSummaryDto> GetEmployeeAttendanceSummaryAsync(int employeeId, DateTime startDate, DateTime endDate);
    }
} 