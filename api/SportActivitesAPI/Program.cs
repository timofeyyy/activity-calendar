using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SportActivitesAPI.db.entities;
using SportActivitesAPI.services;
using System;
using System.ComponentModel;




var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("constr");

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<SportsCalendarContext>(options =>
	options.UseSqlServer(connectionString));
builder.Services.AddCors();


builder.Services.AddScoped<YogaService>();
builder.Services.AddScoped<StrengthExercisesService>();
builder.Services.AddScoped<RunningService>();
builder.Services.AddScoped<SwimmingService>();
builder.Services.AddScoped<CyclingService>();
builder.Services.AddScoped<UserActivityService>();



builder.Services.AddCors(options =>
{
	options.AddDefaultPolicy(policy =>
	{
		policy
		.WithOrigins("*")
		.AllowAnyMethod()
		.AllowAnyHeader();
	});
});


var app = builder.Build();
app.MapControllers();
app.UseCors();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
	options.SwaggerEndpoint("/swagger/v1/swagger.json", "api");
});
//using (var scope = app.Services.CreateScope())
//{
//	var context = scope.ServiceProvider
//		.GetRequiredService<SportsCalendarContext>();

//	await TestDataInitializer.RunAsync(context);
//}

//app.MapGet("/", () => "Hello World!");





app.Run();
//Server = tcp:127.0.0.1,1433; Initial Catalog = ComponentDB; Persist Security Info=False; User ID = Тимофей; Password = HsIF & I9$% AW * hd7$!% xA!7d!6H &% A2r#6Tf3UQw8HDA50Ep558;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Connection Timeout=30;