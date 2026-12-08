using Traningsbok.Models;

namespace Traningsbok.Services;

/// <summary>
/// Hanterar träningstyper och individuella veckomål.
/// </summary>
public class TrainingTypeService : ITrainingTypeService
{
    private readonly IWorkoutRepository _repository;

    public TrainingTypeService(IWorkoutRepository repository)
    {
        _repository = repository;
    }

    public List<TrainingType> GetAll()
        => _repository.GetAllTrainingTypes();

    public void Add(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Träningstypens namn får inte vara tomt.");
        }

        name = name.Trim();

        if (_repository.GetAllTrainingTypes()
            .Any(t => string.Equals(t.Name, name,
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException("Träningstypen finns redan.");
        }

        var trainingType = new TrainingType
        {
            Name = name,
            IsProtected = false
        };

        _repository.AddTrainingType(trainingType);
    }

    public void Delete(int trainingTypeId)
    {
        TrainingType? trainingType = _repository.GetTrainingType(trainingTypeId);

        if (trainingType is null)
        {
            throw new ArgumentException("Träningstypen finns inte.");
        }

        if (trainingType.IsProtected)
        {
            throw new ArgumentException("Den här träningstypen får inte tas bort.");
        }

        TrainingType? otherType = _repository.GetAllTrainingTypes()
            .FirstOrDefault(t => t.Name == "Övrigt" && t.IsProtected);

        if (otherType is null)
        {
            throw new InvalidOperationException("Träningstypen Övrigt saknas.");
        }

        // Flytta berörda träningspass till Övrigt.
        var workouts = _repository.GetAllWorkouts()
            .Where(w => w.TrainingTypeId == trainingTypeId)
            .ToList();

        foreach (Workout workout in workouts)
        {
            workout.TrainingTypeId = otherType.Id;
            _repository.UpdateWorkout(workout);
        }

        // Ta bort tillhörande veckomål och målmeddelanden.
        var goals = _repository.GetAllWeeklyGoals()
            .Where(g => g.TrainingTypeId == trainingTypeId)
            .ToList();

        foreach (WeeklyGoal goal in goals)
        {
            _repository.DeleteGoalNotifications(goal.Id);
            _repository.DeleteWeeklyGoal(goal.Id);
        }

        _repository.DeleteTrainingType(trainingTypeId);
    }

    public void SetWeeklyGoal(int athleteId, int trainingTypeId, int minutes)
    {
        if (minutes < 1 || minutes > 10080)
        {
            throw new ArgumentException("Veckomålet måste vara mellan 1 och 10080 minuter.");
        }

        if (_repository.GetAthlete(athleteId) == null)
        {
            throw new ArgumentException("Utövaren finns inte.");
        }

        if (_repository.GetTrainingType(trainingTypeId) == null)
        {
            throw new ArgumentException("Träningstypen finns inte.");
        }

        var goal = new WeeklyGoal
        {
            AthleteId = athleteId,
            TrainingTypeId = trainingTypeId,
            TargetMinutes = minutes
        };

        _repository.SaveWeeklyGoal(goal);
    }
}