using MongoDB.Driver;
using Traningsbok.Models;
using Traningsbok.Services;

namespace Traningsbok.Data;

public class MongoWorkoutRepository : IWorkoutRepository
{
    private readonly IMongoCollection<Workout> _workouts;
    private readonly IMongoCollection<Athlete> _athletes;
    private readonly IMongoCollection<TrainingType> _trainingTypes;
    private readonly IMongoCollection<WeeklyGoal> _weeklyGoals;
    private readonly IMongoCollection<GoalNotification> _goalNotifications;
    private readonly IMongoCollection<Counter> _counters;

    public MongoWorkoutRepository(string connectionString)
    {
        var mongoUrl = MongoUrl.Create(connectionString);
        string? databaseName = mongoUrl.DatabaseName;

        // Databasnamnet måste anges så att rätt databas används.
        if (string.IsNullOrWhiteSpace(databaseName))
        {
            throw new ArgumentException(
                "Databasnamn saknas i anslutningsinställningen.");
        }

        var client = new MongoClient(mongoUrl);
        var database = client.GetDatabase(databaseName);

        _workouts = database.GetCollection<Workout>("workouts");
        _athletes = database.GetCollection<Athlete>("athletes");
        _trainingTypes = database.GetCollection<TrainingType>("trainingTypes");
        _weeklyGoals = database.GetCollection<WeeklyGoal>("weeklyGoals");
        _goalNotifications = database.GetCollection<GoalNotification>("goalNotifications");
        _counters = database.GetCollection<Counter>("counters");
        Seed();
    }

    // ID-generering

    // Räknaren sparas i databasen för att undvika
    // återanvändning av ID efter borttagning och omstart.
    private int GetNextId(string collectionName)
    {
        var filter = Builders<Counter>.Filter
            .Eq(c => c.Id, collectionName);

        var update = Builders<Counter>.Update
            .Inc(c => c.Sequence, 1);

        var options = new FindOneAndUpdateOptions<Counter>
        {
            IsUpsert = true,
            ReturnDocument = ReturnDocument.After
        };

        var counter = _counters.FindOneAndUpdate(
            filter, update, options);

        return counter.Sequence;
    }

    // Utövare

    public List<Athlete> GetAllAthletes()
    {
        return _athletes.Find(a => true).ToList();
    }

    public Athlete? GetAthlete(int id)
    {
        return _athletes.Find(a => a.Id == id)
            .FirstOrDefault();
    }

    public void AddAthlete(Athlete athlete)
    {
        if (_athletes.CountDocuments(a => true) >= Athlete.MaxCount)
        {
            throw new ArgumentException(
                $"Det får finnas max {Athlete.MaxCount} utövare.");
        }

        athlete.Id = GetNextId("athletes");
        _athletes.InsertOne(athlete);
    }

    // Träningstyper

    public List<TrainingType> GetAllTrainingTypes()
    {
        return _trainingTypes.Find(t => true).ToList();
    }

    public TrainingType? GetTrainingType(int id)
    {
        return _trainingTypes.Find(t => t.Id == id)
            .FirstOrDefault();
    }

    public void AddTrainingType(TrainingType trainingType)
    {
        trainingType.Id = GetNextId("trainingTypes");
        _trainingTypes.InsertOne(trainingType);
    }

    public void DeleteTrainingType(int id)
    {
        _trainingTypes.DeleteOne(t => t.Id == id);
    }

    // Träningspass och övningar

    public List<Workout> GetAllWorkouts()
    {
        return _workouts.Find(w => true)
            .SortBy(w => w.Date)
            .ToList();
    }

    public Workout? GetWorkout(int id)
    {
        return _workouts.Find(w => w.Id == id)
            .FirstOrDefault();
    }

    public void AddWorkout(Workout workout)
    {
        workout.Id = GetNextId("workouts");

        foreach (var exercise in workout.Exercises)
        {
            exercise.Id = GetNextId("exercises");
        }

        _workouts.InsertOne(workout);
    }

    public void DeleteWorkout(int id)
    {
        _workouts.DeleteOne(w => w.Id == id);
    }

    public void UpdateWorkout(Workout workout)
    {
        var result = _workouts.ReplaceOne(
            w => w.Id == workout.Id, workout);

        if (result.MatchedCount == 0)
        {
            throw new ArgumentException(
                "Träningspasset finns inte.");
        }
    }

    public void AddExercise(int workoutId, Exercise exercise)
    {
        exercise.Id = GetNextId("exercises");

        // Övningen läggs direkt i träningspassets lista
        // utan att hela dokumentet behöver ersättas.
        var update = Builders<Workout>.Update
            .Push(w => w.Exercises, exercise);

        var result = _workouts.UpdateOne(
            w => w.Id == workoutId, update);

        if (result.MatchedCount == 0)
        {
            throw new ArgumentException(
                "Träningspasset finns inte.");
        }
    }

    // Veckomål

    public List<WeeklyGoal> GetAllWeeklyGoals()
    {
        return _weeklyGoals.Find(g => true).ToList();
    }

    public WeeklyGoal? GetWeeklyGoal(
        int athleteId, int trainingTypeId)
    {
        return _weeklyGoals.Find(g =>
            g.AthleteId == athleteId &&
            g.TrainingTypeId == trainingTypeId)
            .FirstOrDefault();
    }

    public void SaveWeeklyGoal(WeeklyGoal goal)
    {
        var existingGoal = GetWeeklyGoal(
            goal.AthleteId, goal.TrainingTypeId);

        // Ett befintligt mål uppdateras istället för
        // att skapa flera mål för samma utövare och typ.
        if (existingGoal == null)
        {
            goal.Id = GetNextId("weeklyGoals");
            _weeklyGoals.InsertOne(goal);
        }
        else
        {
            goal.Id = existingGoal.Id;

            _weeklyGoals.ReplaceOne(
                g => g.Id == goal.Id, goal);
        }
    }

    public void DeleteWeeklyGoal(int id)
    {
        _weeklyGoals.DeleteOne(g => g.Id == id);
    }

    // Målmeddelanden

    public List<GoalNotification> GetAllGoalNotifications()
    {
        return _goalNotifications.Find(n => true).ToList();
    }

    public void AddGoalNotification(GoalNotification notification)
    {
        notification.Id = GetNextId("goalNotifications");
        _goalNotifications.InsertOne(notification);
    }

    public void DeleteGoalNotifications(int weeklyGoalId)
    {
        _goalNotifications.DeleteMany(
            n => n.WeeklyGoalId == weeklyGoalId);
    }

    public List<Workout> GetWorkoutsByTrainingType(int trainingTypeId)
    {
        return _workouts.Find(w => w.TrainingTypeId == trainingTypeId)
            .SortBy(w => w.Date)
            .ToList();
    }

    public List<Workout> GetWorkoutsByAthlete(int athleteId)
    {
        return _workouts.Find(w => w.AthleteId == athleteId)
            .SortBy(w => w.Date)
            .ToList();
    }

    public List<Workout> GetWorkoutsByWeek(
        int athleteId, DateOnly start, DateOnly end,
        int? trainingTypeId = null)
    {
        var filter = Builders<Workout>.Filter.Where(w =>
            w.AthleteId == athleteId &&
            w.Date >= start &&
            w.Date <= end);

        if (trainingTypeId.HasValue)
        {
            filter &= Builders<Workout>.Filter.Eq(
                w => w.TrainingTypeId, trainingTypeId.Value);
        }

        return _workouts.Find(filter)
            .SortBy(w => w.Date)
            .ToList();
    }

    public List<WeeklyGoal> GetWeeklyGoalsByTrainingType(int trainingTypeId)
    {
        return _weeklyGoals.Find(g => g.TrainingTypeId == trainingTypeId)
            .ToList();
    }

    public List<WeeklyGoal> GetWeeklyGoalsByAthlete(int athleteId)
    {
        return _weeklyGoals.Find(g => g.AthleteId == athleteId)
            .ToList();
    }

    public bool HasGoalNotification(
        int weeklyGoalId, int year, int week, int threshold)
    {
        return _goalNotifications.Find(n =>
            n.WeeklyGoalId == weeklyGoalId &&
            n.Year == year &&
            n.Week == week &&
            n.ThresholdPercentage >= threshold)
            .Any();
    }

    private void Seed()
    {
        // Befintlig data ska inte skrivas över eller dupliceras.
        if (_athletes.CountDocuments(a => true) > 0 ||
            _trainingTypes.CountDocuments(t => true) > 0 ||
            _workouts.CountDocuments(w => true) > 0 ||
            _weeklyGoals.CountDocuments(g => true) > 0 ||
            _goalNotifications.CountDocuments(n => true) > 0)
        {
            return;
        }

        var athlete = new Athlete
        {
            FirstName = "Kim",
            LastName = "Exempelsson"
        };

        AddAthlete(athlete);

        var strength = new TrainingType { Name = "Styrka" };
        var cardio = new TrainingType { Name = "Kondition" };
        var mobility = new TrainingType { Name = "Rörlighet" };
        var ballSport = new TrainingType { Name = "Bollsport" };

        var other = new TrainingType
        {
            Name = TrainingType.OtherName,
            IsProtected = true
        };

        AddTrainingType(strength);
        AddTrainingType(cardio);
        AddTrainingType(mobility);
        AddTrainingType(ballSport);
        AddTrainingType(other);

        AddWorkout(new Workout
        {
            AthleteId = athlete.Id,
            TrainingTypeId = strength.Id,
            Date = new DateOnly(2026, 11, 12),
            TimeInMinutes = 65,
            Note = "Ben",
            Exercises = new List<Exercise>
            {
                new Exercise
                {
                    Name = "Knäböj",
                    Sets = 3,
                    Reps = 8,
                    Weight = 62.5m
                },
                new Exercise
                {
                    Name = "Marklyft",
                    Sets = 3,
                    Reps = 5,
                    Weight = 80m
                }
            }
        });

        AddWorkout(new Workout
        {
            AthleteId = athlete.Id,
            TrainingTypeId = cardio.Id,
            Date = new DateOnly(2026, 11, 15),
            TimeInMinutes = 30
        });

        AddWorkout(new Workout
        {
            AthleteId = athlete.Id,
            TrainingTypeId = strength.Id,
            Date = new DateOnly(2026, 11, 18),
            TimeInMinutes = 60,
            Exercises = new List<Exercise>
            {
                new Exercise
                {
                    Name = "Knäböj",
                    Sets = 4,
                    Reps = 6,
                    Weight = 65m
                }
            }
        });

        AddWorkout(new Workout
        {
            AthleteId = athlete.Id,
            TrainingTypeId = mobility.Id,
            Date = new DateOnly(2026, 11, 20),
            TimeInMinutes = 20
        });

        SaveWeeklyGoal(new WeeklyGoal
        {
            AthleteId = athlete.Id,
            TrainingTypeId = cardio.Id,
            TargetMinutes = 100
        });
    }
}