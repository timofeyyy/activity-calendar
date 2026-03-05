using Microsoft.EntityFrameworkCore;
using SportActivitesAPI.db.entities;
using SportActivitesAPI.deps.enums;

public static class TestDataInitializer
{
	public static async Task RunAsync(SportsCalendarContext context)
	{
		await context.Database.EnsureDeletedAsync();
		await context.Database.EnsureCreatedAsync();

		var user = new User
		{
			Email = "test@test.com",
			PasswordHash = "fake_hash"
		};

		context.Users.Add(user);
		await context.SaveChangesAsync();


		// var running = new RunningExercise
		// {
		// 	Date = DateTime.Today,
		// 	GoalType = TargetType.Distance,
		// 	TargetDistanceKm = 5,
		// 	ActualDistanceKm = 5.2
		// };

		// var yoga = new YogaExercise
		// {
		// 	Date = DateTime.Today,
		// 	TargetDurationMinutes = 30,
		// 	ActualDurationMinutes = 35
		// };

		// var strength = new StrengthExercise
		// {
		// 	Date = DateTime.Today,
		// 	ExerciseName = "Bench Press",
		// 	TargetRepetitions = 10,
		// 	ActualRepetitions = 10
		// };

		// context.RunningExercises.Add(running);
		// context.YogaExercises.Add(yoga);
		// context.StrengthExercises.Add(strength);

		// await context.SaveChangesAsync();

		// var userActivities = new List<UserActivity>
		// {
		// 	new UserActivity
		// 	{
		// 		UserId = user.Id,
		// 		ActivityType = ActivityType.Running,
		// 		ActivityId = running.Id
		// 	},
		// 	new UserActivity
		// 	{
		// 		UserId = user.Id,
		// 		ActivityType = ActivityType.Yoga,
		// 		ActivityId = yoga.Id
		// 	},
		// 	new UserActivity
		// 	{
		// 		UserId = user.Id,
		// 		ActivityType = ActivityType.StrengthExercises,
		// 		ActivityId = strength.Id
		// 	}
		// };

		// context.UserActivities.AddRange(userActivities);
		// await context.SaveChangesAsync();


		// var today = DateTime.Today;

		// var result = await context.UserActivities
		// 	.Where(ua => ua.UserId == user.Id)
		// 	.Join(context.Users,
		// 		  ua => ua.UserId,
		// 		  u => u.Id,
		// 		  (ua, u) => new { ua, u })
		// 	.Select(x => new
		// 	{
		// 		x.u.Email,
		// 		x.ua.ActivityType,
		// 		x.ua.ActivityId
		// 	})
		// 	.ToListAsync();


		// result.ForEach(x =>
		// {
		// 	Console.WriteLine(
		// 		$"User: {x.Email} | Type: {x.ActivityType} | ActivityId: {x.ActivityId}");
		// });
	}
}