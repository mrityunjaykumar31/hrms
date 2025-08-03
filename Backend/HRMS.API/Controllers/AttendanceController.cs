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
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;
        private readonly IEmployeeService _employeeService;

        public AttendanceController(IAttendanceService attendanceService, IEmployeeService employeeService)
        {
            _attendanceService = attendanceService;
            _employeeService = employeeService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<List<AttendanceDto>>> GetAllAttendance()
        {
            try
            {
                var attendance = await _attendanceService.GetAllAttendanceAsync();
                return Ok(attendance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching attendance: " + ex.Message });
            }
        }

        [HttpGet("my")]
        public async Task<ActionResult<List<AttendanceDto>>> GetMyAttendance()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var employee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                if (employee == null)
                {
                    return NotFound();
                }

                var attendance = await _attendanceService.GetAttendanceByEmployeeAsync(employee.Id);
                return Ok(attendance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching attendance: " + ex.Message });
            }
        }

        [HttpGet("employee/{employeeId}")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<List<AttendanceDto>>> GetEmployeeAttendance(int employeeId)
        {
            try
            {
                var attendance = await _attendanceService.GetAttendanceByEmployeeAsync(employeeId);
                return Ok(attendance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching attendance: " + ex.Message });
            }
        }

        [HttpGet("date/{date:datetime}")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<List<AttendanceDto>>> GetAttendanceByDate(DateTime date)
        {
            try
            {
                var attendance = await _attendanceService.GetAttendanceByDateAsync(date);
                return Ok(attendance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching attendance: " + ex.Message });
            }
        }

        [HttpGet("range")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<List<AttendanceDto>>> GetAttendanceByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var attendance = await _attendanceService.GetAttendanceByDateRangeAsync(startDate, endDate);
                return Ok(attendance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching attendance: " + ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AttendanceDto>> GetAttendance(int id)
        {
            try
            {
                var attendance = await _attendanceService.GetAttendanceByIdAsync(id);
                if (attendance == null)
                {
                    return NotFound();
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

                // Employees can only view their own attendance, Admin/HR can view all
                if (!userRoles.Contains("Admin") && !userRoles.Contains("HR"))
                {
                    var currentEmployee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                    if (currentEmployee?.Id != attendance.EmployeeId)
                    {
                        return Forbid();
                    }
                }

                return Ok(attendance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching attendance: " + ex.Message });
            }
        }

        [HttpPost("clockin")]
        public async Task<ActionResult<AttendanceDto>> ClockIn(ClockInDto clockInDto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var employee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                if (employee == null)
                {
                    return NotFound();
                }

                var attendance = await _attendanceService.ClockInAsync(employee.Id, clockInDto);
                return CreatedAtAction(nameof(GetAttendance), new { id = attendance.Id }, attendance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while clocking in: " + ex.Message });
            }
        }

        [HttpPost("clockout")]
        public async Task<ActionResult<AttendanceDto>> ClockOut(ClockOutDto clockOutDto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var employee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                if (employee == null)
                {
                    return NotFound();
                }

                var attendance = await _attendanceService.ClockOutAsync(employee.Id, clockOutDto);
                return Ok(attendance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while clocking out: " + ex.Message });
            }
        }

        [HttpGet("report")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<List<AttendanceReportDto>>> GetAttendanceReport([FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] int? employeeId = null)
        {
            try
            {
                var report = await _attendanceService.GetAttendanceReportAsync(startDate, endDate, employeeId);
                return Ok(report);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while generating attendance report: " + ex.Message });
            }
        }

        [HttpGet("summary")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<List<AttendanceSummaryDto>>> GetAttendanceSummary([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var summary = await _attendanceService.GetAttendanceSummaryAsync(startDate, endDate);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while generating attendance summary: " + ex.Message });
            }
        }

        [HttpGet("my/summary")]
        public async Task<ActionResult<AttendanceSummaryDto>> GetMyAttendanceSummary([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var employee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                if (employee == null)
                {
                    return NotFound();
                }

                var summary = await _attendanceService.GetEmployeeAttendanceSummaryAsync(employee.Id, startDate, endDate);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while generating attendance summary: " + ex.Message });
            }
        }
    }
} 