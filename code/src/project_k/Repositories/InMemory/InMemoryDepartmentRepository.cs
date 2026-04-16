using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using project_k.Models.DTOs;
using project_k.Repositories.Interfaces;

namespace project_k.Repositories.InMemory
{
    public class InMemoryDepartmentRepository : IDepartmentRepository
    {
        private readonly List<DepartmentDTO> _departments;
        private int _nextId = 1;

        public InMemoryDepartmentRepository()
        {
            _departments = new List<DepartmentDTO>
            {
                new DepartmentDTO
                {
                    DepartmentId = _nextId++,
                    DepartmentName = "Information Technology",
                    Description = "Handles all IT operations and software development",
                    ManagerName = "John Smith",
                    EmployeeCount = 25
                },
                new DepartmentDTO
                {
                    DepartmentId = _nextId++,
                    DepartmentName = "Human Resources",
                    Description = "Manages employee relations and recruitment",
                    ManagerName = "Jane Doe",
                    EmployeeCount = 10
                },
                new DepartmentDTO
                {
                    DepartmentId = _nextId++,
                    DepartmentName = "Finance",
                    Description = "Handles financial operations and accounting",
                    ManagerName = "Robert Johnson",
                    EmployeeCount = 15
                }
            };
        }

        public Task<IEnumerable<DepartmentDTO>> GetAllDepartmentsAsync()
        {
            return Task.FromResult<IEnumerable<DepartmentDTO>>(_departments);
        }

        public Task<DepartmentDTO> GetDepartmentByIdAsync(int departmentId)
        {
            var department = _departments.FirstOrDefault(d => d.DepartmentId == departmentId);
            return Task.FromResult(department);
        }

        public Task<DepartmentDTO> CreateDepartmentAsync(DepartmentDTO department)
        {
            department.DepartmentId = _nextId++;
            department.EmployeeCount = department.EmployeeCount ?? 0;
            _departments.Add(department);
            return Task.FromResult(department);
        }

        public Task<DepartmentDTO> UpdateDepartmentAsync(int departmentId, DepartmentDTO department)
        {
            var existingDepartment = _departments.FirstOrDefault(d => d.DepartmentId == departmentId);
            if (existingDepartment == null)
                return Task.FromResult<DepartmentDTO>(null);

            existingDepartment.DepartmentName = department.DepartmentName;
            existingDepartment.Description = department.Description;
            existingDepartment.ManagerName = department.ManagerName;
            existingDepartment.EmployeeCount = department.EmployeeCount;

            return Task.FromResult(existingDepartment);
        }

        public Task<bool> DeleteDepartmentAsync(int departmentId)
        {
            var department = _departments.FirstOrDefault(d => d.DepartmentId == departmentId);
            if (department == null)
                return Task.FromResult(false);

            _departments.Remove(department);
            return Task.FromResult(true);
        }
    }
}