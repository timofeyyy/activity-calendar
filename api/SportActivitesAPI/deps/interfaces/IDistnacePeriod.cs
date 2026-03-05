using SportActivitesAPI.deps.enums;

namespace SportActivitesAPI.deps.interfaces
{
	public interface IDistnacePeriod : IDistance, IPeriod
	{
		public TargetType GoalType { get; set; }
	}
}
