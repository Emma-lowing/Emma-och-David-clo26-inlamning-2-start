using Traningsbok.Models;
using System.Globalization;
using Traningsbok.Extensions;
namespace Traningsbok.Services;

/// <summary>
/// Ska byggas av er. CheckGoals kastar NotImplementedException, och menyn visar då
/// "Inte implementerat ännu" direkt efter att passet har sparats.
/// </summary>
public class GoalNotifier : IGoalNotifier
{
    private readonly IWorkoutRepository _repository;

    public GoalNotifier(IWorkoutRepository repository)
    {
        _repository = repository;
    }
    // Du behöver bygga ut detta mer: räkna ihop veckans minuter för passets träningstyp,
    // och returnera ett meddelande vid 80 % och ett annat vid 100 % av veckomålet.
    // Samma 80 %-meddelande får inte visas igen förrän veckan byts (önskemål 4).
    // Här passar till exempel mönstret Observer.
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

        int totalMinutes = _repository.GetAllWorkouts()
            .Where(w => w.AthleteId == workout.AthleteId
                && w.TrainingTypeId == workout.TrainingTypeId
                && w.Date >= start
                && w.Date <= end)
            .Sum(w => w.TimeInMinutes);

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
