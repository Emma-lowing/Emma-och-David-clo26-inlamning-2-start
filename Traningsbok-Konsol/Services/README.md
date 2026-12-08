# Services

Här finns interface och tjänster som används av programmets menyer.

| Del | Ansvar |
|---|---|
| IWorkoutRepository | Beskriver operationer för lagring och hämtning av programmets data. Implementeras av MongoWorkoutRepository i Data. |
| TrainingTypeService | Hanterar egna träningstyper, skydd för Övrigt och individuella veckomål. |
| StatisticsService | Beräknar veckoöversikt och övningsstatistik från sparade träningspass. |
| GoalNotifier | Kontrollerar veckomål och sparar meddelandestatus för att undvika upprepningar samma vecka. |
| WorkoutFormatter | Använder gemensamma extension methods för formatering av vikt och träningstid. |
| AthleteSession | Håller reda på vilken utövare som är aktiv. |
| IRepositoryFactory | Beskriver skapandet av repositoryt. Implementeras av RepositoryFactory i Data. |

Tjänster som behöver lagrade data använder IWorkoutRepository och känner inte till MongoDB:s collections.

InMemoryWorkoutRepository finns kvar som tidigare utvecklingsstöd. Programmet använder MongoWorkoutRepository för permanent lagring.