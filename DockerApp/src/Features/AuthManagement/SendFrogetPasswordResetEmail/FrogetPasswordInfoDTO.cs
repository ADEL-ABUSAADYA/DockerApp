namespace DockerApp.src.Features.AuthManagement.SendFrogetPasswordResetEmail;

public record FrogetPasswordInfoDTO(Guid UserID, bool IsEmailConfirmed);