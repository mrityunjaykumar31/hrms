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
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollService _payrollService;
        private readonly IEmployeeService _employeeService;

        public PayrollController(IPayrollService payrollService, IEmployeeService employeeService)
        {
            _payrollService = payrollService;
            _employeeService = employeeService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<List<PayrollDto>>> GetAllPayrolls()
        {
            try
            {
                var payrolls = await _payrollService.GetAllPayrollsAsync();
                return Ok(payrolls);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching payrolls: " + ex.Message });
            }
        }

        [HttpGet("my")]
        public async Task<ActionResult<List<PayrollDto>>> GetMyPayrolls()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var employee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                if (employee == null)
                {
                    return NotFound();
                }

                var payrolls = await _payrollService.GetPayrollsByEmployeeAsync(employee.Id);
                return Ok(payrolls);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching payrolls: " + ex.Message });
            }
        }

        [HttpGet("employee/{employeeId}")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<List<PayrollDto>>> GetEmployeePayrolls(int employeeId)
        {
            try
            {
                var payrolls = await _payrollService.GetPayrollsByEmployeeAsync(employeeId);
                return Ok(payrolls);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching payrolls: " + ex.Message });
            }
        }

        [HttpGet("period/{payPeriod:datetime}")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<List<PayrollDto>>> GetPayrollsByPeriod(DateTime payPeriod)
        {
            try
            {
                var payrolls = await _payrollService.GetPayrollsByPeriodAsync(payPeriod);
                return Ok(payrolls);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching payrolls: " + ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PayrollDto>> GetPayroll(int id)
        {
            try
            {
                var payroll = await _payrollService.GetPayrollByIdAsync(id);
                if (payroll == null)
                {
                    return NotFound();
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

                // Employees can only view their own payrolls, Admin/HR can view all
                if (!userRoles.Contains("Admin") && !userRoles.Contains("HR"))
                {
                    var currentEmployee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                    if (currentEmployee?.Id != payroll.EmployeeId)
                    {
                        return Forbid();
                    }
                }

                return Ok(payroll);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching payroll: " + ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<PayrollDto>> CreatePayroll(CreatePayrollDto createPayrollDto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var payroll = await _payrollService.CreatePayrollAsync(createPayrollDto, userId!);
                return CreatedAtAction(nameof(GetPayroll), new { id = payroll.Id }, payroll);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while creating payroll: " + ex.Message });
            }
        }

        [HttpPost("generate")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<PayrollDto>>> GeneratePayroll(GeneratePayrollDto generatePayrollDto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var payrolls = await _payrollService.GeneratePayrollAsync(generatePayrollDto, userId!);
                return Ok(payrolls);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while generating payroll: " + ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<PayrollDto>> UpdatePayroll(int id, CreatePayrollDto updatePayrollDto)
        {
            try
            {
                var payroll = await _payrollService.UpdatePayrollAsync(id, updatePayrollDto);
                return Ok(payroll);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while updating payroll: " + ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeletePayroll(int id)
        {
            try
            {
                var result = await _payrollService.DeletePayrollAsync(id);
                if (result)
                {
                    return NoContent();
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while deleting payroll: " + ex.Message });
            }
        }

        [HttpGet("summary/{payPeriod:datetime}")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<PayrollSummaryDto>> GetPayrollSummary(DateTime payPeriod)
        {
            try
            {
                var summary = await _payrollService.GetPayrollSummaryAsync(payPeriod);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while generating payroll summary: " + ex.Message });
            }
        }

        [HttpGet("{id}/payslip")]
        public async Task<ActionResult<PayslipDto>> GetPayslip(int id)
        {
            try
            {
                var payroll = await _payrollService.GetPayrollByIdAsync(id);
                if (payroll == null)
                {
                    return NotFound();
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

                // Employees can only view their own payslips, Admin/HR can view all
                if (!userRoles.Contains("Admin") && !userRoles.Contains("HR"))
                {
                    var currentEmployee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                    if (currentEmployee?.Id != payroll.EmployeeId)
                    {
                        return Forbid();
                    }
                }

                var payslip = await _payrollService.GetPayslipAsync(id);
                return Ok(payslip);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching payslip: " + ex.Message });
            }
        }

        [HttpGet("{id}/payslip/pdf")]
        public async Task<ActionResult> DownloadPayslipPdf(int id)
        {
            try
            {
                var payroll = await _payrollService.GetPayrollByIdAsync(id);
                if (payroll == null)
                {
                    return NotFound();
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

                // Employees can only download their own payslips, Admin/HR can download all
                if (!userRoles.Contains("Admin") && !userRoles.Contains("HR"))
                {
                    var currentEmployee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                    if (currentEmployee?.Id != payroll.EmployeeId)
                    {
                        return Forbid();
                    }
                }

                var pdfBytes = await _payrollService.GeneratePayslipPdfAsync(id);
                return File(pdfBytes, "application/pdf", $"payslip_{payroll.EmployeeName}_{payroll.PayPeriod:yyyyMM}.pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while generating payslip PDF: " + ex.Message });
            }
        }

        [HttpPut("{id}/mark-paid")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult> MarkPayrollAsPaid(int id)
        {
            try
            {
                var result = await _payrollService.MarkPayrollAsPaidAsync(id);
                if (result)
                {
                    return Ok(new { Message = "Payroll marked as paid successfully" });
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while marking payroll as paid: " + ex.Message });
            }
        }

        [HttpGet("{id}/components")]
        public async Task<ActionResult<List<SalaryComponentDto>>> GetSalaryComponents(int id)
        {
            try
            {
                var payroll = await _payrollService.GetPayrollByIdAsync(id);
                if (payroll == null)
                {
                    return NotFound();
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

                // Employees can only view their own salary components, Admin/HR can view all
                if (!userRoles.Contains("Admin") && !userRoles.Contains("HR"))
                {
                    var currentEmployee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                    if (currentEmployee?.Id != payroll.EmployeeId)
                    {
                        return Forbid();
                    }
                }

                var components = await _payrollService.GetSalaryComponentsAsync(id);
                return Ok(components);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching salary components: " + ex.Message });
            }
        }
    }
} 