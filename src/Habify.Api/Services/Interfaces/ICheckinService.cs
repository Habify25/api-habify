//this is the interface for the CheckinService
using Habify.Api.Dtos.DailyCheckins;
using Habify.Api.Dtos.Habits;
using Habify.Api.Dtos.Groups;
using Microsoft.AspNetCore.Http; // for IFormFile

namespace Habify.Api.Services.Interfaces;

public interface ICheckinService
{
    //Checkins
    Task<DailyCheckinResponseDto?> UpsertAsync(int habitId, DailyCheckinCreateDto dto);
    Task<IEnumerable<DailyCheckinResponseDto>?> GetInRangeAsync(int habitId, DateOnly? from, DateOnly? to);
    Task<DailyCheckinResponseDto?> UpdateAsync(int habitId, int checkinId, DailyCheckinUpdateDto dto);
    Task<bool> DeleteAsync(int habitId, int checkinId);


    //Day 4: Stats query
    //stats for a habit
    Task<HabitStatsDto?> GetHabitStatsAsync(int habitId);


    //Photo management for checkins
    //we save the photo in the wwwroot folder and save the path in the database
    Task<DailyCheckinResponseDto?> UploadPhotoAsync(int habitId, int checkinId, IFormFile file);
    Task<DailyCheckinResponseDto?> DeletePhotoAsync(int habitId, int checkinId);

    //Leaderboard queries, new
    Task<IEnumerable<LeaderboardEntryDto>> GetWeeklyLeaderboardAsync(int groupId);
    Task<IEnumerable<LeaderboardEntryDto>> GetMonthlyLeaderboardAsync(int groupId);
}
