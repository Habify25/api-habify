using Habify.Api.Dtos.DailyCheckins;
using Habify.Api.Dtos.Habits;
using Habify.Api.Models;
using Habify.Api.Dtos.Groups;
using Habify.Api.Repositories.Interfaces;
using Habify.Api.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Habify.Api.Auth;

namespace Habify.Api.Services
{
    public class CheckinService : ICheckinService
    {
        private readonly ICheckinRepository _checkinRepository;
        private readonly IHabitRepository _habitRepository;
        private readonly IWebHostEnvironment _env;
        private readonly IUserGroupRepository _userGroupRepository;
        private readonly UserContextService _userContext;

        public CheckinService(
            ICheckinRepository checkinRepository,
            IHabitRepository habitRepository,
            IWebHostEnvironment env,
            IUserGroupRepository userGroupRepository,
            UserContextService userContext)
        {
            // Store dependencies for later use.
            _checkinRepository = checkinRepository;
            _habitRepository = habitRepository;
            _env = env;
            _userGroupRepository = userGroupRepository;
            _userContext = userContext;
        }

        // Creates or updates a check-in for the authenticated user.
        // Only one check-in per habit per day is allowed.
        public async Task<DailyCheckinResponseDto?> UpsertAsync(int habitId, DailyCheckinCreateDto dto)
        {
            // Get the authenticated user's ID from the JWT.
            var userId = _userContext.GetUserId();

            // Load the habit and verify it belongs to the current user.
            // This prevents users from modifying someone else's habit.
            var habit = await _habitRepository.GetByIdForUserAsync(habitId, userId);
            if (habit == null)
                return null;

            // Check if a check-in already exists for this habit on the given date.
            // This enforces the "one check-in per day" rule.
            var existing = await _checkinRepository.GetByHabitAndDateAsync(habitId, dto.Date);

            if (existing != null)
            {
                // Update the existing check-in instead of creating a new one.
                existing.Completed = dto.Completed;
                existing.Notes = dto.Notes;

                // Save changes to the database.
                await _checkinRepository.UpdateAsync(existing);

                // Convert to DTO and return.
                return ToResponseDto(existing);
            }

            // If no check-in exists for this date, create a new one.
            var checkin = new DailyCheckin
            {
                HabitId = habitId,
                Date = dto.Date,
                Completed = dto.Completed,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            // Insert the new check-in into the database.
            await _checkinRepository.AddAsync(checkin);

            // Return the newly created check-in.
            return ToResponseDto(checkin);
        }

        // Returns check-ins for a habit within a date range.
        // Defaults to the last 30 days if no range is provided.
        public async Task<IEnumerable<DailyCheckinResponseDto>?> GetInRangeAsync(int habitId, DateOnly? from, DateOnly? to)
        {
            // Get the authenticated user's ID.
            var userId = _userContext.GetUserId();

            // Ensure the habit belongs to the current user.
            var habit = await _habitRepository.GetByIdForUserAsync(habitId, userId);
            if (habit == null)
                return null;

            // Determine the date range.
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            // If "from" is null, default to 30 days ago.
            var start = from ?? today.AddDays(-30);

            // If "to" is null, default to today.
            var end = to ?? today;

            // If the user accidentally swapped the dates, fix the order.
            if (start > end)
                (start, end) = (end, start);

            // Load all check-ins for this habit in the given range.
            var checkins = await _checkinRepository.GetByHabitInRangeAsync(habitId, start, end);

            // Convert each check-in to a DTO.
            return checkins.Select(ToResponseDto);
        }

        // Updates an existing check-in.
        public async Task<DailyCheckinResponseDto?> UpdateAsync(int habitId, int checkinId, DailyCheckinUpdateDto dto)
        {
            // Get the authenticated user's ID.
            var userId = _userContext.GetUserId();

            // Ensure the habit belongs to the current user.
            var habit = await _habitRepository.GetByIdForUserAsync(habitId, userId);
            if (habit == null)
                return null;

            // Load the check-in by ID.
            var existing = await _checkinRepository.GetByIdAsync(checkinId);

            // Ensure the check-in exists AND belongs to this habit.
            if (existing == null || existing.HabitId != habitId)
                return null;

            // Update the "Completed" field only if the user provided a value.
            if (dto.Completed.HasValue)
                existing.Completed = dto.Completed.Value;

            // Update notes. If the user sends an empty string, this clears the notes.
            if (dto.Notes != null)
                existing.Notes = dto.Notes;

            // Save changes.
            await _checkinRepository.UpdateAsync(existing);

            // Return updated check-in.
            return ToResponseDto(existing);
        }

        // Deletes a check-in.
        public async Task<bool> DeleteAsync(int habitId, int checkinId)
        {
            // Get the authenticated user's ID.
            var userId = _userContext.GetUserId();

            // Ensure the habit belongs to the current user.
            var habit = await _habitRepository.GetByIdForUserAsync(habitId, userId);
            if (habit == null)
                return false;

            // Load the check-in.
            var existing = await _checkinRepository.GetByIdAsync(checkinId);

            // Ensure the check-in exists AND belongs to this habit.
            if (existing == null || existing.HabitId != habitId)
                return false;

            // If the check-in has a photo, delete it from disk.
            if (!string.IsNullOrWhiteSpace(existing.PhotoPath))
                TryDeleteFileFromWebRoot(existing.PhotoPath);

            // Delete the check-in from the database.
            await _checkinRepository.DeleteAsync(checkinId);

            return true;
        }

        // Returns streaks and completion statistics for a habit.
        public async Task<HabitStatsDto?> GetHabitStatsAsync(int habitId)
        {
            // Get the authenticated user's ID.
            var userId = _userContext.GetUserId();

            // Ensure the habit belongs to the current user.
            var habit = await _habitRepository.GetByIdForUserAsync(habitId, userId);
            if (habit == null)
                return null;

            // Load all check-ins for this habit.
            var checkins = await _checkinRepository.GetByHabitAsync(habitId);

            // Extract all dates where the habit was completed.
            var completedDates = checkins
                .Where(c => c.Completed)
                .Select(c => c.Date)
                .Distinct()
                .OrderBy(d => d)
                .ToList();

            // Total number of completed days.
            int totalCompleted = completedDates.Count;

            // Count how many completions happened this month.
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            int completedThisMonth = completedDates.Count(d => d.Year == today.Year && d.Month == today.Month);

            // Compute the longest streak.
            int longestStreak = 0;
            int streak = 0;
            DateOnly? prev = null;

            foreach (var d in completedDates)
            {
                // If this is the first date OR it continues the streak.
                if (prev == null || d == prev.Value.AddDays(1))
                    streak++;
                else
                    streak = 1;

                longestStreak = Math.Max(longestStreak, streak);
                prev = d;
            }

            // Compute the current streak (must end today).
            var completedSet = completedDates.ToHashSet();
            int currentStreak = 0;

            var cursor = today;

            // Walk backwards from today until a missing day breaks the streak.
            while (completedSet.Contains(cursor))
            {
                currentStreak++;
                cursor = cursor.AddDays(-1);
            }

            return new HabitStatsDto
            {
                TotalCompleted = totalCompleted,
                CompletedThisMonth = completedThisMonth,
                CurrentStreak = currentStreak,
                LongestStreak = longestStreak
            };
        }

        // Uploads or replaces a check-in photo.
        public async Task<DailyCheckinResponseDto?> UploadPhotoAsync(int habitId, int checkinId, IFormFile file)
        {
            // Get the authenticated user's ID.
            var userId = _userContext.GetUserId();

            // Ensure the habit belongs to the current user.
            var habit = await _habitRepository.GetByIdForUserAsync(habitId, userId);
            if (habit == null)
                return null;

            // Ensure the check-in exists and belongs to this habit.
            var checkin = await _checkinRepository.GetByIdAsync(checkinId);
            if (checkin == null || checkin.HabitId != habitId)
                return null;

            // Validate file existence.
            if (file == null || file.Length == 0)
                return null;

            // Allowed file extensions.
            var allowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { ".jpg", ".jpeg", ".png", ".webp" };

            // Extract extension from filename.
            var ext = Path.GetExtension(file.FileName);

            // Reject files without valid extensions.
            if (string.IsNullOrWhiteSpace(ext) || !allowedExtensions.Contains(ext))
                return null;

            // Enforce max file size (5MB).
            const long maxBytes = 5 * 1024 * 1024;
            if (file.Length > maxBytes)
                return null;

            // Determine upload directory.
            var webRoot = _env.WebRootPath ?? "wwwroot";
            var uploadsDir = Path.Combine(webRoot, "uploads");

            // Ensure the directory exists.
            Directory.CreateDirectory(uploadsDir);

            // Generate a unique filename to avoid collisions.
            var fileName = $"{Guid.NewGuid():N}{ext}";
            var physicalPath = Path.Combine(uploadsDir, fileName);

            // Save the file to disk.
            using (var stream = new FileStream(physicalPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // If replacing an existing photo, delete the old file.
            if (!string.IsNullOrWhiteSpace(checkin.PhotoPath))
                TryDeleteFileFromWebRoot(checkin.PhotoPath);

            // Store the relative path in the database.
            checkin.PhotoPath = $"/uploads/{fileName}";

            // Save changes.
            await _checkinRepository.UpdateAsync(checkin);

            return ToResponseDto(checkin);
        }

        // Deletes a check-in photo.
        public async Task<DailyCheckinResponseDto?> DeletePhotoAsync(int habitId, int checkinId)
        {
            // Get the authenticated user's ID.
            var userId = _userContext.GetUserId();

            // Ensure the habit belongs to the current user.
            var habit = await _habitRepository.GetByIdForUserAsync(habitId, userId);
            if (habit == null)
                return null;

            // Ensure the check-in exists and belongs to this habit.
            var checkin = await _checkinRepository.GetByIdAsync(checkinId);
            if (checkin == null || checkin.HabitId != habitId)
                return null;

            // If no photo exists, simply return the current check-in.
            if (string.IsNullOrWhiteSpace(checkin.PhotoPath))
                return ToResponseDto(checkin);

            // Delete the file from disk.
            TryDeleteFileFromWebRoot(checkin.PhotoPath);

            // Clear the database field.
            checkin.PhotoPath = null;

            // Save changes.
            await _checkinRepository.UpdateAsync(checkin);

            return ToResponseDto(checkin);
        }

        // Deletes a file from wwwroot if it exists.
        private void TryDeleteFileFromWebRoot(string photoPath)
        {
            try
            {
                // Convert "/uploads/x.png" into "uploads/x.png".
                var trimmed = photoPath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());

                // Determine the full physical path.
                var webRoot = _env.WebRootPath ?? "wwwroot";
                var fullPath = Path.Combine(webRoot, trimmed);

                // Delete the file if it exists.
                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch
            {
                // Ignore errors — file deletion should not break the API.
            }
        }

        // Converts a DailyCheckin entity into a DTO.
        private static DailyCheckinResponseDto ToResponseDto(DailyCheckin c)
        {
            return new DailyCheckinResponseDto
            {
                CheckinId = c.DailyCheckinId,
                HabitId = c.HabitId,
                Date = c.Date,
                Completed = c.Completed,
                Notes = c.Notes,
                PhotoPath = c.PhotoPath,
                CreatedAt = c.CreatedAt
            };
        }

        // ---------------- LEADERBOARD LOGIC ----------------

        // Returns weekly leaderboard for a group.
        public async Task<IEnumerable<LeaderboardEntryDto>> GetWeeklyLeaderboardAsync(int groupId)
        {
            // Determine the start of the week (Monday).
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek);

            // Build leaderboard for the range.
            return await BuildLeaderboardAsync(groupId, startOfWeek, today);
        }

        // Returns monthly leaderboard for a group.
        public async Task<IEnumerable<LeaderboardEntryDto>> GetMonthlyLeaderboardAsync(int groupId)
        {
            // Determine the first day of the month.
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var startOfMonth = new DateOnly(today.Year, today.Month, 1);

            // Build leaderboard for the range.
            return await BuildLeaderboardAsync(groupId, startOfMonth, today);
        }

        // Builds leaderboard for a date range.
        private async Task<IEnumerable<LeaderboardEntryDto>> BuildLeaderboardAsync(
            int groupId,
            DateOnly from,
            DateOnly to)
        {
            // Load all members of the group.
            var members = await _userGroupRepository.GetMembersForGroupAsync(groupId);

            var leaderboard = new List<LeaderboardEntryDto>();

            // For each member, compute their total completed check-ins.
            foreach (var member in members)
            {
                // Load all habits owned by this user.
                var habits = await _habitRepository.GetByUserAsync(member.UserId);

                int totalCheckins = 0;

                foreach (var habit in habits)
                {
                    // Load check-ins for this habit in the date range.
                    var checkins = await _checkinRepository.GetByHabitInRangeAsync(
                        habit.HabitId,
                        from,
                        to
                    );

                    // Count completed check-ins.
                    totalCheckins += checkins.Count(c => c.Completed);
                }

                // Add entry to leaderboard.
                leaderboard.Add(new LeaderboardEntryDto
                {
                    UserId = member.UserId,
                    CheckinCount = totalCheckins
                });
            }

            // Sort by score descending.
            return leaderboard
                .OrderByDescending(l => l.CheckinCount)
                .ToList();
        }
    }
}