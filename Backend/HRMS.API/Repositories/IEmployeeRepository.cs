using HRMS.API.DTOs;
using HRMS.API.Models;

namespace HRMS.API.Repositories
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee?> GetByUserIdAsync(string userId);
        Task<Employee> AddAsync(Employee employee);
        Task<Employee> UpdateAsync(Employee employee);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Department>> GetAllDepartmentsAsync();
        Task<Department?> GetDepartmentByIdAsync(int id);
        Task<IEnumerable<Document>> GetEmployeeDocumentsAsync(int employeeId);
        Task<Document> AddDocumentAsync(Document document);
        Task<bool> DeleteDocumentAsync(int documentId);
        Task<Document?> GetDocumentByIdAsync(int documentId);
        //Task<Department> AddDepartment(CreateDepartmentDto department);
        //async Task<Department> AddDepartment(Department department)


    }
} 