using Microsoft.EntityFrameworkCore;
using SportActivitesAPI.db.entities;
using SportActivitesAPI.deps.dto;
using SportActivitesAPI.deps.enums;

namespace SportActivitesAPI.services
{
	public class SwimmingService
	{
		private readonly SportsCalendarContext _context;

		public SwimmingService(SportsCalendarContext context)
		{
			_context = context;
		}

		public IQueryable<ActivityDto> SelectByDate(int userId, DateTime start, DateTime end)
		{
			return _context.SwimmingExercises
				.Where(s => _context.UserActivities
									.Where(ua => ua.UserId == userId && ua.ActivityType == ActivityType.Swimming)
									.Select(ua => ua.ActivityId)
									.Contains(s.Id)
							&& s.Date >= start
									&& s.Date < end)
				.Select(s => new ActivityDto
				{
					Id = s.Id,
					Date = s.Date,
					GoalType = s.GoalType,
					TargetDistanceKm = s.TargetDistanceKm,
					ActualDistanceKm = s.ActualDistanceKm,
					TargetDurationMinutes = s.TargetDurationMinutes,
					ActualDurationMinutes = s.ActualDurationMinutes,
					ExerciseName = null,
					TargetRepetitions = null,
					ActualRepetitions = null,
					ActivityType = ActivityType.Swimming,
					Description = s.Description

				});
		}

		public IQueryable<ActivityDto> Select(int userId)
		{
			return _context.SwimmingExercises
				.Where(s => _context.UserActivities
									.Where(ua => ua.UserId == userId && ua.ActivityType == ActivityType.Swimming)
									.Select(ua => ua.ActivityId)
									.Contains(s.Id))
				.Select(s => new ActivityDto
				{
					Id = s.Id,
					Date = s.Date,
					GoalType = s.GoalType,
					TargetDistanceKm = s.TargetDistanceKm,
					ActualDistanceKm = s.ActualDistanceKm,
					TargetDurationMinutes = s.TargetDurationMinutes,
					ActualDurationMinutes = s.ActualDurationMinutes,
					ExerciseName = null,
					TargetRepetitions = null,
					ActualRepetitions = null,
					ActivityType = ActivityType.Swimming,
					Description = s.Description


				});
		}
	}
}
