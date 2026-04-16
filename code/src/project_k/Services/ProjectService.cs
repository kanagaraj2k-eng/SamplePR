using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using project_k.Models.DTOs;
using project_k.Repositories.Interfaces;
using project_k.Services.Interfaces;

namespace project_k.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository ?? throw new ArgumentNullException(nameof(projectRepository));
        }

        public async Task<IEnumerable<ProjectDTO>> GetAllProjectsAsync()
        {
            return await _projectRepository.GetAllProjectsAsync();
        }

        public async Task<ProjectDTO> GetProjectByIdAsync(int projectId)
        {
            if (projectId <= 0)
                throw new ArgumentException("Project ID must be greater than zero", nameof(projectId));

            return await _projectRepository.GetProjectByIdAsync(projectId);
        }

        public async Task<ProjectDTO> CreateProjectAsync(ProjectDTO project)
        {
            if (project == null)
                throw new ArgumentNullException(nameof(project));

            // Validate end date is after start date if both are provided
            if (project.StartDate.HasValue && project.EndDate.HasValue && project.EndDate < project.StartDate)
                throw new ArgumentException("End date must be after start date");

            return await _projectRepository.CreateProjectAsync(project);
        }

        public async Task<ProjectDTO> UpdateProjectAsync(int projectId, ProjectDTO project)
        {
            if (projectId <= 0)
                throw new ArgumentException("Project ID must be greater than zero", nameof(projectId));

            if (project == null)
                throw new ArgumentNullException(nameof(project));

            // Validate end date is after start date if both are provided
            if (project.StartDate.HasValue && project.EndDate.HasValue && project.EndDate < project.StartDate)
                throw new ArgumentException("End date must be after start date");

            return await _projectRepository.UpdateProjectAsync(projectId, project);
        }

        public async Task<bool> DeleteProjectAsync(int projectId)
        {
            if (projectId <= 0)
                throw new ArgumentException("Project ID must be greater than zero", nameof(projectId));

            return await _projectRepository.DeleteProjectAsync(projectId);
        }
    }
}