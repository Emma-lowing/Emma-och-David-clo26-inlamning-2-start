namespace Traningsbok.Services;

public interface IRepositoryFactory
{
    IWorkoutRepository Create(string connectionString);
}