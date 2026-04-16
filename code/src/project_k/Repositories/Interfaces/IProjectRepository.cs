using System.Collections.Generic;
using System.Threading.Tasks;
using project_k.Models.DTOs;

namespace project_k.Repositories.Interfaces
{
    public interface IProjectRepository
    {
        Task<IEnumerable<ProjectDTO>> GetAllProjectsAsync();
        Task<ProjectDTO> GetProjectByIdAsync(int projectId);
        Task<ProjectDTO> CreateProjectAsync(ProjectDTO project);
        Task<ProjectDTO> UpdateProjectAsync(int projectId, ProjectDTO project);
        Task<bool> DeleteProjectAsync(int projectId);
    }
}