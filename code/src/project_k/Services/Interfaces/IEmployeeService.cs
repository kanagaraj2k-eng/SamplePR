using System.Collections.Generic;
using System.Threading.Tasks;
using project_k.Models.DTOs;

namespace project_k.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDTO>> GetAllEmployeesAsync();
        Task<EmployeeDTO> GetEmployeeByIdAsync(int employeeId);
        Task<EmployeeDTO> CreateEmployeeAsync(EmployeeDTO employee);
        Task<EmployeeDTO> UpdateEmployeeAsync(int employeeId, EmployeeDTO employee);
        Task<bool> DeleteEmployeeAsync(int employeeId);
    }
}