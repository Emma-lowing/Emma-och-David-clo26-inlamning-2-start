namespace Traningsbok.Models;

/// <summary>
/// En utövare, den som tränar.
/// </summary>
public class Athlete
{
    public const int MaxCount = 5;

    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";

    public string GetFullName()
    {
        return $"{FirstName} {LastName}".Trim();
    }
}