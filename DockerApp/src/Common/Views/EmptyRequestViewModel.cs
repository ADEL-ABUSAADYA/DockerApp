using FluentValidation;

namespace DockerApp.src.Common.Views;

public record EmptyRequestViewModel();

public class LogInUserRequestViewModelValidator : AbstractValidator<EmptyRequestViewModel>
{
    public LogInUserRequestViewModelValidator()
    {
        
    }
}