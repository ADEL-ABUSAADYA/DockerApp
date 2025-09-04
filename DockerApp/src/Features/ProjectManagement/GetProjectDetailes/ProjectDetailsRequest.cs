using FluentValidation;
using DockerApp.src.Features.ProjectManagement.GetAllProject;

namespace DockerApp.src.Features.ProjectManagement.GetProjectDetailes
{
    public record ProjectDetailsRequest(int id);

    public class ProjectDetailsRequestValidator : AbstractValidator<ProjectDetailsRequest>
    {
        public ProjectDetailsRequestValidator()
        {

        }
    }


}