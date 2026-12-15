using System.Globalization;
using Traningsbok.Extensions;
using Traningsbok.Models;

namespace Traningsbok.Services;

/// <summary>
/// Beräknar veckoöversikt och övningsstatistik
/// utifrån utövarens registrerade träningspass.
/// </summary>
public class StatisticsService : IStatisticsService
{
    private readonly IWorkoutRepository _repository;

    public StatisticsService(IWorkoutRepository repository)
    {
        _repository = repository;
    }

    // ISOWeek används för att hantera veckor och årsskiften korrekt.
    // Veckan räknas från måndag till söndag.
    public WeekOverview GetWeekOverview(int athleteId, int year, int weekNumber)
    {
        if (weekNumber < 1 || weekNumber > ISOWeek.GetWeeksInYear(year))
        {
            throw new ArgumentException("Veckonumret är ogiltigt för det valda året.");
        }

        DateOnly date = DateOnly.FromDateTime(
            ISOWeek.ToDateTime(year, weekNumber, DayOfWeek.Monday));

        DateOnly start = date.StartOfWeek();
        DateOnly end = date.EndOfWeek();

        var workouts = _repository.GetWorkoutsByWeek(athleteId, start, end);
        var weeklyGoals = _repository.GetWeeklyGoalsByAthlete(athleteId);

        var minutesPerType = _repository.GetAllTrainingTypes()
            .Select(type => new TrainingTypeMinutes
            {
                TrainingTypeName = type.Name,

                Minutes = workouts
            .Where(w => w.TrainingTypeId == type.Id)
            .Sum(w => (long)w.TimeInMinutes),

                GoalMinutes = weeklyGoals
            .FirstOrDefault(g => g.TrainingTypeId == type.Id)?.TargetMinutes
            })
            .Where(row => row.Minutes > 0 || row.GoalMinutes.HasValue)
            .ToList();



        return new WeekOverview
        {
            Year = year,
            Week = weekNumber,
            WorkoutCount = workouts.Count,
            TotalMinutes = workouts.Sum(w => (long)w.TimeInMinutes),
            MinutesPerType = minutesPerType
        };
    }

    public ExerciseStats GetExerciseStats(int athleteId, string exerciseName)
    {
        var exercises = _repository.GetWorkoutsByAthlete(athleteId)
            .SelectMany(w => w.Exercises)
            .Where(e => string.Equals(e.Name, exerciseName,
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        // Undviker exception när det saknas övningar.
        (decimal MaxWeight, int TotalSets) result = exercises.Count == 0
            ? (0m, 0)
            : (exercises.Max(e => e.Weight), exercises.Sum(e => e.Sets));

        return new ExerciseStats
        {
            ExerciseName = exerciseName,
            MaxWeight = result.MaxWeight,
            TotalSets = result.TotalSets
        };
    }
}