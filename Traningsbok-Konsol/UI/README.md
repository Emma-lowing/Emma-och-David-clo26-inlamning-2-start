# UI

Här finns programmets konsolmenyer, inmatningshjälp och val av aktiv utövare.

| Del | Ansvar |
|---|---|
| Menu | Visar menyval, kör vald åtgärd och fångar fel från menyåtgärder. |
| ConsoleInput | Läser och validerar text, tal, datum och bekräftelser. |
| AthleteSelector | Låter användaren välja aktiv utövare och visar vem som är vald. |
| WorkoutMenu | Hanterar användarens inmatning och visning av pass, övningar och utövare. |
| TrainingTypeMenu | Hanterar menyval för träningstyper och veckomål. |
| StatisticsMenu | Visar veckoöversikt och statistik för en vald övning. |

Menyerna använder interface i Services och kommunicerar inte direkt med MongoDB.Driver.

Felaktig inmatning ger ett svenskt meddelande och en ny fråga. Fel från menyåtgärder fångas av Menu. Databasfel vid uppstart hanteras i Program.cs.

När ett träningspass har sparats skickar WorkoutMenu händelsen WorkoutSaved. Program.cs prenumererar på händelsen och anropar GoalNotifier för att kontrollera veckomålen.