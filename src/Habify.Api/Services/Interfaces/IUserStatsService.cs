using Habify.Api.Dtos.Stats;

namespace Habify.Api.Services.Interfaces
{
    public interface IUserStatsService
    {
        Task<UserStatsResponseDto> GetStatsForUserAsync();
    }
}