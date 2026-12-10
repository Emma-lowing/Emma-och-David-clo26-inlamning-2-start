namespace Traningsbok.Models;

/// <summary>
/// En träningstyp, till exempel "Styrka" eller "Kondition".
/// </summary>
public class TrainingType
{
    public const string OtherName = "Övrigt";

    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool IsProtected { get; set; }
}