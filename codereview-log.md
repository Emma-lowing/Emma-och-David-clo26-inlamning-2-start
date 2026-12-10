# Codereview-logg

> Granskaren skriver in vad hen hittar. Gruppen skriver in hur varje sak lösts och vem som kontrollerade det.
> Ingen fix är klar förrän den står här.

## Granskningar

| Datum | Granskare | Granskad grupp | Beslut | Godkänd av gruppen (datum) |
|-------|-----------|----------------|--------|----------------------------|
| 2026-12-08 | MM | Demma (Emma och David) | Ändring begärd: R1 och R2 | |

## Ärenden

Ett ärende per fynd: `R1`, `R2`, och så vidare. Fortsätt numreringen vid nästa granskning.

| ID | Datum | Typ | Hittad av | Steg för att återskapa | Förväntat | Faktiskt | Status | Hur löstes det | Verifierad av |
|----|-------|-----|-----------|------------------------|-----------|----------|--------|----------------|---------------|
| R1 | 2026-12-08 | bugg | MM | 1. Starta programmet. 2. Välj en meny som frågar efter ett tal, till exempel `3` (lägg till övning). 3. Stäng indata (Ctrl+D, eller kör med `printf '11\n1\n3\n' \| dotnet run`). | Programmet avslutas eller slutar fråga | Samma felmeddelande skrivs utan slut (1,5 miljoner rader på 5 sekunder) | öppen | | |
| R2 | 2026-12-08 | bugg | MM | 1. Välj utövare. 2. Lägg till två pass i samma vecka, båda med längden `2147483647`. 3. Visa veckoöversikt för veckan. 4. Starta om och försök igen. | Veckoöversikten visas, eller så nekas orimliga längder vid inmatningen | `Något gick fel: Arithmetic operation resulted in an overflow.` Samma efter omstart | öppen | | |
| R3 | 2026-12-08 | quirk | MM | 1. Lägg till en övning. 2. Skriv vikten `99999999999999999999999`. | Vikten nekas, som set och reps | Övningen sparas och visas som `99999999999999999999999,0 kg` | öppen | | |
| R4 | 2026-12-08 | kodkvalitet | MM | Läst i `UI/Menu.cs` rad 72-75 (ej kört separat, men syns i R2) | Användaren får ett meddelande hen kan förstå | `Något gick fel: <originaltext från undantaget>` | öppen | | |
| R5 | 2026-12-08 | kodkvalitet | MM | Läst i `Program.cs` rad 5 och 58 | `Program.cs` känner inte till vilken databas som används | `MongoException` fångas direkt i `Program.cs` | öppen | | |
| R6 | 2026-12-08 | kodkvalitet | MM | Läst i `GoalNotifier.cs` rad 38, `StatisticsService.cs` rad 35, 51 och 70, `TrainingTypeService.cs` rad 68 (ej kört, ingen stor datamängd) | Databasen gör urvalet | Alla pass hämtas och filtreras i minnet. En fråga per träningstyp i veckoöversikten | öppen | | |
| R7 | 2026-12-08 | kodkvalitet | MM | Läst i `TrainingTypeService.cs` rad 45-89 och `TrainingTypeMenu.cs` rad 53 (ej kört, felläge ej provat) | Borttagning är allt eller inget, och frågan säger allt som händer | Flera separata skrivningar. Frågan nämner inte att veckomål också tas bort | öppen | | |
| R8 | 2026-12-08 | kodkvalitet | MM | Läst: `"Övrigt"` i `TrainingTypeService.cs` rad 60 och i `MongoWorkoutRepository.cs`. `10080` i `TrainingTypeService.cs` rad 94 och `TrainingTypeMenu.cs` rad 75. Max fem utövare i `MongoWorkoutRepository.cs` rad 79 | En regel på ett ställe, i rätt lager | Samma värden på flera ställen. En affärsregel i databaslagret | öppen | | |
| R9 | 2026-12-08 | quirk | MM | 1. Lägg till utövare `Bo` utan efternamn. 2. Lista utövare. | `Bo` | `Bo ` (blanksteg efter), och namnet byggs på tre ställen: `WorkoutMenu.cs` rad 129 och 179, `AthleteSelector.cs` rad 39 | öppen | | |
| R10 | 2026-12-08 | kodkvalitet | MM | Läst: `InMemoryWorkoutRepository.cs` och `MongoWorkoutRepository.cs` rad 237 | Tydligt vad som körs och bara en kopia av seed-datan | Två kopior av seed-datan. InMemory används inte av `Program.cs` | öppen | | |
| R11 | 2026-12-08 | kodkvalitet | MM | Läst i `IWorkoutRepository.cs` (20 metoder, fem sorters data) | Klasser ser bara det de behöver | `GoalNotifier` får tillgång till allt | öppen | | |
| R12 | 2026-12-08 | quirk | MM | 1. Sätt `DB_CONNECTION` till en port där ingen databas lyssnar. 2. Starta programmet. | En text som säger att programmet försöker ansluta | Tomt i cirka 30 sekunder, sedan rätt felmeddelande | öppen | | |
| R13 | 2026-12-08 | dokument | MM | 1. Skriv bokstäver vid "Längd i minuter". 2. Lista ett pass med en övning. 3. Läs `GRUPP.md` rad 56. | Begripligt meddelande, `1 övning` och inga kvarlämnade instruktioner | `Skriv ett heltal mellan 1 och 2147483647.`, `(1 övningar)` och en instruktion ("Antalen ska uppdateras …") i `GRUPP.md` | öppen | | |

**Typer:** bugg (fel enligt kraven), quirk (fungerar men oväntat), krångel (verktyg, miljö, databas), dokument (README, UML, logg), kodkvalitet (SRP, DRY, namn, kommentarer).
**Status:** öppen, löst, accepterat (skriv varför).

## Tester

Miljö: .NET 10 SDK, MongoDB 8.0 i Docker (tom databas, ovanlig port), connectionstring i user-secrets (borttagen efteråt).

| ID | Datum | Vem | Vad testades | Förväntat | Resultat |
|----|-------|-----|--------------|-----------|----------|
| T1 | 2026-12-08 | MM | Första start mot tom databas | Seed körs själv: en utövare, fem träningstyper, fyra pass, ett veckomål | OK |
| T2 | 2026-12-08 | MM | Starta om programmet flera gånger | Data finns kvar, seeden körs inte igen | OK |
| T3 | 2026-12-08 | MM | Story 1: pass 65 min med anteckning "Ben", övning Knäböj 3×8, 62,5 kg, veckoöversikt vecka 46 | Passet sparas, `Styrka: 1 h 05 min` syns | OK |
| T4 | 2026-12-08 | MM | Story 2: pass söndag 15 nov | Ingår i vecka 46, inte i vecka 47 | OK |
| T5 | 2026-12-08 | MM | Story 3: veckomål 100 min. 75 min, sedan +6, +5 och +14 min | Inget, `81 %`, inget, `Grattis` | OK |
| T6 | 2026-12-08 | MM | Story 3 med omstart mellan varje steg (veckomål 120 min: 100, +5, +30, +10) | `83,33 %` en gång, inget, `Grattis` en gång, inget | OK |
| T7 | 2026-12-08 | MM | Story 4: ta bort typ med två pass | Passen ligger kvar under `Övrigt` | OK |
| T8 | 2026-12-08 | MM | Story 5: svara `n`, `x`, `j` | Kvar, ny fråga, borttaget | OK |
| T9 | 2026-12-08 | MM | Story 6: vikt `abc`, `-5` | Meddelande, ny fråga, inget sparas | OK |
| T10 | 2026-12-08 | MM | Önskemål 1: viktformat och tidsformat | `62,5 kg`, `1 h 05 min`, `45 min` | OK |
| T11 | 2026-12-08 | MM | Ogiltiga datum, minuter `0`, `-5`, text | Meddelande och ny fråga | OK |
| T12 | 2026-12-08 | MM | Tom träningstyp, dubblett med annan versalisering, ta bort `Övrigt`, ta bort okänd typ | Meddelande, inget ändras | OK |
| T13 | 2026-12-08 | MM | Veckomål `0`, `10081`, `abc`. Vecka 53 för ett år med 52 veckor | Meddelande | OK |
| T14 | 2026-12-08 | MM | Sex utövare. Tomt förnamn | Den sjätte och det tomma nekas | OK |
| T15 | 2026-12-08 | MM | Menyval utan aktiv utövare, och okända menyval | Meddelande | OK |
| T16 | 2026-12-08 | MM | Fel anslutning: felskriven sträng, databasnamn saknas, ingen server, ingen secret | Ett begripligt meddelande för varje | OK (se R12 för väntetiden) |
| T17 | 2026-12-08 | MM | Indata tar slut mitt i en fråga | Programmet avslutas | Fel, se R1 |
| T18 | 2026-12-08 | MM | Två pass på `2147483647` minuter, veckoöversikt | Översikten visas | Fel, se R2 |
| T19 | 2026-12-08 | MM | Vikt `99999999999999999999999` | Nekas | Fel, se R3 |
