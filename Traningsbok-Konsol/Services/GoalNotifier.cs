using Traningsbok.Models;
using System.Globalization;
using Traningsbok.Extensions;

namespace Traningsbok.Services;

/// <summary>
/// Kontrollerar veckomål och skapar målmeddelanden vid 80 och 100 procent.
/// Sparar skickade målmeddelanden för att undvika upprepningar samma vecka.
/// </summary>
public class GoalNotifier : IGoalNotifier
{
    private readonly IWorkoutRepository _repository;

    public GoalNotifier(IWorkoutRepository repository)
    {
        _repository = repository;
    }

    public List<string> CheckGoals(Workout workout)
    {
        var messages = new List<string>();

        var goal = _repository.GetWeeklyGoal(
            workout.AthleteId, workout.TrainingTypeId);

        if (goal is null || goal.TargetMinutes <= 0)
        {
            return messages;
        }

        DateOnly start = workout.Date.StartOfWeek();
        DateOnly end = workout.Date.EndOfWeek();

        int year = ISOWeek.GetYear(workout.Date.ToDateTime(TimeOnly.MinValue));
        int week = ISOWeek.GetWeekOfYear(workout.Date.ToDateTime(TimeOnly.MinValue));

        long totalMinutes = _repository.GetAllWorkouts()
            .Where(w => w.AthleteId == workout.AthleteId
                && w.TrainingTypeId == workout.TrainingTypeId
                && w.Date >= start
                && w.Date <= end)
            .Sum(w => (long)w.TimeInMinutes);

        double percentage = (double)totalMinutes / goal.TargetMinutes * 100;

        int threshold = percentage switch
        {
            >= 100 => 100,
            >= 80 => 80,
            _ => 0
        };

        if (threshold == 0)
        {
            return messages;
        }

        bool alreadyNotified = _repository.GetAllGoalNotifications()
            .Any(n => n.WeeklyGoalId == goal.Id
                && n.Year == year
                && n.Week == week
                && n.ThresholdPercentage >= threshold);

        if (alreadyNotified)
        {
            return messages;
        }

        string typeName = _repository
            .GetTrainingType(workout.TrainingTypeId)?.Name ?? "Okänd";

        string message = threshold == 100
            ? $"Grattis! Du har uppnått ditt veckomål för {typeName}!"
            : $"{typeName} är på {percentage:0.##} % av veckomålet.";

        _repository.AddGoalNotification(new GoalNotification
        {
            WeeklyGoalId = goal.Id,
            Year = year,
            Week = week,
            ThresholdPercentage = threshold
        });

        messages.Add(message);

        return messages;
    }
}