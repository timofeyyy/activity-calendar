using Microsoft.EntityFrameworkCore;
using SportActivitesAPI.deps.dto;
using SportActivitesAPI.deps.enums;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SportActivitesAPI.services
{
	public class UserActivityService
	{

		private readonly SportsCalendarContext _context;
		private readonly YogaService _yoga;
		private readonly RunningService _running;
		private readonly SwimmingService _swimming;
		private readonly StrengthExercisesService _strength;
		private readonly CyclingService _cycling;
		public UserActivityService(SportsCalendarContext context, YogaService yoga, RunningService running, SwimmingService swimming, StrengthExercisesService strength, CyclingService cycling)
		{
			_context = context;
			_yoga = yoga;
			_running = running;
			_swimming = swimming;
			_strength = strength;
			_cycling = cycling;
		}

		public IQueryable<ActivityDto> SelectByDate(int userId, DateTime start, DateTime end)
		{

			return 
				_running.SelectByDate(userId, start, end)
			.Union(
				_strength.SelectByDate(userId, start, end)
			)
			.Union(
				_yoga.SelectByDate(userId, start, end)
			)
			.Union(
				_cycling.SelectByDate(userId, start, end)
			)
			.Union(
				_swimming.SelectByDate(userId, start, end)
			);
		}


		public IQueryable<ActivityDto> Select(int userId)
		{
			return
				_running.Select(userId)
			.Union(
				_strength.Select(userId)
			)
			.Union(
				_yoga.Select(userId)
			)
			.Union(
				_cycling.Select(userId)
			)
			.Union(
				_swimming.Select(userId)
			);
		}
	}
}
