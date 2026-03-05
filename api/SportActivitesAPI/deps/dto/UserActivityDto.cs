using SportActivitesAPI.deps.enums;
using SportActivitesAPI.deps.interfaces;

namespace SportActivitesAPI.deps.dto
{
	public class ActivityDto: IDistance, IPeriod, IReps, IExercise
	{
		public ActivityType ActivityType { get; set; }
		public TargetType? GoalType { get; set; }

		public int? TargetDurationMinutes { get; set; }
		public int? ActualDurationMinutes { get; set; }
		public int? TargetRepetitions { get; set; }
		public int? ActualRepetitions { get; set; }
		public int Id { get; set; }
		public DateTime Date { get; set; }
		public double? TargetDistanceKm { get; set; }
		public double? ActualDistanceKm { get; set; }
		public string? ExerciseName { get; set; }
		public string? Description { get; set; }

	}
}
