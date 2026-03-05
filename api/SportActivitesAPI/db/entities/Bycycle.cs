using SportActivitesAPI.deps.enums;
using SportActivitesAPI.deps.interfaces;

namespace SportActivitesAPI.db.entities
{
	public class CyclingExercise : IExercise, IPeriod, IDistance
	{
		public int Id { get; set; }

		public DateTime Date { get; set; } 

		public TargetType GoalType { get; set; }

		public double? TargetDistanceKm { get; set; }
		public int? TargetDurationMinutes { get; set; }

		public double? ActualDistanceKm { get; set; }
		public int? ActualDurationMinutes { get; set; }
		public string? Description { get; set; }

	}
}
