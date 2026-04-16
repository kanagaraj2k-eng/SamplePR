using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using project_k.Models.DTOs;
using project_k.Repositories.Interfaces;

namespace project_k.Repositories.InMemory
{
    public class InMemoryProjectRepository : IProjectRepository
    {
        private readonly List<ProjectDTO> _projects;
        private int _nextId = 1;

        public InMemoryProjectRepository()
        {
            _projects = new List<ProjectDTO>
            {
                new ProjectDTO
                {
                    ProjectId = _nextId++,
                    ProjectName = "Enterprise Resource Planning System",
                    Description = "Implementation of a comprehensive ERP system",
                    StartDate = DateTime.Now.AddMonths(-6),
                    EndDate = DateTime.Now.AddMonths(6),
                    Status = "In Progress",
                    Budget = 500000,
                    ProjectManager = "Alice Johnson",
                    TeamSize = 15
                },
                new ProjectDTO
                {
                    ProjectId = _nextId++,
                    ProjectName = "Customer Portal Development",
                    Description = "Building a self-service customer portal",
                    StartDate = DateTime.Now.AddMonths(-3),
                    EndDate = DateTime.Now.AddMonths(3),
                    Status = "In Progress",
                    Budget = 200000,
                    ProjectManager = "Bob Smith",
                    TeamSize = 8
                },
                new ProjectDTO
                {
                    ProjectId = _nextId++,
                    ProjectName = "Mobile App Redesign",
                    Description = "Complete redesign of the mobile application",
                    StartDate = DateTime.Now.AddMonths(-1),
                    EndDate = DateTime.Now.AddMonths(5),
                    Status = "Not Started",
                    Budget = 150000,
                    ProjectManager = "Carol Williams",
                    TeamSize = 6
                }
            };
        }

        public Task<IEnumerable<ProjectDTO>> GetAllProjectsAsync()
        {
            return Task.FromResult<IEnumerable<ProjectDTO>>(_projects);
        }

        public Task<ProjectDTO> GetProjectByIdAsync(int projectId)
        {
            var project = _projects.FirstOrDefault(p => p.ProjectId == projectId);
            return Task.FromResult(project);
        }

        public Task<ProjectDTO> CreateProjectAsync(ProjectDTO project)
        {
            project.ProjectId = _nextId++;
            project.StartDate = project.StartDate ?? DateTime.Now;
            project.TeamSize = project.TeamSize ?? 0;
            _projects.Add(project);
            return Task.FromResult(project);
        }

        public Task<ProjectDTO> UpdateProjectAsync(int projectId, ProjectDTO project)
        {
            var existingProject = _projects.FirstOrDefault(p => p.ProjectId == projectId);
            if (existingProject == null)
                return Task.FromResult<ProjectDTO>(null);

            existingProject.ProjectName = project.ProjectName;
            existingProject.Description = project.Description;
            existingProject.StartDate = project.StartDate;
            existingProject.EndDate = project.EndDate;
            existingProject.Status = project.Status;
            existingProject.Budget = project.Budget;
            existingProject.ProjectManager = project.ProjectManager;
            existingProject.TeamSize = project.TeamSize;

            return Task.FromResult(existingProject);
        }

        public Task<bool> DeleteProjectAsync(int projectId)
        {
            var project = _projects.FirstOrDefault(p => p.ProjectId == projectId);
            if (project == null)
                return Task.FromResult(false);

            _projects.Remove(project);
            return Task.FromResult(true);
        }
    }
}