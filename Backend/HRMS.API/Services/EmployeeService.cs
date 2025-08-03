using HRMS.API.DTOs;
using HRMS.API.Models;
using HRMS.API.Repositories;
using HRMS.API.Data;
using Microsoft.AspNetCore.Identity;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace HRMS.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;

        public EmployeeService(
            IEmployeeRepository employeeRepository,
            UserManager<ApplicationUser> userManager,
            IMapper mapper,
            ApplicationDbContext context)
        {
            _employeeRepository = employeeRepository;
            _userManager = userManager;
            _mapper = mapper;
            _context = context;
        }

        public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
        {
            var employees = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.User)
                .Where(e => e.IsActive)
                .ToListAsync();

            return _mapper.Map<List<EmployeeDto>>(employees);
        }

        public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == id && e.IsActive);

            return _mapper.Map<EmployeeDto>(employee);
        }

        public async Task<EmployeeDto?> GetEmployeeByUserIdAsync(string userId)
        {
            var employee = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.UserId == userId && e.IsActive);

            return _mapper.Map<EmployeeDto>(employee);
        }

        public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto createEmployeeDto)
        {
            // Create user account
            var user = new ApplicationUser
            {
                UserName = createEmployeeDto.Email,
                Email = createEmployeeDto.Email,
                FirstName = createEmployeeDto.FirstName,
                LastName = createEmployeeDto.LastName,
                EmailConfirmed = true,
                IsActive = true
            };

            var userResult = await _userManager.CreateAsync(user, createEmployeeDto.Password);
            if (!userResult.Succeeded)
            {
                throw new Exception($"Failed to create user: {string.Join(", ", userResult.Errors.Select(e => e.Description))}");
            }

            // Add Employee role
            await _userManager.AddToRoleAsync(user, "Employee");

            // Create employee record
            var employee = _mapper.Map<Employee>(createEmployeeDto);
            employee.UserId = user.Id;
            employee.CreatedAt = DateTime.UtcNow;
            employee.IsActive = true;

            var createdEmployee = await _employeeRepository.AddAsync(employee);
            await _context.SaveChangesAsync();

            return await GetEmployeeByIdAsync(createdEmployee.Id);
        }

        public async Task<EmployeeDto> UpdateEmployeeAsync(int id, UpdateEmployeeDto updateEmployeeDto)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                throw new Exception("Employee not found");
            }

            _mapper.Map(updateEmployeeDto, employee);
            employee.UpdatedAt = DateTime.UtcNow;

            var updatedEmployee = await _employeeRepository.UpdateAsync(employee);
            await _context.SaveChangesAsync();

            return await GetEmployeeByIdAsync(updatedEmployee.Id);
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return false;
            }

            employee.IsActive = false;
            employee.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<DepartmentDto>> GetAllDepartmentsAsync()
        {
            var departments = await _context.Departments
                .Include(d => d.Employees)
                .Where(d => d.IsActive)
                .ToListAsync();

            return _mapper.Map<List<DepartmentDto>>(departments);
        }

        public async Task<DepartmentDto?> GetDepartmentByIdAsync(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.Id == id && d.IsActive);

            return _mapper.Map<DepartmentDto>(department);
        }

        public async Task<List<DocumentDto>> GetEmployeeDocumentsAsync(int employeeId)
        {
            var documents = await _context.Documents
                .Where(d => d.EmployeeId == employeeId && d.IsActive)
                .ToListAsync();

            return _mapper.Map<List<DocumentDto>>(documents);
        }

        public async Task<DocumentDto> UploadDocumentAsync(int employeeId, IFormFile file, string description)
        {
            // Create uploads directory if it doesn't exist
            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
            if (!Directory.Exists(uploadsDir))
            {
                Directory.CreateDirectory(uploadsDir);
            }

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var document = new Document
            {
                EmployeeId = employeeId,
                FileName = file.FileName,
                FilePath = filePath,
                FileType = file.ContentType,
                FileSize = file.Length,
                Description = description,
                UploadedAt = DateTime.UtcNow,
                UploadedBy = "System", // In real app, get from current user
                IsActive = true
            };

            var createdDocument = await _employeeRepository.AddDocumentAsync(document);
            await _context.SaveChangesAsync();

            return _mapper.Map<DocumentDto>(createdDocument);
        }

        public async Task<bool> DeleteDocumentAsync(int documentId)
        {
            var document = await _context.Documents.FindAsync(documentId);
            if (document == null)
            {
                return false;
            }

            // Delete physical file
            if (File.Exists(document.FilePath))
            {
                File.Delete(document.FilePath);
            }

            document.IsActive = false;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<byte[]> DownloadDocumentAsync(int documentId)
        {
            var document = await _context.Documents.FindAsync(documentId);
            if (document == null || !File.Exists(document.FilePath))
            {
                throw new Exception("Document not found");
            }

            return await File.ReadAllBytesAsync(document.FilePath);
        }

        public async Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto createDepartmentDto)
        {
            var department = new Department();
            department.Name = createDepartmentDto.Name;
            department.CreatedAt = DateTime.Now;
            department.IsActive = true;
            department.Description = createDepartmentDto.Description;

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
            return _mapper.Map<DepartmentDto>(department); 
        }
    
       public async Task<bool> DeleteDepartmentByIdAsync(int id)
        {

            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return false;
            }
            else
            {
                _context.Departments.Remove(department);

                await _context.SaveChangesAsync();

                return true;
            }


        }
    }
} 