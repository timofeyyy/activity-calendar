using Microsoft.EntityFrameworkCore;
using SportActivitesAPI.db.entities;
using SportActivitesAPI.deps.dto;
using SportActivitesAPI.deps.enums;

namespace SportActivitesAPI.services
{
	public class StrengthExercisesService
	{
		private readonly SportsCalendarContext _context;

		public StrengthExercisesService(SportsCalendarContext context)
		{
			_context = context;
		}

		public IQueryable<ActivityDto> SelectByDate(int userId, DateTime start, DateTime end)
		{
			return _context.StrengthExercises
				.Where(p => _context.UserActivities
									.Where(ua => ua.UserId == userId && ua.ActivityType == ActivityType.StrengthExercises)
									.Select(ua => ua.ActivityId)
									.Contains(p.Id)
							&& p.Date >= start
									&& p.Date < end)
				.Select(p => new ActivityDto
				{
					Id = p.Id,
					Date = p.Date,
					GoalType = TargetType.Repetiotion,
					ExerciseName = p.ExerciseName,
					TargetRepetitions = p.TargetRepetitions,
					ActualRepetitions = p.ActualRepetitions,
					TargetDistanceKm = null,
					ActualDistanceKm = null,
					TargetDurationMinutes = null,
					ActualDurationMinutes = null,
					ActivityType = ActivityType.StrengthExercises,
					Description = p.Description

				});
		}

		public IQueryable<ActivityDto> Select(int userId)
		{
			return _context.StrengthExercises
				.Where(p => _context.UserActivities
									.Where(ua => ua.UserId == userId && ua.ActivityType == ActivityType.StrengthExercises)
									.Select(ua => ua.ActivityId)
									.Contains(p.Id))
				.Select(p => new ActivityDto
				{
					Id = p.Id,
					Date = p.Date,
					GoalType = TargetType.Repetiotion,
					ExerciseName = p.ExerciseName,
					TargetRepetitions = p.TargetRepetitions,
					ActualRepetitions = p.ActualRepetitions,
					TargetDistanceKm = null,
					ActualDistanceKm = null,
					TargetDurationMinutes = null,
					ActualDurationMinutes = null,
					ActivityType = ActivityType.StrengthExercises,
					Description = p.Description

				});
		}
	}
}
