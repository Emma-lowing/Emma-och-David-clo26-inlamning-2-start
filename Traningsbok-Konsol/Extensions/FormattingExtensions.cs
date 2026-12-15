using System.Globalization;

namespace Traningsbok.Extensions;

public static class FormattingExtensions
{
    public static string ToTrainingTime(this int minutes)
    {
        return ((long)minutes).ToTrainingTime();
    }

    public static string ToTrainingTime(this long minutes)
    {
        if (minutes < 60)
        {
            return $"{minutes} min";
        }

        return $"{minutes / 60} h {minutes % 60:00} min";
    }

    public static string ToWeightText(this decimal weight)
    {
        return weight.ToString("F1", CultureInfo.GetCultureInfo("sv-SE")) + " kg";
    }
}