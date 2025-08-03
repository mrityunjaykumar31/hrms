using HRMS.API.DTOs;
using HRMS.API.Models;
using HRMS.API.Repositories;
using HRMS.API.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace HRMS.API.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly ILeaveRepository _leaveRepository;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;

        public LeaveService(ILeaveRepository leaveRepository, IMapper mapper, ApplicationDbContext context)
        {
            _leaveRepository = leaveRepository;
            _mapper = mapper;
            _context = context;
        }

        public async Task<List<LeaveDto>> GetAllLeavesAsync()
        {
            var leaves = await _context.Leaves
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<LeaveDto>>(leaves);
        }

        public async Task<List<LeaveDto>> GetLeavesByEmployeeAsync(int employeeId)
        {
            var leaves = await _context.Leaves
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .Where(l => l.EmployeeId == employeeId)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<LeaveDto>>(leaves);
        }

        public async Task<List<LeaveDto>> GetPendingLeavesAsync()
        {
            var leaves = await _context.Leaves
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .Where(l => l.Status == LeaveStatus.Pending)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<LeaveDto>>(leaves);
        }

        public async Task<LeaveDto?> GetLeaveByIdAsync(int id)
        {
            var leave = await _context.Leaves
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .FirstOrDefaultAsync(l => l.Id == id);

            return _mapper.Map<LeaveDto>(leave);
        }

        public async Task<LeaveDto> CreateLeaveAsync(int employeeId, CreateLeaveDto createLeaveDto)
        {
            var leave = _mapper.Map<Leave>(createLeaveDto);
            leave.EmployeeId = employeeId;
            leave.NumberOfDays = (int)(createLeaveDto.EndDate - createLeaveDto.StartDate).TotalDays + 1;
            leave.Status = LeaveStatus.Pending;
            leave.CreatedAt = DateTime.UtcNow;

            var createdLeave = await _leaveRepository.AddAsync(leave);
            await _context.SaveChangesAsync();

            return await GetLeaveByIdAsync(createdLeave.Id);
        }

        public async Task<LeaveDto> UpdateLeaveStatusAsync(int id, UpdateLeaveStatusDto updateLeaveStatusDto, string approvedBy)
        {
            var leave = await _context.Leaves.FindAsync(id);
            if (leave == null)
            {
                throw new Exception("Leave not found");
            }

            leave.Status = updateLeaveStatusDto.Status;
            leave.ApprovedBy = approvedBy;
            leave.ApprovedAt = DateTime.UtcNow;
            leave.RejectionReason = updateLeaveStatusDto.RejectionReason;
            leave.UpdatedAt = DateTime.UtcNow;

            var updatedLeave = await _leaveRepository.UpdateAsync(leave);
            await _context.SaveChangesAsync();

            return await GetLeaveByIdAsync(updatedLeave.Id);
        }

        public async Task<bool> DeleteLeaveAsync(int id)
        {
            var result = await _leaveRepository.DeleteAsync(id);
            await _context.SaveChangesAsync();
            return result;
        }

        public async Task<List<LeaveTypeDto>> GetAllLeaveTypesAsync()
        {
            var leaveTypes = await _context.LeaveTypes
                .Where(lt => lt.IsActive)
                .ToListAsync();

            return _mapper.Map<List<LeaveTypeDto>>(leaveTypes);
        }

        public async Task<LeaveTypeDto?> GetLeaveTypeByIdAsync(int id)
        {
            var leaveType = await _context.LeaveTypes
                .FirstOrDefaultAsync(lt => lt.Id == id && lt.IsActive);

            return _mapper.Map<LeaveTypeDto>(leaveType);
        }

        public async Task<List<LeaveBalanceDto>> GetLeaveBalanceAsync(int employeeId)
        {
            var leaveTypes = await _context.LeaveTypes.Where(lt => lt.IsActive).ToListAsync();
            var balances = new List<LeaveBalanceDto>();

            foreach (var leaveType in leaveTypes)
            {
                var usedDays = await _leaveRepository.GetUsedLeaveDaysAsync(employeeId, leaveType.Id, DateTime.Now.AddYears(-1), DateTime.Now);
                var balance = new LeaveBalanceDto
                {
                    EmployeeId = employeeId,
                    LeaveTypeId = leaveType.Id,
                    LeaveTypeName = leaveType.Name,
                    TotalDays = leaveType.DefaultDays,
                    UsedDays = usedDays,
                    RemainingDays = leaveType.DefaultDays - usedDays
                };
                balances.Add(balance);
            }

            return balances;
        }

        public async Task<LeaveBalanceDto> GetLeaveBalanceByTypeAsync(int employeeId, int leaveTypeId)
        {
            var leaveType = await _context.LeaveTypes.FindAsync(leaveTypeId);
            if (leaveType == null)
            {
                throw new Exception("Leave type not found");
            }

            var usedDays = await _leaveRepository.GetUsedLeaveDaysAsync(employeeId, leaveTypeId, DateTime.Now.AddYears(-1), DateTime.Now);
            
            return new LeaveBalanceDto
            {
                EmployeeId = employeeId,
                LeaveTypeId = leaveTypeId,
                LeaveTypeName = leaveType.Name,
                TotalDays = leaveType.DefaultDays,
                UsedDays = usedDays,
                RemainingDays = leaveType.DefaultDays - usedDays
            };
        }
    }
} 