
namespace Traningsbok.Models;

/// <summary>
/// Ett träningspass med tillhörande övningar.
/// </summary>
public class Workout
{
    public const int MaxMinutes = 24 * 60;
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public int TrainingTypeId { get; set; }
    public List<Exercise> Exercises { get; set; } = new();
    public int TimeInMinutes { get; set; }
    public string? Note { get; set; }
    public int AthleteId { get; set; }

}
