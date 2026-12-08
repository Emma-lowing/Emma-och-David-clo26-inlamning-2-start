# Data

Här finns programmets MongoDB-koppling, repository, Factory och ID-räknare.

| Del | Ansvar |
|---|---|
| MongoWorkoutRepository | Implementerar IWorkoutRepository och hanterar lagring och hämtning av data i MongoDB. |
| RepositoryFactory | Implementerar IRepositoryFactory och skapar ett MongoWorkoutRepository. |
| Counter | Lagrar räknarvärden för generering av heltals-ID. |

## Anslutning och första start

Program.cs läser DB_CONNECTION från user-secrets och skickar inställningen till RepositoryFactory.

MongoWorkoutRepository hämtar databasnamnet från anslutningsinställningen. Databasnamnet måste finnas angivet.

Vid första start mot en tom databas läggs fiktiva exempeldata och standardiserade träningstyper in automatiskt. Collections skapas när data skrivs. Befintliga data skrivs inte över av seedningen.

## Lagring

Utövare, träningspass, träningstyper, veckomål, målmeddelanden och ID-räknare lagras i separata collections. Övningar lagras inbäddade i respekt