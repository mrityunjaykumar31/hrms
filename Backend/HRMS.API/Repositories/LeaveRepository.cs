using HRMS.API.Models;
using HRMS.API.Data;
using Microsoft.EntityFrameworkCore;

namespace HRMS.API.Repositories
{
    public class LeaveRepository : ILeaveRepository
    {
        private readonly ApplicationDbContext _context;

        public LeaveRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Leave>> GetAllAsync()
        {
            return await _context.Leaves
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
        }

        public async Task<Leave?> GetByIdAsync(int id)
        {
            return await _context.Leaves
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<IEnumerable<Leave>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.Leaves
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .Where(l => l.EmployeeId == employeeId)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Leave>> GetPendingLeavesAsync()
        {
            return await _context.Leaves
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .Where(l => l.Status == LeaveStatus.Pending)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
        }

        public async Task<Leave> AddAsync(Leave leave)
        {
            _context.Leaves.Add(leave);
            await _context.SaveChangesAsync();
            return leave;
        }

        public async Task<Leave> UpdateAsync(Leave leave)
        {
            _context.Leaves.Update(leave);
            await _context.SaveChangesAsync();
            return leave;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var leave = await _context.Leaves.FindAsync(id);
            if (leave == null)
            {
                return false;
            }

            _context.Leaves.Remove(leave);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<LeaveType>> GetAllLeaveTypesAsync()
        {
            return await _context.LeaveTypes
                .Where(lt => lt.IsActive)
                .ToListAsync();
        }

        public async Task<LeaveType?> GetLeaveTypeByIdAsync(int id)
        {
            return await _context.LeaveTypes
                .FirstOrDefaultAsync(lt => lt.Id == id && lt.IsActive);
        }

        public async Task<int> GetUsedLeaveDaysAsync(int employeeId, int leaveTypeId, DateTime startDate, DateTime endDate)
        {
            return await _context.Leaves
                .Where(l => l.EmployeeId == employeeId && 
                           l.LeaveTypeId == leaveTypeId && 
                           l.Status == LeaveStatus.Approved &&
                           l.StartDate >= startDate && 
                           l.EndDate <= endDate)
                .SumAsync(l => l.NumberOfDays);
        }
    }
} 