# Codereview-logg

> Granskaren skriver in vad hen hittar. Gruppen skriver in hur varje sak lösts och vem som kontrollerade det.
> Ingen fix är klar förrän den står här.

## Granskningar

| Datum | Granskare | Granskad grupp | Beslut | Godkänd av gruppen (datum) |
|-------|-----------|----------------|--------|----------------------------|
| 2026-12-08 | MM | Demma (Emma och David) | Ändring begärd: R1 och R2 | 2026-12-10 |
| 2026-12-15 | MM | Demma (Emma och David) | Ytterligare kompletteringar enligt R14–R18 | 2026-12-15 |

## Ärenden

Ett ärende per fynd: `R1`, `R2`, och så vidare. Fortsätt numreringen vid nästa granskning.

| ID | Datum | Typ | Hittad av | Steg för att återskapa | Förväntat | Faktiskt | Status | Hur löstes det | Verifierad av |
|----|-------|-----|-----------|------------------------|-----------|----------|--------|----------------|---------------|
| R1 | 2026-12-08 | bugg | MM | 1. Starta programmet. 2. Välj en meny som frågar efter ett tal, till exempel `3` (lägg till övning). 3. Stäng indata (Ctrl+D, eller kör med `printf '11\n1\n3\n' \| dotnet run`). | Programmet avslutas eller slutar fråga | Samma felmeddelande skrivs utan slut (1,5 miljoner rader på 5 sekunder) | löst | `ConsoleInput.ReadText` kontrollerar om `Console.ReadLine()` returnerar null och kastar då `EndOfStreamException`. Undantaget skickas vidare från `Menu` och hanteras i `Program.cs`, där programmet avslutas kontrollerat med ett begripligt meddelande. | Emma, manuellt och med AI-stödd testning |
| R2 | 2026-12-08 | bugg | MM | 1. Välj utövare. 2. Lägg till två pass i samma vecka, båda med längden `2147483647`. 3. Visa veckoöversikt för veckan. 4. Starta om och försök igen. | Veckoöversikten visas, eller så nekas orimliga längder vid inmatningen | `Något gick fel: Arithmetic operation resulted in an overflow.` Samma efter omstart | löst | Maximal passlängd har begränsats till 1440 minuter genom Workout.MaxMinutes. Summering av träningstid använder long i StatisticsService och GoalNotifier för att förhindra overflow. Berörda modeller och formateringsmetoder har anpassats. Testat även med två befintliga pass på 2147483647 minuter i en separat testdatabas. | David, manuellt mot MongoDB |
| R3 | 2026-12-08 | quirk | MM | 1. Lägg till en övning. 2. Skriv vikten `99999999999999999999999`. | Vikten nekas, som set och reps | Övningen sparas och visas som `99999999999999999999999,0 kg` | löst | Exercise.MaxWeight har införts med en maxgräns på 1000 kg. ConsoleInput.ReadDecimal har utökats med en maximigräns. WorkoutMenu använder gränsen vid registrering av övningar. Ogiltiga värden nekas medan giltiga decimalvärden och gränsvärden accepteras. | David, manuellt mot MongoDB |
| R4 | 2026-12-08 | kodkvalitet | MM | Läst i `UI/Menu.cs` rad 72-75 (ej kört separat, men syns i R2) | Användaren får ett meddelande hen kan förstå | `Något gick fel: <originaltext från undantaget>` | löst | Den generella undantagshanteringen i `Menu` visar nu ett begripligt svenskt felmeddelande i stället för undantagets tekniska originaltext. Specifika användarrelaterade felmeddelanden från `ArgumentException` behålls. `EndOfStreamException` skickas vidare enligt R1. Separat teknisk loggning har inte införts för att hålla lösningen enkel. | Emma, AI-stödd testning |
| R5 | 2026-12-08 | kodkvalitet | MM | Läst i `Program.cs` rad 5 och 58 | `Program.cs` känner inte till vilken databas som används | `MongoException` fångas direkt i `Program.cs` | löst | Databasspecifik felhantering har flyttats till `RepositoryFactory`. Relevanta undantag omvandlas till `InvalidOperationException` med begripliga svenska meddelanden och originalundantaget som `InnerException`. `Program.cs` behöver inte längre importera MongoDB.Driver eller känna till MongoDB:s undantagstyper. Ingen ny undantagsklass infördes enligt KISS. Ett felaktigt anslutningsformat kan ge det allmänna databasmeddelandet i stället för det mer specifika formatmeddelandet. Detta accepteras eftersom programmet fortfarande avslutas kontrollerat utan att visa teknisk undantagstext i det testade fallet. | Emma, AI-stödd testning mot MongoDB och isolerade tester |
| R6 | 2026-12-08 | kodkvalitet | MM | Läst i `GoalNotifier.cs` rad 38, `StatisticsService.cs` rad 35, 51 och 70, `TrainingTypeService.cs` rad 68 (ej kört, ingen stor datamängd) | Databasen gör urvalet | Alla pass hämtas och filtreras i minnet. En fråga per träningstyp i veckoöversikten | löst | Emma har lagt till sex riktade metoder i `IWorkoutRepository` och implementerat dem i `MongoWorkoutRepository`. Metoderna möjliggör filtrering av pass efter utövare, träningstyp och vecka, hämtning av veckomål efter utövare eller träningstyp samt kontroll av tidigare målmeddelanden. Filtreringen utförs i databasen. `TrainingTypeService` använder nu de riktade metoderna vid borttagning av träningstyper. David har anpassat StatisticsService och GoalNotifier så att GetWorkoutsByWeek och GetWorkoutsByAthlete används i stället för att hämta samtliga träningspass. Veckoöversikt, övningsstatistik och målmeddelanden har testats med godkänt resultat. Veckomålen hämtas en gång per utövare genom `GetWeeklyGoalsByAthlete` i stället för ett separat databasanrop per träningstyp. Ytterligare kompletteringar av GoalNotifier dokumenteras i R18. | Emma, AI-stödd testning mot MongoDB. David, manuell testning av statistik och målmeddelanden. |
| R7 | 2026-12-08 | kodkvalitet | MM | Läst i `TrainingTypeService.cs` rad 45-89 och `TrainingTypeMenu.cs` rad 53 (ej kört, felläge ej provat) | Borttagning är allt eller inget, och frågan säger allt som händer | Flera separata skrivningar. Frågan nämner inte att veckomål också tas bort | accepterat | Bekräftelsefrågan informerar nu om att passen flyttas till Övrigt och att tillhörande veckomål och målmeddelanden tas bort. Vi har valt att inte införa databastransaktioner eftersom MongoDB-transaktioner kräver en replica set- eller sharded cluster-konfiguration. Det skulle öka komplexiteten i vår mindre konsolapplikation och dess databasmiljö. Vi accepterar därför risken för delvis genomförd borttagning om ett databasfel uppstår mitt i operationen. Normala borttagningsflöden har testats, men avbrott mitt i operationen har inte testats. | Emma, AI-stödd testning mot MongoDB |
| R8 | 2026-12-08 | kodkvalitet | MM | Läst: `"Övrigt"` i `TrainingTypeService.cs` rad 60 och i `MongoWorkoutRepository.cs`. `10080` i `TrainingTypeService.cs` rad 94 och `TrainingTypeMenu.cs` rad 75. Max fem utövare i `MongoWorkoutRepository.cs` rad 79 | En regel på ett ställe, i rätt lager | Samma värden på flera ställen. En affärsregel i databaslagret | accepterat | Gemensamma konstanter har införts i modellerna: `TrainingType.OtherName`, `WeeklyGoal.MaxMinutes` och `Athlete.MaxCount`. Berörda klasser använder nu dessa i stället för hårdkodade värden. Maximal veckotid uttrycks som `7 * 24 * 60` för att tydliggöra betydelsen. Kontrollen av maximalt antal utövare ligger fortfarande i repository, men själva gränsvärdet definieras i modellen. Vi har valt att inte skapa en separat utövarservice enbart för denna kontroll, enligt KISS. Vi är medvetna om att detta inte helt löser ansvarsuppdelningen mellan affärslogik och databaslager. Samtidiga registreringar har inte testats och kontrollen är inte atomär. | Emma, AI-stödd testning mot MongoDB |
| R9 | 2026-12-08 | quirk | MM | 1. Lägg till utövare `Bo` utan efternamn. 2. Lista utövare. | `Bo` | `Bo ` (blanksteg efter), och namnet byggs på tre ställen: `WorkoutMenu.cs` rad 129 och 179, `AthleteSelector.cs` rad 39 | löst | GetFullName() har införts i Athlete och använder Trim() för att undvika överflödiga blanksteg när efternamn saknas. Metoden återanvänds på tre ställen i WorkoutMenu och AthleteSelector enligt DRY. Namnvisningen har testats med och utan efternamn. | David, manuell testning |
| R10 | 2026-12-08 | kodkvalitet | MM | Läst: `InMemoryWorkoutRepository.cs` och `MongoWorkoutRepository.cs` rad 237 | Tydligt vad som körs och bara en kopia av seed-datan | Två kopior av seed-datan. InMemory används inte av `Program.cs` | löst | `InMemoryWorkoutRepository.cs` har tagits bort eftersom implementationen inte används. MongoDB är den valda databasen och den enda kvarvarande repository-implementationen. Därmed försvinner även den dubblerade seed-datan och behovet av att underhålla en oanvänd implementation. | Emma, bygge och AI-stödd regressionstestning |
| R11 | 2026-12-08 | kodkvalitet | MM | Läst i `IWorkoutRepository.cs` (20 metoder, fem sorters data) | Klasser ser bara det de behöver | `GoalNotifier` får tillgång till allt | accepterat | Vi håller med om att mindre, mer specialiserade interface skulle följa Interface Segregation Principle (ISP) bättre. Vi har ändå valt att behålla ett gemensamt repository-interface enligt KISS eftersom applikationen är relativt liten och använder en gemensam databasimplementation. En uppdelning skulle innebära fler interface och mer omfattande förändringar av befintlig kod. Vi är medvetna om att klasserna får tillgång till fler metoder än de behöver och att testdubblar blir mer omfattande. Efter R6 innehåller interfacet dessutom sex nya riktade metoder. Vid fortsatt utveckling av en större applikation skulle en uppdelning vara lämplig. | Emma, bedömning av arkitektur och kodkvalitet |
| R12 | 2026-12-08 | quirk | MM | 1. Sätt `DB_CONNECTION` till en port där ingen databas lyssnar. 2. Starta programmet. | En text som säger att programmet försöker ansluta | Tomt i cirka 30 sekunder, sedan rätt felmeddelande | löst | `Program.cs` skriver nu ut "Ansluter till databasen..." innan `factory.Create` anropas. Användaren får därmed direkt återkoppling även om anslutningen tar tid eller misslyckas. Tidigare felhantering behålls. | Emma, AI-stödd testning mot MongoDB |
| R13 | 2026-12-08 | dokument | MM | 1. Skriv bokstäver vid "Längd i minuter". 2. Lista ett pass med en övning. 3. Läs `GRUPP.md` rad 56. | Begripligt meddelande, `1 övning` och inga kvarlämnade instruktioner | `Skriv ett heltal mellan 1 och 2147483647.`, `(1 övningar)` och en instruktion ("Antalen ska uppdateras …") i `GRUPP.md` | löst | Emma har ändrat `ConsoleInput.ReadInt` så att felmeddelandet anpassas efter om metoden har en minimigräns, maximigräns, båda gränserna eller inga uttryckliga gränser. Valideringslogiken är oförändrad. David har infört en villkorsoperator i `WorkoutMenu` som visar rätt singular och plural. Detta har testats med 0, 1, 2 och 3 övningar. Kanban-statusen i `GRUPP.md` har verifierats mot Trello den 11 december 2026 och instruktionstexten har tagits bort. | Emma, AI-stödd testning. David, manuell testning och kontroll av Trello. |
| R14 | 2026-12-15 | kodkvalitet | MM | Läs `IWorkoutRepository` och `MongoWorkoutRepository`. | Endast metoder som används finns kvar. | `GetAllWeeklyGoals` används inte längre. | löst | Emma och David har tagit bort metoden från både interfacet och repository-implementationen. | Emma och David, bygge |
| R15 | 2026-12-15 | kodkvalitet | MM | Läs `Exercise.cs` och ID-genereringen i `MongoWorkoutRepository`. | Endast nödvändiga fält lagras. | Övningens Id används inte av någon funktion. | löst | Emma och David har tagit bort `Exercise.Id` och båda tilldelningarna av övningens ID i repository. En ny testdatabas användes eftersom äldre övningsdokument innehåller det tidigare fältet. README:s UML-diagram och fälttabell har uppdaterats. | Emma och David, bygge och manuell testning mot MongoDB |
| R16 | 2026-12-15 | kodkvalitet | MM | Läs `FormattingExtensions.cs`. | Inga oanvända överlagringar. | `ToTrainingTime(this int minutes)` används inte längre efter övergången till long. | löst | Emma och David har tagit bort överlagringen för int. Överlagringen för long och viktformateringen behålls. | Emma och David, bygge |
| R17 | 2026-12-15 | kodkvalitet | MM | Kontrollera ZIP-filerna i repots rot och projektmapp. | Inga onödiga arkiv med byggfiler eller lokala användarsökvägar i repot. | Två ZIP-filer finns i repot. | löst | Emma och David har tagit bort båda ZIP-filerna med git rm och lagt till `*.zip` i `.gitignore`. Ändringarna har pushats till main. Tidigare Git-historik har inte skrivits om. | Emma och David, kontroll av Git-ändringar och GitHub |
| R18 | 2026-12-15 | kodkvalitet | MM | Uppföljning av R6: läs `GoalNotifier.CheckGoals`. | Databasen filtrerar även träningstyp och kontrollerar tidigare målmeddelanden. | Träningstypen filtreras i minnet och samtliga sparade målmeddelanden hämtas. | löst | Emma och David har skickat med `workout.TrainingTypeId` till `GetWorkoutsByWeek` och tagit bort efterföljande Where. Kontrollen av tidigare målmeddelanden använder nu `HasGoalNotification`. Den oanvända metoden `GetAllGoalNotifications` har tagits bort från interfacet och repository. | Emma och David, bygge och manuell testning av Story 3 med omstart |
| R19 | 2026-12-15 | bugg | AI-granskning | Stoppa MongoDB medan programmet körs och uppdatera huvudmenyn. | Ett begripligt svenskt felmeddelande visas utan att programmet kraschar. | Statustexten kunde göra databasuppslag utanför menyernas felhantering. | löst | Statustexten i Menu.cs körs nu genom RunSafely, vilket återanvänder befintlig felhantering enligt DRY. | Emma, bygge och manuell testning mot MongoDB |
| R20 | 2026-12-15 | kodkvalitet | AI-granskning | Läs kommentarerna i IWorkoutRepository.cs. | Kommentarer skrivs på svenska enligt uppgiftens krav. | Fem kommentarer var skrivna på engelska. | löst | Kommentarerna har översatts till svenska. Klassnamn, metodnamn och funktionalitet är oförändrade. | Emma, kodkontroll och bygge |

**Typer:** bugg (fel enligt kraven), quirk (fungerar men oväntat), krångel (verktyg, miljö, databas), dokument (README, UML, logg), kodkvalitet (SRP, DRY, namn, kommentarer).
**Status:** öppen, löst, accepterat (skriv varför).

## Tester

Miljö vid tidigare testning: .NET 10 SDK, MongoDB 8.0 i Docker (tom databas, ovanlig port), connectionstring i user-secrets (borttagen efteråt).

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
| T20 | 2026-12-10 | Emma | R1: Avslutad indata i huvudmeny, undermeny och vid registrering. Även tom och ogiltig inmatning samt normal avslutning. | Programmet avslutas kontrollerat vid EOF. Övrig inmatning fungerar som tidigare. | OK |
| T21 | 2026-12-10 | Emma med AI-stöd | R4: Framkallade undantag i menyerna. | Begripliga felmeddelanden, inga råa tekniska felmeddelanden vid generella undantag. EOF skickas vidare. | OK |
| T22 | 2026-12-10 | Emma med AI-stöd | R5: Giltig anslutning, saknad eller tom inställning, saknat databasnamn, felaktig anslutning och otillgänglig server. | Kontrollerad start eller kontrollerad avslutning med begripligt meddelande. | OK med accepterad avvikelse för felaktigt anslutningsformat |
| T23 | 2026-12-10 | Emma med AI-stöd | R6: Samtliga sex nya repository-metoder mot MongoDB, inklusive veckogränser över årsskifte och filtrering efter utövare och träningstyp. | Endast relevanta dokument hämtas. Start- och slutdatum inkluderas. | OK för Emmas del |
| T24 | 2026-12-10 | Emma med AI-stöd | R6 och R7: Borttagning av träningstyp, flytt av pass, borttagning av relaterade veckomål och målmeddelanden. | Endast berörda dokument ändras eller tas bort. Passens övriga information bevaras. | OK |
| T25 | 2026-12-10 | Emma med AI-stöd | R7: Bekräftelsetext, nekad borttagning, ogiltiga svar, bekräftad borttagning och EOF. | Användaren informeras om konsekvenserna. Ingen borttagning sker utan bekräftelse. | OK |
| T26 | 2026-12-10 | Emma med AI-stöd | R8: Konstanter, skyddad träningstyp, seedning, veckomålens gränsvärden och maximalt antal utövare. | Reglerna används konsekvent. Giltiga värden accepteras och ogiltiga nekas. | OK |
| T27 | 2026-12-10 | Emma med AI-stöd | R8: Läsning av befintliga data efter införandet av konstanter. | Befintliga dokument kan läsas utan förändrad datastruktur. | OK |
| T28 | 2026-12-10 | Emma med AI-stöd | R10: Bygge, start och seedning efter borttagning av InMemory-implementationen. | Projektet fungerar med MongoDB utan beroende av InMemory. | OK |
| T29 | 2026-12-10 | Emma med AI-stöd | R12: Lyckad och misslyckad databasanslutning samt ordningen på startmeddelanden. | Anslutningsmeddelandet visas innan anslutningen är färdig. | OK, 7 av 7 kontroller |
| T30 | 2026-12-10 | Emma med AI-stöd | R13: Samtliga fyra gränskombinationer i ReadInt, ogiltig inmatning, gränsvärden, heltalsöverflöde och EOF. Jämförelse med tidigare version. | Anpassade felmeddelanden och oförändrad validering. | OK, 71 av 71 kontroller |
| T31 | 2026-12-10 | Emma med AI-stöd | Slutlig regressionstestning av R1, R4, R5, Emmas del av R6, R7, R8 och R10. | Tidigare fungerande funktioner fortsätter fungera efter ändringarna. | OK, 101 av 101 kontroller |
| T32 | 2026-12-10 | David | R2: Passlängd 2147483647, 1441, 0, abc och 1440 minuter. | Ogiltiga värden nekas och 1440 accepteras. | OK |
| T33 | 2026-12-10 | David | R2: Två pass på 1440 minuter under samma vecka. | Styrka visar 48 h 00 min. | OK |
| T34 | 2026-12-10 | David | R2: Två pass på 2147483647 minuter i separat testdatabas. | Veckoöversikten visas utan overflow. | OK |
| T35 | 2026-12-10 | David | R2: Målmeddelanden efter ändring till long. | Målmeddelanden fungerar fortfarande. | OK |
| T36 | 2026-12-10 | David | R3: Vikt 9999999999, 1001, -1, abc, 1000, 62,5 och 0 kg. | Ogiltiga värden nekas och giltiga värden sparas. | OK |
| T37 | 2026-12-10 | David | R9: Namnvisning i meny 6, 7 och 11 samt lista utövare utan efternamn i meny 6. | Korrekt namnvisning. | OK |
| T38 | 2026-12-10 | David | R6: Veckoöversikt med riktad repositorymetod. | Samma antal pass och träningstid som tidigare. | OK |
| T39 | 2026-12-10 | David | R6: Övningsstatistik för r3 test. | Maxvikt 1000 kg och totalt 3 set. | OK |
| T40 | 2026-12-10 | David | R6: Bollsport 85 minuter med veckomål 100 minuter. | Målmeddelande visar 85 procent. | OK |
| T41 | 2026-12-10 | David | R13: Lista pass med 0, 1, 2 och 3 övningar. | Korrekt singular och plural. | OK |
| T42 | 2026-12-11 | David | R13: Kontroll av Kanban-status mot Trello. | GRUPP.md överensstämmer med tavlan. | OK |
| T43 | 2026-12-11 | David | R6: Veckoöversikt med GetWeeklyGoalsByAthlete. | Oförändrad statistik och korrekt visning av veckomål även utan registrerade pass. | OK |
| T44 | 2026-12-15 | Emma och David | R14 och R15: Bygge efter borttagning av GetAllWeeklyGoals och Exercise.Id samt tillhörande ID-generering. | Projektet byggs utan fel. | OK |
| T45 | 2026-12-15 | Emma och David | R15: Start mot ny testdatabas, lista träningspass och lägg till Bänkpress med 3 set, 10 reps och 40 kg. | Passen visas och den nya övningen sparas och visas korrekt. | OK |
| T46 | 2026-12-15 | Emma och David | R16: Bygge efter borttagning av ToTrainingTime för int. | Projektet byggs utan fel. | OK |
| T47 | 2026-12-15 | Emma och David | R18: Bygge efter ändringar i GoalNotifier och borttagning av GetAllGoalNotifications från interface och repository. | Projektet byggs utan fel. | OK |
| T48 | 2026-12-15 | Emma och David | R18: Story 3 med veckomål 100 minuter under vecka 51. Registrera 75 minuter, sedan 6 minuter. Starta om programmet och registrera ytterligare 5 minuter. | Inget meddelande vid 75 %, meddelande vid 81 % och inget upprepat meddelande vid 86 % efter omstart. | OK |
| T49 | 2026-12-15 | Emma | R19: Bygge efter ändrad felhantering i Menu.cs. | Projektet byggs utan fel. | OK |
| T50 | 2026-12-15 | Emma | R19: Stoppa MongoDB-containern medan programmet körs med en aktiv utövare. Skriv 99 för att uppdatera menyn. | Ett begripligt svenskt felmeddelande visas och programmet fortsätter att köras. | OK |
| T51 | 2026-12-15 | Emma | R19: Avsluta programmet med 0 efter databasavbrottet. Starta MongoDB igen, starta programmet, välj utövare och visa träningspass. | Kontrollerad avslutning och fungerande databasanslutning efter omstart. Befintliga pass finns kvar. | OK |
| T52 | 2026-12-15 | Emma | R20: Bygge efter översättning av kommentarerna i IWorkoutRepository.cs. | Projektet byggs utan fel. | OK |

## Sammanfattning av Emmas testning efter kodgranskningen

Datum: 2026-12-10.

Testningen genomfördes manuellt och med hjälp av AI. Den avslutande testomgången genomfördes på den senaste sparade lokala versionen.

| Testgrupp | Godkända | Underkända |
|-----------|-----------|------------|
| R12 – anslutningsmeddelande | 7 | 0 |
| R13 – ReadInt | 71 | 0 |
| Tidigare regressionstester inom Emmas del | 101 | 0 |
| **Totalt** | **179** | **0** |

Projektet byggdes med 0 fel och 0 varningar.

Databasrelaterade funktioner testades mot riktig MongoDB i isolerade testdatabaser. Inmatningsvalidering och framkallade menyundantag testades även isolerat.

Vid testning av R12 visades anslutningsmeddelandet efter cirka 119 ms, medan programmet fortfarande väntade på anslutningen. Det aktuella timeoutförsöket avslutades efter cirka 3,83 sekunder med korrekt felmeddelande.

Testningen av R13 visade att valideringsresultaten var oförändrade jämfört med versionen före ändringen.

Samtliga sex testdatabaser raderades efter sluttestningen. Befintlig databas och user-secrets användes inte. De 33 kontrollerade käll- och projektfilerna var oförändrade under testningen.

### Kvarstående begränsningar och avgränsningar

- R5: Felaktigt anslutningsformat kan ge ett allmänt databasmeddelande i stället för ett formatspecifikt meddelande.
- R5: Den generella hanteringen av InvalidOperationException i Program.cs innebär att oväntade undantag av denna typ potentiellt kan visa annan originaltext än de avsedda meddelandena.
- R7: Borttagning av träningstyper sker utan transaktioner. Avbrott mitt i borttagningen har inte testats.
- R8: Kontrollen av maximalt antal utövare ligger kvar i repository. Samtidiga registreringar har inte testats.
- R11: Det gemensamma repository-interfacet har medvetet behållits.
- R2, R3, R9 samt Davids återstående delar av R6 och R13 ingick inte i Emmas avslutande testning.

Inga nya avvikelser upptäcktes under sluttestningen.

## Sammanfattning av Davids testning efter kodgranskningen

Datum: 2026-12-10–2026-12-11.

T32–T43 genomfördes manuellt av David på hans egen dator med MongoDB. Samtliga dokumenterade kontroller gav förväntat resultat. Overflow testades även i en separat testdatabas. Antalet databasanrop mättes inte separat. Emmas 179 kontroller avser hennes tidigare version och har inte körts om i sin helhet efter Davids ändringar.

## Kompletteringar efter lärarens andra kodgranskning

Datum: 2026-12-15.

Efter lärarens andra kodgranskning har Emma och David tillsammans genomfört de återstående obligatoriska kompletteringarna på Emmas dator. Arbetet bygger vidare på de ändringar som båda tidigare har genomfört inom sina respektive ansvarsområden. Kodändringarna har verifierats genom lyckade byggen och kompletterande manuella tester mot MongoDB.

### Genomförda ändringar

- Tagit bort den oanvända metoden `GetAllWeeklyGoals` från repository och interface.
- Tagit bort det oanvända fältet `Exercise.Id` och tillhörande ID-generering i repository.
- Uppdaterat UML-diagrammet och fältmotiveringarna i README.
- Använt en ny testdatabas för att undvika konflikter med den tidigare datastrukturen.
- Tagit bort den oanvända överlagringen `ToTrainingTime(this int minutes)`.
- Tagit bort båda ZIP-filerna från repot och lagt till `*.zip` i `.gitignore`.
- Ändrat `GoalNotifier` så att träningspassen filtreras efter träningstyp direkt i databasen.
- Ersatt hämtning av samtliga målmeddelanden med `HasGoalNotification`.
- Tagit bort den oanvända metoden `GetAllGoalNotifications` från repository och interface.

Ändringarna har committats och pushats till main.

### Kompletterande testning

Testerna T44–T48 genomfördes gemensamt av Emma och David på Emmas dator med stöd av ChatGPT. Byggena lyckades och de manuella testerna mot MongoDB gav förväntade resultat.

Efter borttagningen av Exercise.Id användes en ny testdatabas eftersom befintliga övningsdokument kan innehålla det tidigare ID-fältet. Ingen migrering av äldre dokument har genomförts.

Story 3 testades med omstart för att verifiera att målmeddelandet vid 81 procent inte upprepas när ytterligare träning registreras efter omstarten.

### Avgränsningar

- Tidigare testresultat avser respektive tidigare version.
- Samtliga 179 tidigare kontroller har inte körts om efter de senaste ändringarna.
- Målmeddelandet vid 100 procent har inte testats på nytt i denna kompletterande testomgång.
- Antalet databasanrop har inte mätts separat.
- ZIP-filerna har tagits bort från den aktuella versionen av repot, men tidigare Git-historik har inte skrivits om.
- De frivilliga förbättringsförslagen ingår inte i denna komplettering.

### AI-stöd

ChatGPT har använts för vägledning vid kodändringar, felsökning, testplanering och formulering av dokumentationen. Emma och David har tillsammans genomfört de avslutande kompletteringarna på Emmas dator. Ändringarna har byggts, testats och pushats till GitHub.


