using Traningsbok.Extensions;

namespace Traningsbok.Services;

/// <summary>
/// Formaterar vikt och träningstid på ett enhetligt sätt.
/// </summary>
public class WorkoutFormatter : IWorkoutFormatter
{
    public string FormatWeight(decimal weight) => weight.ToWeightText();

    public string FormatDuration(long minutes) => minutes.ToTrainingTime();
}