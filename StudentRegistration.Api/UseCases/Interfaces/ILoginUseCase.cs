using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.UseCases.Interfaces;

public interface ILoginUseCase
{
    Task<LoginResponseDto?> ExecuteAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken);
}
