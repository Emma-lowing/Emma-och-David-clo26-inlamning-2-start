using Traningsbok.Models;

namespace Traningsbok.Services;

public interface IWorkoutRepository
{
    // Workouts
    List<Workout> GetAllWorkouts();
    List<Workout> GetWorkoutsByTrainingType(int trainingTypeId);
    List<Workout> GetWorkoutsByAthlete(int athleteId);
    List<Workout> GetWorkoutsByWeek(
        int athleteId, DateOnly start, DateOnly end,
        int? trainingTypeId = null);

    Workout? GetWorkout(int id);
    void AddWorkout(Workout workout);
    void DeleteWorkout(int id);
    void UpdateWorkout(Workout workout);
    void AddExercise(int workoutId, Exercise exercise);

    // Athletes
    List<Athlete> GetAllAthletes();
    Athlete? GetAthlete(int id);
    void AddAthlete(Athlete athlete);

    // Training types
    List<TrainingType> GetAllTrainingTypes();
    TrainingType? GetTrainingType(int id);
    void AddTrainingType(TrainingType trainingType);
    void DeleteTrainingType(int id);

    // Weekly goals
    List<WeeklyGoal> GetAllWeeklyGoals();
    List<WeeklyGoal> GetWeeklyGoalsByTrainingType(int trainingTypeId);
    List<WeeklyGoal> GetWeeklyGoalsByAthlete(int athleteId);
    WeeklyGoal? GetWeeklyGoal(int athleteId, int trainingTypeId);
    void SaveWeeklyGoal(WeeklyGoal goal);
    void DeleteWeeklyGoal(int id);

    // Goal notifications
    List<GoalNotification> GetAllGoalNotifications();
    bool HasGoalNotification(
        int weeklyGoalId, int year, int week, int threshold);
    void AddGoalNotification(GoalNotification notification);
    void DeleteGoalNotifications(int weeklyGoalId);
}