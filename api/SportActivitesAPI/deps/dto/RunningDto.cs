using SportActivitesAPI.deps.enums;
using SportActivitesAPI.deps.interfaces;

namespace SportActivitesAPI.deps.dto
{
	public class CreateRunningDto
	{
		public int UserId { get; set; }
		public DateTime Date { get; set; }

		public TargetType GoalType { get; set; }

		public double TargetDistanceKm { get; set; }
		public int? TargetDurationMinutes { get; set; }
		public string? Description { get; set; }

	}
	public class UpdateRunningDto
	{
		public double? TargetDistanceKm { get; set; }
		public int? TargetDurationMinutes { get; set; }
		public double? ActualDistanceKm { get; set; }
		public int? ActualDurationMinutes { get; set; }
		public string? Description { get; set; }

	}
}
