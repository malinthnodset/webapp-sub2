// The app works without, but having an interface maintains consistency with other services, and can be used for testing

using api.DTO;

namespace api.Services;

public interface IDashboardService
{
    Task<DashboardResponseDto> GetDashboardAsync(string? userId);
}