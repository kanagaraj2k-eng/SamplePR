using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using project_k.Models.DTOs;
using project_k.Repositories.Interfaces;
using project_k.Services.Interfaces;

namespace project_k.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));
        }

        public async Task<IEnumerable<EmployeeDTO>> GetAllEmployeesAsync()
        {
            return await _employeeRepository.GetAllEmployeesAsync();
        }

        public async Task<EmployeeDTO> GetEmployeeByIdAsync(int employeeId)
        {
            if (employeeId <= 0)
                throw new ArgumentException("Employee ID must be greater than zero", nameof(employeeId));

            return await _employeeRepository.GetEmployeeByIdAsync(employeeId);
        }

        public async Task<EmployeeDTO> CreateEmployeeAsync(EmployeeDTO employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            return await _employeeRepository.CreateEmployeeAsync(employee);
        }

        public async Task<EmployeeDTO> UpdateEmployeeAsync(int employeeId, EmployeeDTO employee)
        {
            if (employeeId <= 0)
                throw new ArgumentException("Employee ID must be greater than zero", nameof(employeeId));

            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            return await _employeeRepository.UpdateEmployeeAsync(employeeId, employee);
        }

        public async Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            if (employeeId <= 0)
                throw new ArgumentException("Employee ID must be greater than zero", nameof(employeeId));

            return await _employeeRepository.DeleteEmployeeAsync(employeeId);
        }
    }
}