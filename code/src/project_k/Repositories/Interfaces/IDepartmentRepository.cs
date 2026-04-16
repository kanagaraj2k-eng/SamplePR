using System.Collections.Generic;
using System.Threading.Tasks;
using project_k.Models.DTOs;

namespace project_k.Repositories.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<DepartmentDTO>> GetAllDepartmentsAsync();
        Task<DepartmentDTO> GetDepartmentByIdAsync(int departmentId);
        Task<DepartmentDTO> CreateDepartmentAsync(DepartmentDTO department);
        Task<DepartmentDTO> UpdateDepartmentAsync(int departmentId, DepartmentDTO department);
        Task<bool> DeleteDepartmentAsync(int departmentId);
    }
}