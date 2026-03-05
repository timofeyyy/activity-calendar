using Microsoft.EntityFrameworkCore;
using SportActivitesAPI.db.entities;
using SportActivitesAPI.deps.dto;
using SportActivitesAPI.deps.enums;

namespace SportActivitesAPI.services
{
	public class YogaService
	{
		private readonly SportsCalendarContext _context;

		public YogaService(SportsCalendarContext context)
		{
			_context = context;
		}

		public IQueryable<ActivityDto> SelectByDate(int userId, DateTime start, DateTime end)
		{
			return _context.YogaExercises
				.Where(y => _context.UserActivities
									.Where(ua => ua.UserId == userId && ua.ActivityType == ActivityType.Yoga)
									.Select(ua => ua.ActivityId)
									.Contains(y.Id)
							&& y.Date >= start
									&& y.Date < end)
				.Select(y => new ActivityDto
				{
					Id = y.Id,
					Date = y.Date,
					GoalType = TargetType.Duration,
					TargetDurationMinutes = y.TargetDurationMinutes,
					ActualDurationMinutes = y.ActualDurationMinutes,
					ExerciseName = y.ExerciseName,
					TargetDistanceKm = null,
					ActualDistanceKm = null,
					TargetRepetitions = null,
					ActualRepetitions = null,
					ActivityType = ActivityType.Yoga,
					Description = y.Description

				});
		}

		public IQueryable<ActivityDto> Select(int userId)
		{
			return _context.YogaExercises
				.Where(y => _context.UserActivities
									.Where(ua => ua.UserId == userId && ua.ActivityType == ActivityType.Yoga)
									.Select(ua => ua.ActivityId)
									.Contains(y.Id))
				.Select(y => new ActivityDto
				{
					Id = y.Id,
					Date = y.Date,
					GoalType = TargetType.Duration,
					TargetDurationMinutes = y.TargetDurationMinutes,
					ActualDurationMinutes = y.ActualDurationMinutes,
					ExerciseName = y.ExerciseName,
					TargetDistanceKm = null,
					ActualDistanceKm = null,
					TargetRepetitions = null,
					ActualRepetitions = null,
					ActivityType = ActivityType.Yoga,
					Description = y.Description
				});
		}
	}
}
