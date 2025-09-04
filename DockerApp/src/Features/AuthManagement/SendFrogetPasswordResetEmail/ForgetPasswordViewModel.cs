using FluentValidation;
using DockerApp.src.Features.AuthManagement.RegisterUser;

namespace DockerApp.src.Features.AuthManagement.SendFrogetPasswordResetEmail
{
    public record ForgetPasswordViewModel(string email); 


     public class ForgetPasswordViewModelValidator : AbstractValidator<ForgetPasswordViewModel>
    {
        public ForgetPasswordViewModelValidator ()
        {
         
        }
    }

}