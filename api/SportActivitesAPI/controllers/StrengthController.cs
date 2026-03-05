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
	public class StrengthExercisesController : ControllerBase
	{
		private readonly SportsCalendarContext _context;

		public StrengthExercisesController(SportsCalendarContext context)
		{
			_context = context;
		}

		[HttpPost]
		public async Task<IActionResult> Create(CreateStrengthExercisesDto dto)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();

			var power = new StrengthExercise
			{
				Date = dto.Date,
				ExerciseName = dto.ExerciseName,
				TargetRepetitions = dto.TargetRepetitions,
				Description = dto.Description
			};

			_context.StrengthExercises.Add(power);
			await _context.SaveChangesAsync();

			var userActivity = new UserActivity
			{
				UserId = dto.UserId,
				ActivityType = ActivityType.StrengthExercises,
				ActivityId = power.Id
			};

			_context.UserActivities.Add(userActivity);
			await _context.SaveChangesAsync();

			await transaction.CommitAsync();

			return Ok(power);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> Get(int id)
		{
			var result = await _context.StrengthExercises
				.Where(x => x.Id == id)
				.Select(x => new
				{
					x.Id,
					x.Date,
					x.ExerciseName,
					x.TargetRepetitions,
					x.ActualRepetitions
				})
				.FirstOrDefaultAsync();

			if (result == null)
				return NotFound();

			return Ok(result);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> Update(int id, UpdateStrengthExercisesDto dto)
		{
			var power = await _context.StrengthExercises
				.FirstOrDefaultAsync(x => x.Id == id);

			if (power == null)
				return NotFound();

			if (!string.IsNullOrWhiteSpace(dto.ExerciseName))
				power.ExerciseName = dto.ExerciseName;

			if(dto.TargetRepetitions != null) 
				power.TargetRepetitions = dto.TargetRepetitions;

			power.ActualRepetitions = dto.ActualRepetitions;
			power.Description = dto.Description;


			await _context.SaveChangesAsync();

			return Ok(power);
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();

			var power = await _context.StrengthExercises
				.FirstOrDefaultAsync(x => x.Id == id);

			if (power == null)
				return NotFound();

			var userActivity = await _context.UserActivities
				.FirstOrDefaultAsync(x =>
					x.ActivityId == id &&
					x.ActivityType == ActivityType.StrengthExercises);

			if (userActivity != null)
				_context.UserActivities.Remove(userActivity);

			_context.StrengthExercises.Remove(power);

			await _context.SaveChangesAsync();
			await transaction.CommitAsync();

			return Ok();
		}
	}
}
