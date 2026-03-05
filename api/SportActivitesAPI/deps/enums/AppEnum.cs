using System.ComponentModel.DataAnnotations;

namespace SportActivitesAPI.deps.enums
{
	public enum ActivityType
	{
		[Display(Name = "Бег")]
		Running = 1,
		[Display(Name = "Велосипедство")]
		Cycling = 2,
		[Display(Name = "Плавание")]
		Swimming = 3,
		[Display(Name = "Силовые упражнения")]
		StrengthExercises = 4,
		[Display(Name = "Йога")]
		Yoga = 5
	}


	public enum TargetType
	{
		Distance = 1,  
		Duration = 2   ,
		Repetiotion = 3
	}
	public enum YogaType
	{
		Hatha = 1,
		Vinyasa = 2,
		Ashtanga = 3,
		Yin = 4,
		Stretching = 5
	}
}