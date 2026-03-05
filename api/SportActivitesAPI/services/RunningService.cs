using Microsoft.EntityFrameworkCore;
using SportActivitesAPI.db.entities;
using SportActivitesAPI.deps.dto;
using SportActivitesAPI.deps.enums;

namespace SportActivitesAPI.services
{
	public class RunningService
	{
		private readonly SportsCalendarContext _context;

		public RunningService(SportsCalendarContext context)
		{
			_context = context;
		}

		public IQueryable<ActivityDto> SelectByDate(int userId, DateTime start, DateTime end)
		{
			return _context.RunningExercises
				.Where(r => _context.UserActivities
									.Where(ua => ua.UserId == userId && ua.ActivityType == ActivityType.Running)
									.Select(ua => ua.ActivityId)
									.Contains(r.Id)
									&& r.Date >= start
									&& r.Date < end)
				.Select(r => new ActivityDto
				{
					Id = r.Id,
					Date = r.Date,
					GoalType = r.GoalType,
					TargetDistanceKm = r.TargetDistanceKm,
					ActualDistanceKm = r.ActualDistanceKm,
					TargetDurationMinutes = r.TargetDurationMinutes,
					ActualDurationMinutes = r.ActualDurationMinutes,
					ExerciseName = null,
					TargetRepetitions = null,
					ActualRepetitions = null,
					ActivityType = ActivityType.Running,
					Description = r.Description

				});
		}

		public IQueryable<ActivityDto> Select(int userId)
		{
			return _context.RunningExercises
				.Where(r => _context.UserActivities
									.Where(ua => ua.UserId == userId && ua.ActivityType == ActivityType.Running)
									.Select(ua => ua.ActivityId)
									.Contains(r.Id))
				.Select(r => new ActivityDto
				{
					Id = r.Id,
					Date = r.Date,
					GoalType = r.GoalType,
					TargetDistanceKm = r.TargetDistanceKm,
					ActualDistanceKm = r.ActualDistanceKm,
					TargetDurationMinutes = r.TargetDurationMinutes,
					ActualDurationMinutes = r.ActualDurationMinutes,
					ExerciseName = null,
					TargetRepetitions = null,
					ActualRepetitions = null,
					ActivityType = ActivityType.Running,
					Description = r.Description

				});
		}
	}
}
