using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportActivitesAPI.db.entities;
using SportActivitesAPI.deps.dto;
using SportActivitesAPI.deps.enums;

namespace SportActivitesAPI.controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class RunningController : ControllerBase
	{
		private readonly SportsCalendarContext _context;

		public RunningController(SportsCalendarContext context)
		{
			_context = context;
		}

		[HttpPost]
		public async Task<IActionResult> Create(CreateRunningDto dto)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();

			var running = new RunningExercise
			{
				Date = dto.Date,
				GoalType = dto.GoalType,
				TargetDistanceKm = dto.TargetDistanceKm,
				TargetDurationMinutes = dto.TargetDurationMinutes,
				Description = dto.Description
			};

			_context.RunningExercises.Add(running);
			await _context.SaveChangesAsync();

			var userActivity = new UserActivity
			{
				UserId = dto.UserId,
				ActivityType = ActivityType.Running,
				ActivityId = running.Id
			};

			_context.UserActivities.Add(userActivity);
			await _context.SaveChangesAsync();

			await transaction.CommitAsync();

			return Ok(running);
		}
		[HttpGet("{id}")]
		public async Task<IActionResult> Get(int id)
		{
			var result = await _context.RunningExercises
				.Where(x => x.Id == id)
				.Select(x => new
				{
					x.Id,
					x.Date,
					x.GoalType,
					x.TargetDistanceKm,
					x.TargetDurationMinutes,
					x.ActualDistanceKm,
					x.ActualDurationMinutes
				})
				.FirstOrDefaultAsync();

			if (result == null)
				return NotFound();

			return Ok(result);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> Update(int id, UpdateRunningDto dto)
		{
			var running = await _context.RunningExercises
				.FirstOrDefaultAsync(x => x.Id == id);

			if (running == null)
				return NotFound();

			running.ActualDistanceKm = dto.ActualDistanceKm;
			running.TargetDistanceKm = dto.TargetDistanceKm;
			running.ActualDurationMinutes = dto.ActualDurationMinutes;
			running.TargetDurationMinutes = dto.TargetDurationMinutes;
			running.Description = dto.Description;



			await _context.SaveChangesAsync();

			return Ok(running);
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();

			var running = await _context.RunningExercises
				.FirstOrDefaultAsync(x => x.Id == id);

			if (running == null)
				return NotFound();

			var userActivity = await _context.UserActivities
				.FirstOrDefaultAsync(x =>
					x.ActivityId == id &&
					x.ActivityType == ActivityType.Running);

			if (userActivity != null)
				_context.UserActivities.Remove(userActivity);

			_context.RunningExercises.Remove(running);

			await _context.SaveChangesAsync();
			await transaction.CommitAsync();

			return Ok();
		}
	}
}
