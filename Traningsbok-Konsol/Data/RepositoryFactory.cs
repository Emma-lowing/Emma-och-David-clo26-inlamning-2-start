using Traningsbok.Services;

namespace Traningsbok.Data;

public class RepositoryFactory : IRepositoryFactory
{
    public IWorkoutRepository Create(string connectionString)
    {
        return new MongoWorkoutRepository(connectionString);
    }
}