using FluentValidation;
using DockerApp.src.Features.AuthManagement.RegisterUser;
using DockerApp.src.Features.AuthManagement.RegisterUser.Commands;

namespace DockerApp.src.Features.ProjectManagement.AddProject
{
    public class RequestAddProjectModel
    {
        public string Title { get;  set; }
        public string Descrbition { get;  set; }
        
        public DateTime EndDate { get;  set; }
    }

    public class RequestAddProjectModelValidator : AbstractValidator<RequestAddProjectModel>
    {
        public RequestAddProjectModelValidator()
        {
  
        }
    }
}