using SportActivitesAPI.deps.interfaces;

namespace SportActivitesAPI.db.entities
{
	public class StrengthExercise : IExercise, IReps
	{
		public int Id { get; set; }
		public DateTime Date { get; set; } 
		public string ExerciseName { get; set; } = string.Empty;
		public int? TargetRepetitions { get; set; }
		public int? ActualRepetitions { get; set; }
		public string? Description { get; set; }

	}
}
