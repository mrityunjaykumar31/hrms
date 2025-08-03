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
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<List<EmployeeDto>>> GetAllEmployees()
        {
            try
            {
                var employees = await _employeeService.GetAllEmployeesAsync();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching employees: " + ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

                // Employees can only view their own data, Admin/HR can view all
                if (!userRoles.Contains("Admin") && !userRoles.Contains("HR"))
                {
                    var currentEmployee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                    if (currentEmployee?.Id != id)
                    {
                        return Forbid();
                    }
                }

                var employee = await _employeeService.GetEmployeeByIdAsync(id);
                if (employee == null)
                {
                    return NotFound();
                }

                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching employee: " + ex.Message });
            }
        }

        [HttpGet("me")]
        public async Task<ActionResult<EmployeeDto>> GetCurrentEmployee()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }

                var employee = await _employeeService.GetEmployeeByUserIdAsync(userId);
                if (employee == null)
                {
                    return NotFound();
                }

                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching employee data: " + ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<EmployeeDto>> CreateEmployee(CreateEmployeeDto createEmployeeDto)
        {
            try
            {
                var employee = await _employeeService.CreateEmployeeAsync(createEmployeeDto);
                return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while creating employee: " + ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<EmployeeDto>> UpdateEmployee(int id, UpdateEmployeeDto updateEmployeeDto)
        {
            try
            {
                var employee = await _employeeService.UpdateEmployeeAsync(id, updateEmployeeDto);
                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while updating employee: " + ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteEmployee(int id)
        {
            try
            {
                var result = await _employeeService.DeleteEmployeeAsync(id);
                if (result)
                {
                    return NoContent();
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while deleting employee: " + ex.Message });
            }
        }

        [HttpPost("department")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<DepartmentDto>> CreateDepartment(CreateDepartmentDto department)
        {

            try
            {
                var _department = await _employeeService.CreateDepartmentAsync(department);
                return  _department;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while creating employee: " + ex.Message });
            }
        }

        [HttpGet("departments")]
        public async Task<ActionResult<List<DepartmentDto>>> GetAllDepartments()
        {
            try
            {
                var departments = await _employeeService.GetAllDepartmentsAsync();
                return Ok(departments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching departments: " + ex.Message });
            }
        }

        [HttpGet("departments/{id}")]
        public async Task<ActionResult<DepartmentDto>> GetDepartment(int id)
        {
            try
            {
                var department = await _employeeService.GetDepartmentByIdAsync(id);
                if (department == null)
                {
                    return NotFound();
                }
                return Ok(department);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching department: " + ex.Message });
            }
        }

        [HttpDelete("departments/{departmentId}")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult> DeleteDepartment(int departmentId)
        {
            try
            {
                var result = await _employeeService.DeleteDepartmentByIdAsync(departmentId);
                if (result)
                {
                    return NoContent();
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while deleting department: " + ex.Message });
            }
        }

        [HttpGet("{employeeId}/documents")]
        public async Task<ActionResult<List<DocumentDto>>> GetEmployeeDocuments(int employeeId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

                // Employees can only view their own documents, Admin/HR can view all
                if (!userRoles.Contains("Admin") && !userRoles.Contains("HR"))
                {
                    var currentEmployee = await _employeeService.GetEmployeeByUserIdAsync(userId!);
                    if (currentEmployee?.Id != employeeId)
                    {
                        return Forbid();
                    }
                }

                var documents = await _employeeService.GetEmployeeDocumentsAsync(employeeId);
                return Ok(documents);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching documents: " + ex.Message });
            }
        }

        [HttpPost("{employeeId}/documents")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult<DocumentDto>> UploadDocument(int employeeId, IFormFile file, string description)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new { Message = "No file was uploaded" });
                }

                var document = await _employeeService.UploadDocumentAsync(employeeId, file, description);
                return CreatedAtAction(nameof(GetEmployeeDocuments), new { employeeId }, document);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while uploading document: " + ex.Message });
            }
        }

        [HttpDelete("documents/{documentId}")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<ActionResult> DeleteDocument(int documentId)
        {
            try
            {
                var result = await _employeeService.DeleteDocumentAsync(documentId);
                if (result)
                {
                    return NoContent();
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while deleting document: " + ex.Message });
            }
        }

        [HttpGet("documents/{documentId}/download")]
        public async Task<ActionResult> DownloadDocument(int documentId)
        {
            try
            {
                var fileBytes = await _employeeService.DownloadDocumentAsync(documentId);
                return File(fileBytes, "application/octet-stream", "document");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while downloading document: " + ex.Message });
            }
        }
    }
} 