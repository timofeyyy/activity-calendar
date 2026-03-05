using SportActivitesAPI.deps.enums;

namespace SportActivitesAPI.db.entities
{
	public class UserActivity
	{
		public int Id { get; set; }
		public int UserId { get; set; }
		public User User { get; set; } = null!;
		public ActivityType ActivityType { get; set; }
		public int ActivityId { get; set; }
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	}
}
