namespace SportActivitesAPI.deps.interfaces
{

	public interface IPeriod
	{
		public int? TargetDurationMinutes { get; set; }
		public int? ActualDurationMinutes { get; set; }
	}
}
