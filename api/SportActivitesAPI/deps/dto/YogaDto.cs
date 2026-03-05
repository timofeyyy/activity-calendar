using SportActivitesAPI.deps.enums;
using SportActivitesAPI.deps.interfaces;

namespace SportActivitesAPI.deps.dto
{
	public class CreateYogaDto
	{
		public int UserId { get; set; }
		public DateTime Date { get; set; }
		public string ExerciseName { get; set; } = string.Empty;
		public int? TargetDurationMinutes { get; set; }
		public string? Description { get; set; }

	}

	public class UpdateYogaDto
	{
		public string? ExerciseName { get; set; }
		public int? TargetDurationMinutes { get; set; }
		public int? ActualDurationMinutes { get; set; }
		public string? Description { get; set; }

	}
}
