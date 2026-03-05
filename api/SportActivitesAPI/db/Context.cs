using Microsoft.EntityFrameworkCore;
using SportActivitesAPI.db.entities;

public class SportsCalendarContext : DbContext
{
	public SportsCalendarContext(DbContextOptions<SportsCalendarContext> options)
		: base(options)
	{
	}

	public DbSet<YogaExercise> YogaExercises { get; set; }
	public DbSet<RunningExercise> RunningExercises { get; set; }
	public DbSet<CyclingExercise> CyclingExercises { get; set; }
	public DbSet<StrengthExercise> StrengthExercises { get; set; }
	public DbSet<SwimmingExercise> SwimmingExercises { get; set; }
	public DbSet<User> Users { get; set; }
	public DbSet<UserActivity> UserActivities { get; set; }
	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		ConfigureYoga(modelBuilder);
		ConfigureRunning(modelBuilder);
		ConfigureCycling(modelBuilder);
		ConfigureStrength(modelBuilder);
		ConfigureStrengthExercises(modelBuilder);
		ConfigureUser(modelBuilder);
		ConfigureUserActivity(modelBuilder);
	}

	private void ConfigureYoga(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<YogaExercise>(entity =>
		{
			entity.HasKey(e => e.Id);

			entity.Property(e => e.ExerciseName)
				  .IsRequired()
				  .HasMaxLength(100);

			entity.HasIndex(e => e.Date);
		});
	}

	private void ConfigureRunning(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<RunningExercise>(entity =>
		{
			entity.HasKey(e => e.Id);

			entity.Property(e => e.GoalType)
				  .HasConversion<int>();

			entity.HasIndex(e => e.Date);
		});
	}

	private void ConfigureCycling(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<CyclingExercise>(entity =>
		{
			entity.HasKey(e => e.Id);

			entity.Property(e => e.GoalType)
				  .HasConversion<int>();

			entity.HasIndex(e => e.Date);
		});
	}

	private void ConfigureStrength(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<StrengthExercise>(entity =>
		{
			entity.HasKey(e => e.Id);

			entity.Property(e => e.ExerciseName)
				  .IsRequired()
				  .HasMaxLength(100);

			entity.HasIndex(e => e.Date);
		});
	}

	private void ConfigureStrengthExercises(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<SwimmingExercise>(entity =>
		{
			entity.HasKey(e => e.Id);

			entity.Property(e => e.GoalType)
				  .HasConversion<int>();

			entity.HasIndex(e => e.Date);
		});
	}

	private void ConfigureUser(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<User>(entity =>
		{
			entity.HasKey(e => e.Id);

			entity.Property(e => e.Email)
				  .IsRequired()
				  .HasMaxLength(150);

			entity.HasIndex(e => e.Email)
				  .IsUnique();
		});
	}

	private void ConfigureUserActivity(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<UserActivity>(entity =>
		{
			entity.HasKey(e => e.Id);

			entity.Property(e => e.ActivityType)
				  .HasConversion<int>();

			entity.HasOne(e => e.User)
				  .WithMany(u => u.Activities)
				  .HasForeignKey(e => e.UserId)
				  .OnDelete(DeleteBehavior.Cascade);

			entity.HasIndex(e => new { e.UserId, e.ActivityType });
		});
	}
}