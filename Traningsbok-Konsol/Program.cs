// Startpunkt för Traningsbok (konsol). Här kopplas alla delar ihop, och sedan startar menyn.
using System.Globalization;
using System.Text;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Traningsbok.Services;
using Traningsbok.UI;
using Traningsbok.Data;

// Svenska tecken och svenskt talformat (62,5 i stället för 62.5).
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("sv-SE");
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("sv-SE");

// Connectionstring läses från user-secrets, aldrig från koden.
var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

string? connectionString = config["DB_CONNECTION"];
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("DB_CONNECTION saknas i user-secrets.");
    return;
}

// Factory ansvarar för att skapa vår repository.
IRepositoryFactory factory = new RepositoryFactory();
IWorkoutRepository repository;

// Anslutning och seedning måste lyckas innan menyerna startas.
try
{
    repository = factory.Create(connectionString);
}
catch (ArgumentException)
{
    Console.WriteLine(
        "Databasinställningen är ogiltig. Kontrollera att DB_CONNECTION " +
        "i user-secrets innehåller en giltig anslutning och ett databasnamn.");
    return;
}
catch (FormatException)
{
    Console.WriteLine(
        "Databasinställningen har fel format. Kontrollera DB_CONNECTION " +
        "i user-secrets.");
    return;
}
catch (TimeoutException)
{
    Console.WriteLine(
        "Kunde inte ansluta till databasen. Kontrollera att MongoDB " +
        "är startad och att anslutningsinställningen är korrekt.");
    return;
}
catch (MongoException)
{
    Console.WriteLine(
        "Ett databasfel inträffade när programmet startades. " +
        "Kontrollera databasanslutningen och försök igen.");
    return;
}

var athleteSession = new AthleteSession();
var athleteSelector = new AthleteSelector(repository, athleteSession);

// Skapar programmets tjänster och kopplar dem till repository.
ITrainingTypeService trainingTypes = new TrainingTypeService(repository);
IGoalNotifier goals = new GoalNotifier(repository);
IStatisticsService statistics = new StatisticsService(repository);
IWorkoutFormatter formatter = new WorkoutFormatter();

var workoutMenu = new WorkoutMenu(repository, trainingTypes, formatter, athleteSession);
// Målmeddelanden kontrolleras automatiskt när ett pass har sparats.
workoutMenu.WorkoutSaved += workout =>
{
    foreach (string message in goals.CheckGoals(workout))
    {
        ConsoleInput.WriteWarning(message);
    }
};
var trainingTypeMenu = new TrainingTypeMenu(trainingTypes, athleteSession);

var statisticsMenu = new StatisticsMenu(statistics, formatter, athleteSession);

Console.WriteLine("Välkommen till Träningsbok!");

new Menu("Träningsbok", exitLabel: "Avsluta",
    statusText: athleteSelector.GetActiveAthleteText)
    .Add("1", "Lista pass", workoutMenu.ListWorkouts)
    .Add("2", "Lägg till pass", workoutMenu.AddWorkout)
    .Add("3", "Lägg till övning till ett pass", workoutMenu.AddExercise)
    .Add("4", "Visa statistik för en övning", statisticsMenu.ShowExerciseStats)
    .Add("5", "Lägg till utövare", workoutMenu.AddAthlete)
    .Add("6", "Lista utövare", workoutMenu.ListAthletes)
    .Add("7", "Visa ett pass", workoutMenu.ShowWorkout)
    .Add("8", "Ta bort pass", workoutMenu.DeleteWorkout)
    .Add("9", "Träningstyper och veckomål", trainingTypeMenu.Run)
    .Add("10", "Veckoöversikt", statisticsMenu.ShowWeekOverview)
    .Add("11", "Byt aktiv utövare", athleteSelector.SelectAthlete)
    .Run();

Console.WriteLine("Hej då!");