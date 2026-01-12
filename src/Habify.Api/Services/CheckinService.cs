using Habify.Api.Dtos.DailyCheckins;
using Habify.Api.Dtos.Habits;
using Habify.Api.Models;
using Habify.Api.Dtos.Groups;
using Habify.Api.Repositories.Interfaces;
using Habify.Api.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

namespace Habify.Api.Services
{
    public class CheckinService : ICheckinService
    {
        private readonly ICheckinRepository _checkinRepository;
        private readonly IHabitRepository _habitRepository;
        private readonly IWebHostEnvironment _env;
        private readonly IUserGroupRepository _userGroupRepository; 

        // TEMP until auth
        private const string TempUserId = "TEMP_USER_ID";

        public CheckinService(
            ICheckinRepository checkinRepository,
            IHabitRepository habitRepository,
            IWebHostEnvironment env,
            IUserGroupRepository userGroupRepository)
        {
            _checkinRepository = checkinRepository;
            _habitRepository = habitRepository;
            _env = env;
            _userGroupRepository = userGroupRepository;
        }

        // One check-in per habit per day (UPSERT)
        public async Task<DailyCheckinResponseDto?> UpsertAsync(int habitId, DailyCheckinCreateDto dto)
        {
            // Ownership check
            var habit = await _habitRepository.GetByIdForUserAsync(habitId, TempUserId);
            if (habit == null) return null;

            // Find existing for this date
            var existing = await _checkinRepository.GetByHabitAndDateAsync(habitId, dto.Date);

            if (existing != null)
            {
                existing.Completed = dto.Completed;
                existing.Notes = dto.Notes;

                await _checkinRepository.UpdateAsync(existing);
                return ToResponseDto(existing);
            }

            //Create new
            var checkin = new DailyCheckin
            {
                HabitId = habitId,
                Date = dto.Date,
                Completed = dto.Completed,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            await _checkinRepository.AddAsync(checkin);
            return ToResponseDto(checkin);
        }

        // GET range (default last 30 days)
        public async Task<IEnumerable<DailyCheckinResponseDto>?> GetInRangeAsync(int habitId, DateOnly? from, DateOnly? to)
        {
            // Ownership check
            var habit = await _habitRepository.GetByIdForUserAsync(habitId, TempUserId);
            if (habit == null) return null;

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var start = from ?? today.AddDays(-30); // default last 30 days 
            var end = to ?? today;

            if (start > end)
                (start, end) = (end, start);

            var checkins = await _checkinRepository.GetByHabitInRangeAsync(habitId, start, end);
            return checkins.Select(ToResponseDto);
        }

        // PATCH update by checkinId
        public async Task<DailyCheckinResponseDto?> UpdateAsync(int habitId, int checkinId, DailyCheckinUpdateDto dto)
        {
            // Ownership check
            var habit = await _habitRepository.GetByIdForUserAsync(habitId, TempUserId);
            if (habit == null) return null;

            // Ensure checkin exists and belongs to this habit
            var existing = await _checkinRepository.GetByIdAsync(checkinId);
            if (existing == null || existing.HabitId != habitId) return null;

            if (dto.Completed.HasValue)
                existing.Completed = dto.Completed.Value;

            // allow empty string => clears notes
            if (dto.Notes != null)
                existing.Notes = dto.Notes;

            await _checkinRepository.UpdateAsync(existing);
            return ToResponseDto(existing);
        }

        // DELETE checkin
        public async Task<bool> DeleteAsync(int habitId, int checkinId)
        {
            // Ownership check
            var habit = await _habitRepository.GetByIdForUserAsync(habitId, TempUserId);
            if (habit == null) return false;

            var existing = await _checkinRepository.GetByIdAsync(checkinId);
            if (existing == null || existing.HabitId != habitId) return false;

            // Optional: also delete photo file if exists
            if (!string.IsNullOrWhiteSpace(existing.PhotoPath))
                TryDeleteFileFromWebRoot(existing.PhotoPath);

            await _checkinRepository.DeleteAsync(checkinId);
            return true;
        }

        // Stats for a habit
        public async Task<HabitStatsDto?> GetHabitStatsAsync(int habitId)
        {
            // 1) Ownership check
            var habit = await _habitRepository.GetByIdForUserAsync(habitId, TempUserId);
            if (habit == null) return null;

            // 2) Load all checkins for habit
            var checkins = await _checkinRepository.GetByHabitAsync(habitId);

            var completedDates = checkins
                .Where(c => c.Completed)
                .Select(c => c.Date)
                .Distinct()
                .OrderBy(d => d)
                .ToList();

            int totalCompleted = completedDates.Count;

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            int completedThisMonth = completedDates.Count(d => d.Year == today.Year && d.Month == today.Month);

            // 3) Longest streak (scan forward)
            int longestStreak = 0;
            int streak = 0;
            DateOnly? prev = null;

            foreach (var d in completedDates)
            {
                if (prev == null || d == prev.Value.AddDays(1))
                    streak++;
                else
                    streak = 1;

                longestStreak = Math.Max(longestStreak, streak);
                prev = d;
            }

            // 4) Current streak (must end today)
            // Use a HashSet for O(1) lookup
            var completedSet = completedDates.ToHashSet();
            int currentStreak = 0;

            var cursor = today;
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

        // PHOTO: upload/replace checkin photo
        public async Task<DailyCheckinResponseDto?> UploadPhotoAsync(int habitId, int checkinId, IFormFile file)
        {
            // 1) Ownership check (habit belongs to user)
            var habit = await _habitRepository.GetByIdForUserAsync(habitId, TempUserId);
            if (habit == null) return null;

            // 2) Check checkin belongs to habit
            var checkin = await _checkinRepository.GetByIdAsync(checkinId);
            if (checkin == null || checkin.HabitId != habitId) return null;

            // 3) Validate file
            if (file == null || file.Length == 0) return null;

            // Basic file type allow-list 

            var allowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { ".jpg", ".jpeg", ".png", ".webp" };

            var ext = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(ext) || !allowedExtensions.Contains(ext))
                return null;

            // Optional max size (ex: 5MB)
            const long maxBytes = 5 * 1024 * 1024;
            if (file.Length > maxBytes)
                return null;

            // 4) Ensure /wwwroot/uploads exists
            var webRoot = _env.WebRootPath ?? "wwwroot";
            var uploadsDir = Path.Combine(webRoot, "uploads");
            Directory.CreateDirectory(uploadsDir);

            // 5) Create safe unique filename
            var fileName = $"{Guid.NewGuid():N}{ext}";
            var physicalPath = Path.Combine(uploadsDir, fileName);

            // 6) Save file to disk
            using (var stream = new FileStream(physicalPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // 7) Delete old file if replacing
            if (!string.IsNullOrWhiteSpace(checkin.PhotoPath))
                TryDeleteFileFromWebRoot(checkin.PhotoPath);

            // 8) Save relative path in DB (this is what clients will use)
            // Example: "/uploads/abc123.png"
            checkin.PhotoPath = $"/uploads/{fileName}";

            await _checkinRepository.UpdateAsync(checkin);

            return ToResponseDto(checkin);
        }

        // PHOTO: delete photo + clear PhotoPath
        public async Task<DailyCheckinResponseDto?> DeletePhotoAsync(int habitId, int checkinId)
        {
            // 1) Ownership check
            var habit = await _habitRepository.GetByIdForUserAsync(habitId, TempUserId);
            if (habit == null) return null;

            // 2) Check checkin belongs to habit
            var checkin = await _checkinRepository.GetByIdAsync(checkinId);
            if (checkin == null || checkin.HabitId != habitId) return null;

            // 3) If no photo, just return current state (or you can return null)
            if (string.IsNullOrWhiteSpace(checkin.PhotoPath))
                return ToResponseDto(checkin);

            // 4) Delete file from disk (best-effort)
            TryDeleteFileFromWebRoot(checkin.PhotoPath);

            // 5) Clear DB field
            checkin.PhotoPath = null;
            await _checkinRepository.UpdateAsync(checkin);

            return ToResponseDto(checkin);
        }

        // Helper: convert "/uploads/x.png" => "wwwroot/uploads/x.png" and delete
        private void TryDeleteFileFromWebRoot(string photoPath)
        {
            try
            {
                // normalize: "/uploads/abc.png" -> "uploads/abc.png"
                var trimmed = photoPath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
                var webRoot = _env.WebRootPath ?? "wwwroot";
                var fullPath = Path.Combine(webRoot, trimmed);

                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch
            {
                // best-effort delete: don't crash the API if file missing/locked
            }
        }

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

        public async Task<IEnumerable<LeaderboardEntryDto>> GetWeeklyLeaderboardAsync(int groupId)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek); // Monday start

            return await BuildLeaderboardAsync(groupId, startOfWeek, today);
        }

        public async Task<IEnumerable<LeaderboardEntryDto>> GetMonthlyLeaderboardAsync(int groupId)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var startOfMonth = new DateOnly(today.Year, today.Month, 1);

            return await BuildLeaderboardAsync(groupId, startOfMonth, today);
        }

        private async Task<IEnumerable<LeaderboardEntryDto>> BuildLeaderboardAsync(
            int groupId,
            DateOnly from,
            DateOnly to)
        {
            // 1) Get all members of the group
            var members = await _userGroupRepository.GetMembersForGroupAsync(groupId);

            var leaderboard = new List<LeaderboardEntryDto>();

            foreach (var member in members)
            {
                // 2) Get all habits for this user
                var habits = await _habitRepository.GetByUserAsync(member.UserId);

                int totalCheckins = 0;

                foreach (var habit in habits)
                {
                    // 3) Get check-ins for this habit in the date range
                    var checkins = await _checkinRepository.GetByHabitInRangeAsync(
                        habit.HabitId,
                        from,
                        to
                    );

                    // 4) Count completed check-ins
                    totalCheckins += checkins.Count(c => c.Completed);
                }

                leaderboard.Add(new LeaderboardEntryDto
                {
                    UserId = member.UserId,
                    CheckinCount = totalCheckins
                });
            }

            // 5) Sort descending by score
            return leaderboard
                .OrderByDescending(l => l.CheckinCount)
                .ToList();
        }
    }
}
