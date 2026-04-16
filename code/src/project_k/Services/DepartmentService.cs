using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using project_k.Models.DTOs;
using project_k.Repositories.Interfaces;
using project_k.Services.Interfaces;

namespace project_k.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository ?? throw new ArgumentNullException(nameof(departmentRepository));
        }

        public async Task<IEnumerable<DepartmentDTO>> GetAllDepartmentsAsync()
        {
            return await _departmentRepository.GetAllDepartmentsAsync();
        }

        public async Task<DepartmentDTO> GetDepartmentByIdAsync(int departmentId)
        {
            if (departmentId <= 0)
                throw new ArgumentException("Department ID must be greater than zero", nameof(departmentId));

            return await _departmentRepository.GetDepartmentByIdAsync(departmentId);
        }

        public async Task<DepartmentDTO> CreateDepartmentAsync(DepartmentDTO department)
        {
            if (department == null)
                throw new ArgumentNullException(nameof(department));

            return await _departmentRepository.CreateDepartmentAsync(department);
        }

        public async Task<DepartmentDTO> UpdateDepartmentAsync(int departmentId, DepartmentDTO department)
        {
            if (departmentId <= 0)
                throw new ArgumentException("Department ID must be greater than zero", nameof(departmentId));

            if (department == null)
                throw new ArgumentNullException(nameof(department));

            return await _departmentRepository.UpdateDepartmentAsync(departmentId, department);
        }

        public async Task<bool> DeleteDepartmentAsync(int departmentId)
        {
            if (departmentId <= 0)
                throw new ArgumentException("Department ID must be greater than zero", nameof(departmentId));

            return await _departmentRepository.DeleteDepartmentAsync(departmentId);
        }
    }
}