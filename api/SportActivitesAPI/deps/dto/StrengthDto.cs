using SportActivitesAPI.deps.enums;
using SportActivitesAPI.deps.interfaces;

namespace SportActivitesAPI.deps.dto
{
	public class CreateStrengthExercisesDto
	{
		public int UserId { get; set; }
		public DateTime Date { get; set; }
		public string ExerciseName { get; set; } = string.Empty;
		public int TargetRepetitions { get; set; }
		public string? Description { get; set; }

	}

	public class UpdateStrengthExercisesDto
	{
		public string? ExerciseName { get; set; }
		public int? TargetRepetitions { get; set; }
		public int? ActualRepetitions { get; set; }
		public string? Description { get; set; }

	}
}
