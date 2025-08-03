using HRMS.API.Models;

namespace HRMS.API.Repositories
{
    public interface ILeaveRepository
    {
        Task<IEnumerable<Leave>> GetAllAsync();
        Task<Leave?> GetByIdAsync(int id);
        Task<IEnumerable<Leave>> GetByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<Leave>> GetPendingLeavesAsync();
        Task<Leave> AddAsync(Leave leave);
        Task<Leave> UpdateAsync(Leave leave);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<LeaveType>> GetAllLeaveTypesAsync();
        Task<LeaveType?> GetLeaveTypeByIdAsync(int id);
        Task<int> GetUsedLeaveDaysAsync(int employeeId, int leaveTypeId, DateTime startDate, DateTime endDate);
    }
} 