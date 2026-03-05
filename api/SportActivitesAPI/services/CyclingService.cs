using Microsoft.EntityFrameworkCore;
using SportActivitesAPI.db.entities;
using SportActivitesAPI.deps.dto;
using SportActivitesAPI.deps.enums;

namespace SportActivitesAPI.services
{
	public class CyclingService
	{
		private readonly SportsCalendarContext _context;

		public CyclingService(SportsCalendarContext context)
		{
			_context = context;
		}

		public IQueryable<ActivityDto> SelectByDate(int userId, DateTime start, DateTime end)
		{
			return _context.CyclingExercises
				.Where(b => _context.UserActivities
									.Where(ua => ua.UserId == userId && ua.ActivityType == ActivityType.Cycling)
									.Select(ua => ua.ActivityId)
									.Contains(b.Id)
							&& b.Date >= start
									&& b.Date < end)
				.Select(b => new ActivityDto
				{
					Id = b.Id,
					GoalType = b.GoalType,
					Date = b.Date,
					TargetDistanceKm = b.TargetDistanceKm,
					ActualDistanceKm = b.ActualDistanceKm,
					TargetDurationMinutes = b.TargetDurationMinutes,
					ActualDurationMinutes = b.ActualDurationMinutes,
					ExerciseName = null,
					TargetRepetitions = null,
					ActualRepetitions = null,
					ActivityType = ActivityType.Cycling,
					Description = b.Description
				});
		}

		public IQueryable<ActivityDto> Select(int userId)
		{
			return _context.CyclingExercises
				.Where(b => _context.UserActivities
									.Where(ua => ua.UserId == userId && ua.ActivityType == ActivityType.Cycling)
									.Select(ua => ua.ActivityId)
									.Contains(b.Id))
				.Select(b => new ActivityDto
				{
					Id = b.Id,
					Date = b.Date,
					GoalType = b.GoalType,
					TargetDistanceKm = b.TargetDistanceKm,
					ActualDistanceKm = b.ActualDistanceKm,
					TargetDurationMinutes = b.TargetDurationMinutes,
					ActualDurationMinutes = b.ActualDurationMinutes,
					ExerciseName = null,
					TargetRepetitions = null,
					ActualRepetitions = null,
					ActivityType = ActivityType.Cycling,
					Description = b.Description

				});
		}
	}
}
