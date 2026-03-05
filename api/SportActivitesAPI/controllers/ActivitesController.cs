using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Extensions;
using SportActivitesAPI.db.entities;
using SportActivitesAPI.deps.dto;
using SportActivitesAPI.deps.enums;
using SportActivitesAPI.services;

namespace SportActivitesAPI.controllers
{

	[ApiController]
	[Route("api/[controller]")]
	public class UserActivitiesController : ControllerBase
	{
		private readonly SportsCalendarContext _context;
		private readonly UserActivityService _userActivity;

		public UserActivitiesController(SportsCalendarContext context, UserActivityService userActivity)
		{
			_context = context;
			_userActivity = userActivity;
		}

		

		[HttpGet("{userId}")]
		public async Task<IActionResult> SelectAll(int userId)
		{
			var userActivity = await _context.UserActivities.Where(ua => ua.UserId == userId).ToListAsync();
			return Ok(userActivity);
		}

		[HttpGet("{userId:int}/{date:datetime}")]
		public async Task<IActionResult> GetDashboardByDate(int userId, DateTime date)
		{
			var start = date.Date;
			var end = start.AddDays(1);
			var dashboardQuery = _userActivity.SelectByDate(userId, start, end);

			var activities = await dashboardQuery.ToListAsync();

			return Ok(activities);
		}


		[HttpGet("{userId:int}")]
		public async Task<IActionResult> GetDashboard(int userId)
		{
			var dashboardQuery = _userActivity.Select(userId);

			var activities = await dashboardQuery.ToListAsync();

			return Ok(activities);
		}

		[HttpGet("activity-types")]
		public IActionResult GetActivityTypes()
		{
			//var types = Enum.GetValues(typeof(ActivityType))
			//	.Cast<ActivityType>()
			//	.Select(t => new
			//	{
			//		Id = (int)t,
			//		Name = t.ToString()
			//	})
			//	.ToList();

			var types = Enum.GetValues<ActivityType>()
		   .Select(t => new
		   {
			   Id = (int)t,
			   Alias = t.GetDisplayName(),
			   Name = t.ToString()
		   });

			return Ok(types);
		}
	}
}
