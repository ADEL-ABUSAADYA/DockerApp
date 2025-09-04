using FluentValidation;
using DockerApp.src.Features.ProjectManagement.AddProject;

namespace DockerApp.src.Features.ProjectManagement.SoftDeleteProject
{
    public record SoftDeleteRequestViewModel(Guid ProjectID);
    public class RequestEndPointModelValidator : AbstractValidator<SoftDeleteRequestViewModel>
    {
        public RequestEndPointModelValidator()
        {

        }
    }
}