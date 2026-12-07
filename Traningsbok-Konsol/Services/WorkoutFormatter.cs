
namespace Traningsbok.Services;

/// <summary>
/// Formaterar vikt och träningstid för användargränssnittet.
/// </summary>
public class WorkoutFormatter : IWorkoutFormatter
{
    public string FormatWeight(decimal weight)
    {
        return $"{weight:0.#} kg";
    }

    public string FormatDuration(int minutes)
    {
        if (minutes < 60)
        {
            return $"{minutes} min";
        }

        int hours = minutes / 60;
        int remainingMinutes = minutes % 60;

        return $"{hours} h {remainingMinutes:D2} min";
    }
}
