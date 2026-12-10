using MongoDB.Driver;
using Traningsbok.Services;

namespace Traningsbok.Data;

public class RepositoryFactory : IRepositoryFactory
{
    public IWorkoutRepository Create(string connectionString)
    {
        try
        {
            return new MongoWorkoutRepository(connectionString);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidOperationException(
                "Databasinställningen är ogiltig. Kontrollera att DB_CONNECTION " +
                "i user-secrets innehåller en giltig anslutning och ett databasnamn.",
                ex);
        }
        catch (FormatException ex)
        {
            throw new InvalidOperationException(
                "Databasinställningen har fel format. Kontrollera DB_CONNECTION " +
                "i user-secrets.",
                ex);
        }
        catch (TimeoutException ex)
        {
            throw new InvalidOperationException(
                "Kunde inte ansluta till databasen. Kontrollera att MongoDB " +
                "är startad och att anslutningsinställningen är korrekt.",
                ex);
        }
        catch (MongoException ex)
        {
            throw new InvalidOperationException(
                "Ett databasfel inträffade när programmet startades. " +
                "Kontrollera databasanslutningen och försök igen.",
                ex);
        }
    }
}