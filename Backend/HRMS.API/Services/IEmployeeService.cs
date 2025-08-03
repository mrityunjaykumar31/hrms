using HRMS.API.DTOs;

namespace HRMS.API.Services
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetAllEmployeesAsync();
        Task<EmployeeDto?> GetEmployeeByIdAsync(int id);
        Task<EmployeeDto?> GetEmployeeByUserIdAsync(string userId);
        Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto createEmployeeDto);
        Task<EmployeeDto> UpdateEmployeeAsync(int id, UpdateEmployeeDto updateEmployeeDto);
        Task<bool> DeleteEmployeeAsync(int id);
        Task<List<DepartmentDto>> GetAllDepartmentsAsync();
        Task<DepartmentDto?> GetDepartmentByIdAsync(int id);
        Task<List<DocumentDto>> GetEmployeeDocumentsAsync(int employeeId);
        Task<DocumentDto> UploadDocumentAsync(int employeeId, IFormFile file, string description);
        Task<bool> DeleteDocumentAsync(int documentId);
        Task<byte[]> DownloadDocumentAsync(int documentId);
        Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto createDepartmentDto);
        Task<bool> DeleteDepartmentByIdAsync(int departmentId);
       

    }
} 