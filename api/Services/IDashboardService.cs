// Dashboard service contract, registered in Program.cs for dependency injection

using api.DTO;

namespace api.Services;

public interface IDashboardService
{
    Task<DashboardResponseDto> GetDashboardAsync(string? userId);
}