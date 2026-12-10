namespace Traningsbok.Models;

public class WeeklyGoal
{
    public const int MaxMinutes = 7 * 24 * 60;

    public int Id { get; set; }
    public int AthleteId { get; set; }
    public int TrainingTypeId { get; set; }
    public int TargetMinutes { get; set; }
}