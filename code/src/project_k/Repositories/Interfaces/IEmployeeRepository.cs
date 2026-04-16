using System.Collections.Generic;
using System.Threading.Tasks;
using project_k.Models.DTOs;

namespace project_k.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<EmployeeDTO>> GetAllEmployeesAsync();
        Task<EmployeeDTO> GetEmployeeByIdAsync(int employeeId);
        Task<EmployeeDTO> CreateEmployeeAsync(EmployeeDTO employee);
        Task<EmployeeDTO> UpdateEmployeeAsync(int employeeId, EmployeeDTO employee);
        Task<bool> DeleteEmployeeAsync(int employeeId);
    }
}