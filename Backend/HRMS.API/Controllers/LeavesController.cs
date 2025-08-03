using Microsoft.AspNetCore.Mvc;
using HRMS.API.Services;
using HRMS.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace HRMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LeavesController : ControllerBase
    {
        private readonly ILeaveService _leaveService;
        private readonly IEmployeeService _employeeService;

        public LeavesController(ILeaveService leaveService, IEmployeeService employeeService)
        {
            _leaveService = leaveService;
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<LeaveDto>>> GetAllLeaves()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

                List<LeaveDto> leaves;
                if (userRoles.Contains("Admin") || userRoles.Contains("HR"))
                {
                    leaves = await _leaveService.GetAllLeavesAsync();
                }
                else
                {
                    var employee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                    if (employee == null)
                    {
                        return NotFound();
                    }
                    leaves = await _leaveService.GetLeavesByEmployeeAsync(employee.Id);
                }

                return Ok(leaves);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching leaves: " + ex.Message });
            }
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<List<LeaveDto>>> GetPendingLeaves()
        {
            try
            {
                var leaves = await _leaveService.GetPendingLeavesAsync();
                return Ok(leaves);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching pending leaves: " + ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LeaveDto>> GetLeave(int id)
        {
            try
            {
                var leave = await _leaveService.GetLeaveByIdAsync(id);
                if (leave == null)
                {
                    return NotFound();
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

                // Employees can only view their own leaves, Admin/HR can view all
                if (!userRoles.Contains("Admin") && !userRoles.Contains("HR"))
                {
                    var currentEmployee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                    if (currentEmployee?.Id != leave.EmployeeId)
                    {
                        return Forbid();
                    }
                }

                return Ok(leave);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching leave: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<LeaveDto>> CreateLeave(CreateLeaveDto createLeaveDto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var employee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                if (employee == null)
                {
                    return NotFound();
                }

                var leave = await _leaveService.CreateLeaveAsync(employee.Id, createLeaveDto);
                return CreatedAtAction(nameof(GetLeave), new { id = leave.Id }, leave);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while creating leave: " + ex.Message });
            }
        }

        [HttpPut("{id}/approve")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<LeaveDto>> UpdateLeaveStatus(int id, UpdateLeaveStatusDto updateLeaveStatusDto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var leave = await _leaveService.UpdateLeaveStatusAsync(id, updateLeaveStatusDto, userId!);
                return Ok(leave);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while updating leave status: " + ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteLeave(int id)
        {
            try
            {
                var result = await _leaveService.DeleteLeaveAsync(id);
                if (result)
                {
                    return NoContent();
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while deleting leave: " + ex.Message });
            }
        }

        [HttpGet("types")]
        public async Task<ActionResult<List<LeaveTypeDto>>> GetAllLeaveTypes()
        {
            try
            {
                var leaveTypes = await _leaveService.GetAllLeaveTypesAsync();
                return Ok(leaveTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching leave types: " + ex.Message });
            }
        }

        [HttpGet("types/{id}")]
        public async Task<ActionResult<LeaveTypeDto>> GetLeaveType(int id)
        {
            try
            {
                var leaveType = await _leaveService.GetLeaveTypeByIdAsync(id);
                if (leaveType == null)
                {
                    return NotFound();
                }
                return Ok(leaveType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching leave type: " + ex.Message });
            }
        }

        [HttpGet("balance")]
        public async Task<ActionResult<List<LeaveBalanceDto>>> GetLeaveBalance()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var employee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                if (employee == null)
                {
                    return NotFound();
                }

                var leaveBalance = await _leaveService.GetLeaveBalanceAsync(employee.Id);
                return Ok(leaveBalance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching leave balance: " + ex.Message });
            }
        }

        [HttpGet("balance/{leaveTypeId}")]
        public async Task<ActionResult<LeaveBalanceDto>> GetLeaveBalanceByType(int leaveTypeId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var employee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                if (employee == null)
                {
                    return NotFound();
                }

                var leaveBalance = await _leaveService.GetLeaveBalanceByTypeAsync(employee.Id, leaveTypeId);
                return Ok(leaveBalance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching leave balance: " + ex.Message });
            }
        }
    }
} 