namespace Habify.Api.Dtos.Dashboards
{
    public class DashboardSummaryDto
    {
        public int TotalHabits { get; set; }
        public int CompletedToday { get; set; }
        public int RemainingHabits { get; set; }
        public int CompletionPercentage { get; set; }
    }
}