using SportActivitesAPI.deps.interfaces;

namespace SportActivitesAPI.db.entities
{
	public class YogaExercise : IExercise, IPeriod
	{
		public int Id { get; set; }
		public DateTime Date { get; set; }
		public string ExerciseName { get; set; } = string.Empty;
		public int? TargetDurationMinutes { get; set; }
		public int? ActualDurationMinutes { get; set; }
		public string? Description { get; set; }

	}
}
