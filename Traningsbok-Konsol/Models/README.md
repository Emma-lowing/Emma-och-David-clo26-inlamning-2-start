# Models

Här finns programmets datamodeller och beräknade statistikresultat.

| Modell | Användning |
|---|---|
| Athlete | Identifierar en utövare. |
| Workout | Innehåller datum, träningstyp, längd, valfri anteckning, utövare och övningar. |
| Exercise | Innehåller övningens namn, set, reps och vikt. Lagras inbäddad i ett träningspass. |
| TrainingType | Representerar en träningstyp och anger om den är skyddad från borttagning. |
| WeeklyGoal | Anger ett återkommande veckomål i minuter för en utövare och träningstyp. |
| GoalNotification | Registrerar vilken målgräns som har meddelats för ett mål, ISO-år och veckonummer. |
| WeekOverview | Samlar en veckas antal pass, totala träningstid och tid per träningstyp. |
| TrainingTypeMinutes | Innehåller träningstid, eventuellt veckomål och beräknad måluppfyllelse för en träningstyp. |
| ExerciseStats | Innehåller högsta vikt och totalt antal set för en vald övning. |

WeekOverview, TrainingTypeMinutes och ExerciseStats beräknas från sparade data och lagras inte som separata dokument.

Relationer, UML-diagram och motiveringar för fälten finns i [repots README](../../README.md).