using HRMS.API.DTOs;

namespace HRMS.API.Services
{
    public interface ILeaveService
    {
        Task<List<LeaveDto>> GetAllLeavesAsync();
        Task<List<LeaveDto>> GetLeavesByEmployeeAsync(int employeeId);
        Task<List<LeaveDto>> GetPendingLeavesAsync();
        Task<LeaveDto?> GetLeaveByIdAsync(int id);
        Task<LeaveDto> CreateLeaveAsync(int employeeId, CreateLeaveDto createLeaveDto);
        Task<LeaveDto> UpdateLeaveStatusAsync(int id, UpdateLeaveStatusDto updateLeaveStatusDto, string approvedBy);
        Task<bool> DeleteLeaveAsync(int id);
        Task<List<LeaveTypeDto>> GetAllLeaveTypesAsync();
        Task<LeaveTypeDto?> GetLeaveTypeByIdAsync(int id);
        Task<List<LeaveBalanceDto>> GetLeaveBalanceAsync(int employeeId);
        Task<LeaveBalanceDto> GetLeaveBalanceByTypeAsync(int employeeId, int leaveTypeId);
    }
} 