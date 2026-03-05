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
	public class YogaController : ControllerBase
	{
		private readonly SportsCalendarContext _context;

		public YogaController(SportsCalendarContext context)
		{
			_context = context;
		}

		[HttpPost]
		public async Task<IActionResult> Create(CreateYogaDto dto)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();

			var yoga = new YogaExercise
			{
				Date = dto.Date,
				ExerciseName = dto.ExerciseName,
				TargetDurationMinutes = dto.TargetDurationMinutes,
				Description = dto.Description
			};

			_context.YogaExercises.Add(yoga);
			await _context.SaveChangesAsync();

			var userActivity = new UserActivity
			{
				UserId = dto.UserId,
				ActivityType = ActivityType.Yoga,
				ActivityId = yoga.Id
			};

			_context.UserActivities.Add(userActivity);
			await _context.SaveChangesAsync();

			await transaction.CommitAsync();

			return Ok(yoga);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> Get(int id)
		{
			var result = await _context.YogaExercises
				.Where(x => x.Id == id)
				.Select(x => new
				{
					x.Id,
					x.Date,
					x.ExerciseName,
					x.TargetDurationMinutes,
					x.ActualDurationMinutes
				})
				.FirstOrDefaultAsync();

			if (result == null)
				return NotFound();

			return Ok(result);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> Update(int id, UpdateYogaDto dto)
		{
			var yoga = await _context.YogaExercises
				.FirstOrDefaultAsync(x => x.Id == id);

			if (yoga == null)
				return NotFound();

			if (dto.ExerciseName != null)
				yoga.ExerciseName = dto.ExerciseName;

			if (dto.TargetDurationMinutes.HasValue)
				yoga.TargetDurationMinutes = dto.TargetDurationMinutes;

			yoga.ActualDurationMinutes = dto.ActualDurationMinutes;
			yoga.Description = dto.Description;

			await _context.SaveChangesAsync();

			return Ok(yoga);
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();

			var yoga = await _context.YogaExercises
				.FirstOrDefaultAsync(x => x.Id == id);

			if (yoga == null)
				return NotFound();

			var userActivity = await _context.UserActivities
				.FirstOrDefaultAsync(x =>
					x.ActivityId == id &&
					x.ActivityType == ActivityType.Yoga);

			if (userActivity != null)
				_context.UserActivities.Remove(userActivity);

			_context.YogaExercises.Remove(yoga);

			await _context.SaveChangesAsync();
			await transaction.CommitAsync();

			return Ok();
		}
	}
}
