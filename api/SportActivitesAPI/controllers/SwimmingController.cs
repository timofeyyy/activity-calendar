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
	public class SwimmingController : ControllerBase
	{
		private readonly SportsCalendarContext _context;

		public SwimmingController(SportsCalendarContext context)
		{
			_context = context;
		}

		[HttpPost]
		public async Task<IActionResult> Create(CreateSwimmingDto dto)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();

			var swimming = new SwimmingExercise
			{
				Date = dto.Date,
				GoalType = dto.GoalType,
				TargetDistanceKm = dto.TargetDistanceKm,
				TargetDurationMinutes = dto.TargetDurationMinutes,
				Description = dto.Description
			};

			_context.SwimmingExercises.Add(swimming);
			await _context.SaveChangesAsync();

			var userActivity = new UserActivity
			{
				UserId = dto.UserId,
				ActivityType = ActivityType.Swimming,
				ActivityId = swimming.Id
			};

			_context.UserActivities.Add(userActivity);
			await _context.SaveChangesAsync();

			await transaction.CommitAsync();

			return Ok(swimming);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> Get(int id)
		{
			var result = await _context.SwimmingExercises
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
		public async Task<IActionResult> Update(int id, UpdateSwimmingDto dto)
		{
			var swimming = await _context.SwimmingExercises
				.FirstOrDefaultAsync(x => x.Id == id);

			if (swimming == null)
				return NotFound();

			swimming.ActualDistanceKm = dto.ActualDistanceKm;
			swimming.TargetDistanceKm = dto.TargetDistanceKm;
			swimming.ActualDurationMinutes = dto.ActualDurationMinutes;
			swimming.TargetDurationMinutes = dto.TargetDurationMinutes;
			swimming.Description = dto.Description;


			await _context.SaveChangesAsync();

			return Ok(swimming);
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();

			var swimming = await _context.SwimmingExercises
				.FirstOrDefaultAsync(x => x.Id == id);

			if (swimming == null)
				return NotFound();

			var userActivity = await _context.UserActivities
				.FirstOrDefaultAsync(x =>
					x.ActivityId == id &&
					x.ActivityType == ActivityType.Swimming);

			if (userActivity != null)
				_context.UserActivities.Remove(userActivity);

			_context.SwimmingExercises.Remove(swimming);

			await _context.SaveChangesAsync();
			await transaction.CommitAsync();

			return Ok();
		}
	}
}
