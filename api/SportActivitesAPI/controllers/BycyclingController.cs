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
	public class CyclingController : ControllerBase
	{
		private readonly SportsCalendarContext _context;

		public CyclingController(SportsCalendarContext context)
		{
			_context = context;
		}

		[HttpPost]
		public async Task<IActionResult> Create(CreateCyclingDto dto)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();

			var Cycling = new CyclingExercise
			{
				Date = dto.Date,
				GoalType = dto.GoalType,
				TargetDistanceKm = dto.TargetDistanceKm,
				TargetDurationMinutes = dto.TargetDurationMinutes,
				Description = dto.Description

			};

			_context.CyclingExercises.Add(Cycling);
			await _context.SaveChangesAsync();

			var userActivity = new UserActivity
			{
				UserId = dto.UserId,
				ActivityType = ActivityType.Cycling,
				ActivityId = Cycling.Id
			};

			_context.UserActivities.Add(userActivity);
			await _context.SaveChangesAsync();

			await transaction.CommitAsync();

			return Ok(Cycling);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> Get(int id)
		{
			var result = await _context.CyclingExercises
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
		public async Task<IActionResult> Update(int id, UpdateCyclingDto dto)
		{
			var Cycling = await _context.CyclingExercises
				.FirstOrDefaultAsync(x => x.Id == id);
			if (Cycling == null)
				return NotFound();
			Cycling.ActualDistanceKm = dto.ActualDistanceKm;
			Cycling.TargetDistanceKm = dto.TargetDistanceKm;
			Cycling.ActualDurationMinutes = dto.ActualDurationMinutes;
			Cycling.TargetDurationMinutes = dto.TargetDurationMinutes;
			Cycling.Description = dto.Description;

			await _context.SaveChangesAsync();
			return Ok(Cycling);
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();

			var Cycling = await _context.CyclingExercises
				.FirstOrDefaultAsync(x => x.Id == id);

			if (Cycling == null)
				return NotFound();

			var userActivity = await _context.UserActivities
				.FirstOrDefaultAsync(x =>
					x.ActivityId == id &&
					x.ActivityType == ActivityType.Cycling);

			if (userActivity != null)
				_context.UserActivities.Remove(userActivity);

			_context.CyclingExercises.Remove(Cycling);

			await _context.SaveChangesAsync();
			await transaction.CommitAsync();

			return Ok();
		}
	}
}
