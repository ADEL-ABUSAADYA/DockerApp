using FluentValidation;
using DockerApp.src.Features.UserManagement.GetAllUsers;

namespace DockerApp.src.Features.UserManagement.ChangeStatus
{
    public record RequestUserActivtaionStatus(Guid id);

    public class RequestUserActivtaionStatusValidator : AbstractValidator<RequestUserActivtaionStatus>
    {
        public RequestUserActivtaionStatusValidator()
        {
          
        }
    }


}