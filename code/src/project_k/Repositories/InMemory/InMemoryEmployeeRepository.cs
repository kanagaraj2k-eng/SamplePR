using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using project_k.Models.DTOs;
using project_k.Repositories.Interfaces;

namespace project_k.Repositories.InMemory
{
    public class InMemoryEmployeeRepository : IEmployeeRepository
    {
        private readonly List<EmployeeDTO> _employees;
        private int _nextId = 1;

        public InMemoryEmployeeRepository()
        {
            _employees = new List<EmployeeDTO>
            {
                new EmployeeDTO
                {
                    EmployeeId = _nextId++,
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@example.com",
                    PhoneNumber = "1234567890",
                    Department = "IT",
                    Position = "Software Engineer",
                    HireDate = DateTime.Now.AddYears(-2),
                    Salary = 75000
                },
                new EmployeeDTO
                {
                    EmployeeId = _nextId++,
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane.smith@example.com",
                    PhoneNumber = "0987654321",
                    Department = "HR",
                    Position = "HR Manager",
                    HireDate = DateTime.Now.AddYears(-3),
                    Salary = 65000
                }
            };
        }

        public Task<IEnumerable<EmployeeDTO>> GetAllEmployeesAsync()
        {
            return Task.FromResult<IEnumerable<EmployeeDTO>>(_employees);
        }

        public Task<EmployeeDTO> GetEmployeeByIdAsync(int employeeId)
        {
            var employee = _employees.FirstOrDefault(e => e.EmployeeId == employeeId);
            return Task.FromResult(employee);
        }

        public Task<EmployeeDTO> CreateEmployeeAsync(EmployeeDTO employee)
        {
            employee.EmployeeId = _nextId++;
            employee.HireDate = employee.HireDate ?? DateTime.Now;
            _employees.Add(employee);
            return Task.FromResult(employee);
        }

        public Task<EmployeeDTO> UpdateEmployeeAsync(int employeeId, EmployeeDTO employee)
        {
            var existingEmployee = _employees.FirstOrDefault(e => e.EmployeeId == employeeId);
            if (existingEmployee == null)
                return Task.FromResult<EmployeeDTO>(null);

            existingEmployee.FirstName = employee.FirstName;
            existingEmployee.LastName = employee.LastName;
            existingEmployee.Email = employee.Email;
            existingEmployee.PhoneNumber = employee.PhoneNumber;
            existingEmployee.Department = employee.Department;
            existingEmployee.Position = employee.Position;
            existingEmployee.Salary = employee.Salary;

            return Task.FromResult(existingEmployee);
        }

        public Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            var employee = _employees.FirstOrDefault(e => e.EmployeeId == employeeId);
            if (employee == null)
                return Task.FromResult(false);

            _employees.Remove(employee);
            return Task.FromResult(true);
        }
    }
}