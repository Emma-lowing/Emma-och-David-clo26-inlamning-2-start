
# Träningsbok – Inlämning 2

**Grupp:** Emma Löwing och David Sundkvist  
**Gränssnitt:** Konsolapplikation  
**Databas:** MongoDB

## Projektbeskrivning

Träningsbok är en konsolapplikation där användaren kan registrera träningspass, lägga till övningar och följa sin träningsutveckling.

Applikationen stödjer upp till fem utövare. Genom att välja en aktiv utövare kan användaren hantera sina träningspass, veckomål och statistik utan att behöva välja utövare vid varje menyval.

Informationen lagras permanent i MongoDB och finns kvar när programmet avslutas.

## Så kör du projektet

### Förutsättningar

- .NET 10 SDK
- Docker Desktop eller Docker Engine
- En tillgänglig MongoDB-server

### Starta MongoDB

Om en MongoDB-server inte redan finns tillgänglig kan en lokal server startas med Docker:

```bash
docker run -d --name traningsbok-mongo -p 127.0.0.1:27017:27017 -v traningsbok-mongo-data:/data/db mongo:8.0
```

Docker-volymen gör att databasens innehåll finns kvar även när containern stoppas.

Om containern redan finns kan den startas igen med:

```bash
docker start traningsbok-mongo
```

### Konfigurera databasen

Connectionstringen lagras lokalt med user-secrets och finns inte i källkoden eller repot.

Öppna en terminal i repots rotmapp och kör:

```bash
dotnet user-secrets set "DB_CONNECTION" "$DB_CONNECTION" --project Traningsbok-Konsol
```

Kommandot ovan förutsätter att miljövariabeln DB_CONNECTION innehåller den egna connectionstringen. I Visual Studio går det även att högerklicka på projektet och välja Manage User Secrets.

Connectionstringen måste innehålla namnet på databasen som ska användas.

Programmet hämtar databasnamnet från connectionstringen. Det är därför möjligt att använda olika databaser för utveckling och testning utan att ändra källkoden.

### Bygg och starta programmet

```bash
dotnet build Projekt.slnx
```

```bash
dotnet run --project Traningsbok-Konsol
```

Vid första start mot en tom databas lägger programmet automatiskt in exempeldata. Inga manuella migrationer eller SQL-kommandon behövs.

Exempeldata innehåller:

- En fiktiv utövare: Kim Exempelsson.
- Fyra träningspass.
- Tillhörande övningar.
- Ett veckomål.
- Fem standardiserade träningstyper.

Standardtyperna är Styrka, Kondition, Rörlighet, Bollsport och Övrigt.

Befintlig data skrivs inte över eller dupliceras vid omstart.

## Upplägg

### Gränssnitt

Vi valde en konsolapplikation för att kunna fokusera på objektorienterad programmering, datalagring, affärslogik och kodstruktur.

Konsolgränssnittet använder numrerade menyval och svenska instruktioner.

### Databas

Vi valde MongoDB, som är en dokumentbaserad NoSQL-databas.

I den tidigare inlämningen användes SQLite, som är en relationsbaserad fildatabas. Genom att välja MongoDB får vi erfarenhet av en annan typ av databas och hur dokumentbaserad datalagring fungerar.

MongoDB passar projektet eftersom ett träningspass innehåller flera övningar som naturligt kan lagras tillsammans i ett dokument.

### Funktioner

Applikationens meny omfattar:

- Lista träningspass.
- Registrera träningspass.
- Lägga till övningar.
- Visa övningsstatistik.
- Lägga till och lista utövare.
- Visa detaljer om ett träningspass.
- Ta bort träningspass.
- Hantera träningstyper och veckomål.
- Visa veckoöversikt.
- Byta aktiv utövare.

Programmet visar även automatiska målmeddelanden när en utövare uppnår 80 eller 100 procent av sitt veckomål.

Veckomålen är återkommande och gäller per utövare och träningstyp.

Vid registrering accepteras passlängder mellan 1 och 1440 minuter och vikter mellan 0 och 1000 kg. Listan över träningspass använder korrekt singular och plural för antal övningar.

## Menyflöde

```mermaid
flowchart TD
    A[Starta programmet] --> B[Anslut till MongoDB]
    B --> C[Seed vid tom databas]
    C --> D[Huvudmeny]
    D --> E[Välj aktiv utövare]
    D --> F[Hantera träningspass]
    D --> G[Hantera utövare]
    D --> H[Träningstyper och veckomål]
    D --> I[Visa statistik]
    D --> J[Avsluta]
    E --> D
    F --> D
    G --> D
    H --> D
    I --> D
```

En aktiv utövare används för att avgöra vilka träningspass och vilken statistik som ska visas.

Detta minskar antalet frågor användaren behöver besvara och gör navigeringen enklare.

## Arkitektur

Projektet är uppdelat i olika ansvarsområden.

| Mapp | Ansvar |
|---|---|
| Models | Datamodeller och resultatmodeller |
| Data | Databasanslutning, datalagring och skapande av repository |
| Services | Affärslogik, statistik, formatering och interface |
| UI | Menyer, inmatning och utskrifter |
| Extensions | Gemensamma hjälpmetoder |
| Program.cs | Konfiguration och sammankoppling av programmets delar |

```mermaid
flowchart TD
    A[Program.cs] --> B[RepositoryFactory]
    B --> C[MongoWorkoutRepository]
    A --> D[UI och menyer]
    D --> E[Services]
    D --> F[IWorkoutRepository]
    E --> F
    F -. Implementeras av .-> C
    C --> G[(MongoDB)]
```

### Single Responsibility Principle

Klasserna har olika ansvarsområden.

WorkoutMenu hanterar exempelvis användarens inmatning och utskrifter, medan MongoWorkoutRepository ansvarar för kommunikationen med databasen.

WorkoutFormatter ansvarar för hur vikt och tid presenteras.

### Separation of Concerns

Användargränssnitt, affärslogik och datalagring är separerade.

Menyerna behöver därför inte känna till hur MongoDB lagrar informationen.

### DRY

Gemensamma funktioner återanvänds i stället för att samma logik skrivs på flera ställen.

Exempel är formatering av vikt och tid, validering av inmatning och hantering av veckans start och slut.

Efter kodgranskningen har vi även samlat gemensamma regler i modellernas konstanter: `TrainingType.OtherName`, `WeeklyGoal.MaxMinutes`, `Athlete.MaxCount`, `Workout.MaxMinutes` och `Exercise.MaxWeight`. Namnformatering återanvänds genom `Athlete.GetFullName()`. Detta minskar risken för att samma regel definieras med olika värden på flera ställen.

### Dependency Injection

Vi skickar in beroenden genom klassernas konstruktorer. Exempelvis tar StatisticsService och GoalNotifier emot IWorkoutRepository.

Det gjorde att vi kunde utveckla och testa statistik och veckomål med InMemoryWorkoutRepository innan MongoDB var färdig.

Efter kodgranskningen togs InMemory-implementationen bort eftersom den inte längre används. MongoWorkoutRepository är nu den enda repository-implementationen.

Program.cs ansvarar för att koppla ihop programmets olika delar.

## UML-diagram

```mermaid
classDiagram
    direction TB

    class Athlete {
        +int MaxCount$
        +int Id
        +string FirstName
        +string LastName
        +GetFullName() string
    }

    class Workout {
        +int MaxMinutes$
        +int Id
        +DateOnly Date
        +int TrainingTypeId
        +List~Exercise~ Exercises
        +int TimeInMinutes
        +string? Note
        +int AthleteId
    }

    class Exercise {
        +decimal MaxWeight$
        +string Name
        +int Sets
        +int Reps
        +decimal Weight
    }

    class TrainingType {
        +string OtherName$
        +int Id
        +string Name
        +bool IsProtected
    }

    class WeeklyGoal {
        +int MaxMinutes$
        +int Id
        +int AthleteId
        +int TrainingTypeId
        +int TargetMinutes
    }

    class GoalNotification {
        +int Id
        +int WeeklyGoalId
        +int Year
        +int Week
        +int ThresholdPercentage
    }

    class WeekOverview {
        +int Year
        +int Week
        +int WorkoutCount
        +long TotalMinutes
        +List~TrainingTypeMinutes~ MinutesPerType
    }

    class TrainingTypeMinutes {
        +string TrainingTypeName
        +long Minutes
        +int? GoalMinutes
        +double? GoalPercentage
    }

    class ExerciseStats {
        +string ExerciseName
        +decimal MaxWeight
        +int TotalSets
    }

    class Counter {
        +string Id
        +int Sequence
    }

    Athlete "1" -- "0..*" Workout
    TrainingType "1" -- "0..*" Workout
    Workout "1" *-- "0..*" Exercise
    Athlete "1" -- "0..*" WeeklyGoal
    TrainingType "1" -- "0..*" WeeklyGoal
    WeeklyGoal "1" -- "0..*" GoalNotification
    WeekOverview "1" *-- "0..*" TrainingTypeMinutes

    WeekOverview ..> Workout : beräknas från
    WeekOverview ..> WeeklyGoal : använder
    TrainingTypeMinutes ..> TrainingType : använder
    ExerciseStats ..> Exercise : beräknas från
```

### Förklaring av UML-diagrammet

Varje ruta representerar en klass och visar klassens egenskaper.

Relationerna visar hur klasserna hör ihop.

- En utövare kan ha noll eller flera träningspass.
- Varje träningspass tillhör en utövare och en träningstyp.
- En träningstyp kan användas av flera träningspass.
- Ett träningspass kan innehålla flera övningar.
- En utövare kan ha flera veckomål för olika träningstyper.
- Ett veckomål kan ha flera registrerade målmeddelanden.

Den fyllda diamanten mellan Workout och Exercise representerar komposition. Övningarna tillhör träningspasset och lagras inbäddade i samma MongoDB-dokument.

När ett träningspass tas bort försvinner därför även dess inbäddade övningar.

Streckade pilar representerar beroenden. WeekOverview och ExerciseStats beräknas från befintlig information och behöver inte lagras som separata dokument.

Counter är en teknisk modell som används för att generera unika heltals-ID.

MaxCount, OtherName, MaxMinutes och Exercise.MaxWeight är konstanter som tillhör respektive klass. De representerar gemensamma regler i applikationen och lagras inte som fält i databasen.

## Databasstruktur

MongoDB använder collections i stället för traditionella relationstabeller.

| Collection | Innehåll |
|---|---|
| athletes | Utövare |
| workouts | Träningspass med inbäddade övningar |
| trainingTypes | Träningstyper |
| weeklyGoals | Veckomål |
| goalNotifications | Registrerade målmeddelanden |
| counters | Räknare för ID-generering |

Collections skapas automatiskt när data skrivs till dem.

### Inbäddade övningar

Vi valde att lagra övningar direkt i träningspassets dokument i stället för i en separat collection.

Det gör att ett träningspass och dess övningar kan hämtas tillsammans. Det förenklar även borttagning eftersom övningarna försvinner tillsammans med träningspasset.

En nackdel är att statistik över övningar från flera träningspass kan kräva att flera dokument läses och bearbetas.

### Referenser

Utövare, träningstyper och veckomål lagras separat eftersom de kan användas av flera andra dokument.

Relationerna hanteras med ID-referenser.

MongoDB har inte samma automatiska kontroll av främmande nycklar som en relationsdatabas. Applikationen behöver därför själv kontrollera att referenserna är giltiga.

### ID-generering

Vi valde att behålla heltals-ID i stället för att använda MongoDB:s ObjectId.

Det gjorde det möjligt att återanvända befintliga modeller, repository-interface och numrerade menyval.

För att undvika att ID återanvänds efter borttagning eller omstart sparas räknarna permanent i databasen.

MongoDB:s atomiska increment-operation används för att öka räknaren.

Nackdelen är att vi behöver egen kod för ID-generering och en extra collection. ObjectId hade varit ett naturligare alternativ i en större MongoDB-applikation.

## Fält och data

### Utövare

| Entitet | Fält | Beslut | Motivering |
|---|---|---|---|
| Athlete | Id | Behålls | Identifierar utövaren och används i referenser. |
| Athlete | FirstName | Behålls | Används för att identifiera utövaren i menyerna. |
| Athlete | LastName | Behålls | Skiljer utövare med samma förnamn åt. |
| Athlete | BirthDate | Tas bort | Ålder behövs inte för programmets funktioner. |
| Athlete | HairColor | Tas bort | Saknar betydelse för träningsregistrering. |
| Athlete | HeightCm | Tas bort | Används inte i programmets beräkningar. |
| Athlete | Religion | Tas bort | Känslig personuppgift som inte behövs. |

### Träningspass

| Entitet | Fält | Beslut | Motivering |
|---|---|---|---|
| Workout | Id | Behålls | Identifierar träningspasset. |
| Workout | Date | Behålls | Behövs för historik och veckoöversikt. |
| Workout | Type | Tas bort | Ersätts med TrainingTypeId för att undvika duplicerade namn. |
| Workout | TrainingTypeId | Läggs till | Kopplar passet till en träningstyp. |
| Workout | Exercises | Behålls | Innehåller passets övningar. |
| Workout | TimeInMinutes | Läggs till | Behövs för träningslängd, statistik och veckomål. Vid inmatning gäller 1–1440 minuter. |
| Workout | Note | Läggs till | Ger möjlighet att skriva en frivillig anteckning. |
| Workout | AthleteId | Läggs till | Kopplar träningspasset till rätt utövare. |

### Övningar

| Entitet | Fält | Beslut | Motivering |
|---|---|---|---|
| Exercise | Name | Behålls | Anger vilken övning som utförts. |
| Exercise | Sets | Behålls | Behövs för registrering och statistik. |
| Exercise | Reps | Behålls | Anger antal repetitioner. |
| Exercise | Weight | Behålls | Behövs för viktregistrering och utvecklingsstatistik. Vid inmatning gäller 0–1000 kg. |

### Träningstyper

| Entitet | Fält | Beslut | Motivering |
|---|---|---|---|
| TrainingType | Id | Läggs till | Identifierar träningstypen. |
| TrainingType | Name | Läggs till | Visar träningstypens namn. |
| TrainingType | IsProtected | Läggs till | Markerar träningstyper som inte får tas bort. |

### Veckomål

| Entitet | Fält | Beslut | Motivering |
|---|---|---|---|
| WeeklyGoal | Id | Läggs till | Identifierar veckomålet. |
| WeeklyGoal | AthleteId | Läggs till | Kopplar målet till rätt utövare. |
| WeeklyGoal | TrainingTypeId | Läggs till | Anger vilken träningstyp målet gäller. |
| WeeklyGoal | TargetMinutes | Läggs till | Anger önskat antal träningsminuter per vecka. |

### Målmeddelanden

| Entitet | Fält | Beslut | Motivering |
|---|---|---|---|
| GoalNotification | Id | Läggs till | Identifierar registreringen. |
| GoalNotification | WeeklyGoalId | Läggs till | Kopplar meddelandet till rätt mål. |
| GoalNotification | Year | Läggs till | Skiljer samma veckonummer mellan olika ISO-år. |
| GoalNotification | Week | Läggs till | Anger vilken vecka meddelandet gäller. |
| GoalNotification | ThresholdPercentage | Läggs till | Anger vilken målgräns meddelandet gäller. |

### ID-räknare

| Entitet | Fält | Beslut | Motivering |
|---|---|---|---|
| Counter | Id | Läggs till | Identifierar vilken ID-serie räknaren gäller. |
| Counter | Sequence | Läggs till | Sparar räknarens aktuella värde. |

### Beräknade resultatmodeller

Dessa modeller används för presentation av statistik och behöver inte lagras permanent.

| Entitet | Fält | Beslut | Motivering |
|---|---|---|---|
| WeekOverview | Year | Används | Anger vilket år statistiken gäller. |
| WeekOverview | Week | Används | Anger vilken vecka statistiken gäller. |
| WeekOverview | WorkoutCount | Används | Visar antal träningspass. |
| WeekOverview | TotalMinutes | Används | Visar total träningstid som long för att undvika overflow. |
| WeekOverview | MinutesPerType | Används | Innehåller statistik per träningstyp. |
| TrainingTypeMinutes | TrainingTypeName | Används | Visar träningstypens namn. |
| TrainingTypeMinutes | Minutes | Används | Visar träningstid för typen som long för att undvika overflow. |
| TrainingTypeMinutes | GoalMinutes | Används | Visar eventuellt veckomål. |
| TrainingTypeMinutes | GoalPercentage | Läggs till | Beräknar hur stor andel av veckomålet som har uppnåtts. |
| ExerciseStats | ExerciseName | Används | Anger vilken övning statistiken gäller. |
| ExerciseStats | MaxWeight | Används | Visar högsta registrerade vikt. |
| ExerciseStats | TotalSets | Används | Visar totalt antal registrerade set. |

### Dataminimering och GDPR

Vi har tagit bort personuppgifter som inte behövs för applikationens funktioner.

Endast de uppgifter som behövs för att skilja utövare åt och registrera träning används.

Exempeldata och testdata ska vara fiktiva. Verkliga personuppgifter ska inte publiceras i repot.

## Designmönster

| Mönster | Var i koden | Varför |
|---|---|---|
| Repository | MongoWorkoutRepository och IWorkoutRepository | Separerar datalagring från användargränssnitt och affärslogik. |
| Factory | RepositoryFactory och IRepositoryFactory | Samlar skapandet av repositoryt på ett ställe. |
| Observer | WorkoutMenu, WorkoutSaved, Program.cs och GoalNotifier | Kontrollerar automatiskt veckomål när ett träningspass sparas. |

### Repository

Repository fungerar som ett mellanlager mellan applikationen och databasen.

Menyer och services använder IWorkoutRepository i stället för att kommunicera direkt med MongoDB.

Det gör att databasimplementationen kan ändras utan att alla menyer och services behöver skrivas om.

En nackdel är att mönstret innebär fler klasser och mer kod än om databasanrop hade skrivits direkt i menyerna.

Efter kodgranskningen har repositoryt kompletterats med riktade metoder för hämtning av träningspass och veckomål samt kontroll av tidigare målmeddelanden. Dessa metoder gör det möjligt att låta databasen filtrera informationen i stället för att först hämta alla dokument och sedan filtrera dem i applikationen.

StatisticsService använder GetWorkoutsByWeek, GetWorkoutsByAthlete och GetWeeklyGoalsByAthlete. GoalNotifier använder GetWorkoutsByWeek med filtrering efter utövare, vecka och träningstyp direkt i databasen. HasGoalNotification används för att kontrollera om ett målmeddelande redan har visats, utan att hämta samtliga sparade målmeddelanden. Veckomålen för utövaren hämtas en gång i veckoöversikten i stället för en gång per träningstyp.

### Factory

RepositoryFactory ansvarar för att skapa ett repository utifrån den connectionstring som programmet får från user-secrets.

Program.cs använder vårt eget interface IRepositoryFactory.

Factory separerar skapandet av repositoryt från användningen av det.

Eftersom applikationen för närvarande endast använder en permanent databasimplementation är nyttan begränsad. Mönstret blir mer användbart om ytterligare databasimplementationer läggs till.

Efter kodgranskningen ansvarar RepositoryFactory även för att hantera databasspecifika undantag vid skapandet av repositoryt. Dessa omvandlas till InvalidOperationException med begripliga felmeddelanden. Program.cs behöver därför inte känna till MongoDB:s specifika undantagstyper.

### Observer

Vi använder Observer för att automatiskt kontrollera veckomål när ett träningspass sparas.

WorkoutMenu skickar eventet WorkoutSaved. I Program.cs prenumererar vi på eventet och anropar GoalNotifier.

Vi valde detta i stället för att anropa GoalNotifier direkt från menyn för att minska beroendet mellan klasserna.

Målmeddelanden sparas i databasen så att de inte upprepas under samma vecka, även efter omstart.

Om båda målgränserna passeras samtidigt visas endast meddelandet för 100 procent.

### Mönster vi valt bort

Builder används inte eftersom våra modeller är relativt enkla att skapa med konstruktorer och objektinitialisering.

Strategy används inte för databasvalet eftersom programmet inte behöver växla mellan olika databasimplementationer under körning.

## C#-tekniker

| Teknik | Användning |
|---|---|
| LINQ | Filtrerar träningspass och beräknar statistik med bland annat Where, Sum och Max. |
| ISOWeek | Hanterar veckonummer och årsskiften korrekt. |
| Extension methods | Återanvänder veckoberäkningar och formatering av vikt och tid. |
| Namngivna tuples | Samlar MaxWeight och TotalSets i GetExerciseStats. |
| Pattern matching | Kontrollerar målgränserna 80 och 100 procent i GoalNotifier. |
| TryParse och TryParseExact | Hanterar felaktig inmatning av tal och datum. |
| Events | Används för Observer och automatiska målmeddelanden. |

Vi använder dessa tekniker för att hålla koden enkel och undvika att skriva samma logik flera gånger.

## Refactoring-logg

### 1. Separat modell för träningstyper

**Problem:** Träningstypen lagrades som text direkt i träningspasset. Det försvårade hantering av egna träningstyper och namnändringar.

**Före:**

```csharp
public string Type { get; set; }
```

**Efter:**

```csharp
public int TrainingTypeId { get; set; }
```

Träningstypens namn hämtas genom repositoryt.

**Varför blev det bättre?**

Träningstyper hanteras på ett gemensamt ställe. Flera träningspass kan referera till samma träningstyp utan att namnet behöver lagras upprepade gånger.

Förändringen är både en förbättring av kodstrukturen och en förändring av datamodellen.

### 2. Dynamiskt databasnamn

**Problem:** Databasnamnet var hårdkodat i repositoryt. Det gjorde det svårare att testa mot en separat databas.

**Före:**

```csharp
var client = new MongoClient(connectionString);
var database = client.GetDatabase("traningsbok");
```

**Efter:**

```csharp
var mongoUrl = MongoUrl.Create(connectionString);
var client = new MongoClient(mongoUrl);
var database = client.GetDatabase(mongoUrl.DatabaseName);
```

**Varför blev det bättre?**

Databasnamnet styrs nu genom konfigurationen i user-secrets.

Samma kod kan användas för både utvecklingsdatabasen och en separat testdatabas utan att källkoden ändras.

### 3. Gemensam formatering

**Problem:** Formateringen av vikt och tid följde inte beställarens önskemål.

**Före:**

```csharp
public string FormatWeight(decimal weight)
    => $"{weight:F2} kg";

public string FormatDuration(int minutes)
    => $"{minutes} min";
```

**Efter:**

```csharp
public string FormatWeight(decimal weight)
    => weight.ToWeightText();

public string FormatDuration(long minutes)
    => minutes.ToTrainingTime();
```

**Varför blev det bättre?**

Vikt och tid presenteras enligt beställarens önskemål.

Formateringslogiken ligger i FormattingExtensions och återanvänds genom IWorkoutFormatter, vilket gör att olika delar av användargränssnittet kan använda samma regler.

Vikt visas exempelvis som 62,5 kg och träningstid som 1 h 05 min.

Förändringen är även en funktionell rättning eftersom utskrifterna förändras.

### 4. Gemensam hämtning av träningstypens namn

**Problem:** `ListWorkouts` och `ShowWorkout` i `WorkoutMenu` innehöll samma kod för att hämta träningstypens namn och hantera en saknad träningstyp.

**Före, i båda metoderna:**

```csharp
string typeName = _repository
    .GetTrainingType(workout.TrainingTypeId)?.Name
    ?? "Okänd träningstyp";
```

**Efter, i båda metoderna:**

```csharp
string typeName = GetTrainingTypeName(workout.TrainingTypeId);
```

Uppslagningen finns nu i en gemensam metod:

```csharp
private string GetTrainingTypeName(int trainingTypeId)
{
    return _repository
        .GetTrainingType(trainingTypeId)?.Name
        ?? "Okänd träningstyp";
}
```

**Varför blev det bättre?**

Duplicerad kod ersattes med en gemensam metod enligt DRY-principen. Uppslagningen och reservtexten behöver nu bara ändras på ett ställe. Programmets beteende är oförändrat.

**Spårbarhet:** Förändringen genomfördes i commit `d90320e`.

### 5. Gemensam namnformatering (R9)

**Före:** Namnet byggdes på flera ställen med `$"{athlete.FirstName} {athlete.LastName}"`.

**Efter:** Menyerna använder `athlete.GetFullName()`.

```csharp
public string GetFullName()
{
    return $"{FirstName} {LastName}".Trim();
}
```

**Varför blev det bättre?** Namnformateringen finns på ett ställe enligt DRY och överflödiga blanksteg undviks när efternamn saknas.

## Testning

Under utvecklingen har vi bland annat testat:

- Anslutning till MongoDB.
- Automatisk seed mot en tom databas.
- Permanent lagring efter omstart.
- Registrering av träningspass.
- Registrering av övningar.
- Borttagning av träningspass.
- Bekräftelse före borttagning.
- Maxgränsen på fem utövare.
- Separering av olika utövares träningspass.
- Ogiltig vikt och ogiltiga datum.
- ID-generering efter borttagning.
- Formatering av vikt och tid.
- Visning av träningspassets längd, anteckning och utövare.
- Veckoöversikt och övningsstatistik.
- Beräkning av veckomål i procent.
- Målmeddelanden vid 80 och 100 procent.
- Att målmeddelanden inte upprepas efter omstart.
- Att nya målmeddelanden visas under en ny vecka.
- Att endast meddelandet för 100 procent visas om båda målgränserna passeras samtidigt.

Vi testade först statistik och veckomål med InMemory och fortsatte sedan med MongoDB.

Vi använder även AI som stöd vid sluttestningen för att hitta fel och kontrollera programmets funktioner. Testresultaten dokumenteras i peer_review_log.md.

Efter lärarens kodgranskning genomfördes ytterligare tester av de åtgärdade granskningsärendena. Emmas avslutande testomgång den 10 december 2026 omfattade 179 godkända kontroller och 0 underkända. Projektet byggdes med 0 fel och 0 varningar.

Databasrelaterade funktioner testades mot riktig MongoDB i isolerade testdatabaser. Testresultat, kvarstående begränsningar och motiveringar till arkitekturbeslut dokumenteras i codereview-log.md.

David genomförde manuella kompletteringstester den 10–11 december 2026:

| Ärende | Kontroll | Resultat |
|---|---|---|
| R2 | Passlängdens gränsvärden, summering av två extrema befintliga pass i separat testdatabas och målmeddelanden | Godkänt |
| R3 | Viktgränser, ogiltig inmatning och giltiga decimalvärden | Godkänt |
| R6 | Veckoöversikt, övningsstatistik och målmeddelanden med riktade repositorymetoder samt veckomål utan pass | Godkänt |
| R9 | Namnvisning med och utan efternamn | Godkänt |
| R13 | Utskrift av 0, 1, 2 och 3 övningar samt kontroll av Kanban-status | Godkänt |

Summering av träningstid använder long i StatisticsService och GoalNotifier. Resultatmodeller och tidsformatering har anpassats till long. Gränsvärdena för passlängd och vikt är valda av gruppen för att begränsa orimlig inmatning.

Efter lärarens andra kodgranskning genomförde Emma och David gemensamt de återstående obligatoriska kompletteringarna på Emmas dator. Projektet byggdes utan fel och kompletterande manuella tester genomfördes mot MongoDB. Story 3 testades med omstart för att säkerställa att målmeddelandet vid 81 procent inte upprepas.

De kompletterande testerna efter lärarens andra kodgranskning dokumenteras som T44–T48 i codereview-log.md. Efter ytterligare en AI-granskning förbättrades felhanteringen i Menu.cs och kommentarerna i IWorkoutRepository.cs översattes till svenska. Dessa ändringar verifierades genom bygge och manuell testning enligt T49–T52.

Tidigare testresultat avser respektive tidigare version och har inte körts om i sin helhet.

## Granskning

Lärarens båda kodgranskningar har genomförts och åtgärderna dokumenteras i codereview-log.md. Läraren har bekräftat att hans kodgranskning räknas som peer review. Samtliga obligatoriska kompletteringar efter den andra kodgranskningen har genomförts och testats.

Både Emma och David har godkänt granskningarna. Lärarens slutliga bedömning av den nya inlämningen återstår.

- Granskningsnotis: [GRANSKNINGSNOTIS.md](GRANSKNINGSNOTIS.md)
- Testlogg: [peer_review_log.md](peer_review_log.md)
- Gruppinformation: [GRUPP.md](GRUPP.md)
- Inlämningskontroller: [GATES.md](GATES.md)
- Lärarens kodgranskning: [codereview.md](codereview.md)
- Åtgärder och tester efter kodgranskningen: [codereview-log.md](codereview-log.md)

## AI-deklaration

Under projektets gång har vi använt AI som ett hjälpmedel
vid planering, problemlösning, programmering och dokumentation.

Vi har själva ansvarat för projektets tekniska beslut,
arbetsfördelning, implementation, granskning och testning.

| Verktyg | Vad användes det till | Filer och delar | Eget arbete och granskning |
|---|---|---|---|
| ChatGPT | Planering och strukturering | Projektplanering, Trello och Kanban | AI har gett förslag på arbetskort, checklistor och arbetsfördelning. Vi har själva anpassat förslagen. |
| ChatGPT | Teknisk vägledning och kodförslag | Databasimplementation, designmönster och användargränssnitt | Vi har valt tekniska lösningar, granskat kodförslag och integrerat dem i projektet. |
| ChatGPT | Felsökning och testning | Databasanslutning, validering och funktionalitet | Vi har själva genomfört tester, identifierat problem och kontrollerat att lösningarna fungerar. |
| ChatGPT | Språkligt och strukturellt stöd | README, testlogg och projektdokumentation | Vi har använt AI för att snygga till våra texter och få förslag på formuleringar, rubriker, listor och struktur. |
| ChatGPT | Kodförslag och förklaringar | Statistik, veckomål, Observer och extension methods | David har arbetat med kodförslagen, testat funktionerna och anpassat koden till projektet. |
| OpenAI Codex | Sluttestning och felsökning | Hela applikationen | Vi har använt Codex för att testa programmets funktioner och hitta fel. Vi ansvarar för att granska testresultaten. |
| ChatGPT | Dokumentationsstöd | README-filerna i Traningsbok-Konsol samt Models, Data, Services och UI | AI tog fram ersättningstexter utifrån projektets kod. Emma gick igenom och lade in texterna. |
| ChatGPT | Analys av lärarens kodgranskning, kodförslag och dokumentation | R1, R4, R5, R6, R7, R8, R10, R11, R12 och R13 samt codereview-log.md och README.md | AI tog fram kodförslag, förklaringar och dokumentation. Emma diskuterade alternativa lösningar, tog ställning till förslagen, integrerade kodändringarna och gick igenom dokumentationen. |
| OpenAI Codex | Testning efter kodgranskningen | Emmas åtgärdade granskningsärenden | Codex genomförde automatiserade och isolerade tester samt tester mot MongoDB. Emma gick igenom testresultaten och bedömde kvarstående begränsningar. |
| ChatGPT | Kodförslag, felsökning, testvägledning och dokumentation efter lärarens granskning | Davids delar av R2, R3, R6, R9 och R13 samt grupp- och granskningsdokumentationen | David har integrerat kodförslagen, byggt projektet och genomfört manuella tester. AI har även tagit fram uppdaterade dokumenttexter som David lagt in i projektet. |
| ChatGPT | Kodförslag, felsökning, testvägledning och dokumentation efter lärarens andra kodgranskning | R14–R18, kompletterande tester och projektdokumentation | Emma och David har gemensamt genomfört kompletteringarna på Emmas dator, granskat kodförslagen, byggt projektet och testat funktionaliteten. AI har även använts som stöd vid uppdatering av dokumentationen. |
| ChatGPT | Avslutande kodgranskning, kodförslag, testvägledning och dokumentationsstöd | R19–R20, Menu.cs, IWorkoutRepository.cs och granskningsdokumentationen | Emma har granskat AI:s förslag, genomfört kodändringarna, byggt projektet och testat felhanteringen vid databasavbrott. Dokumentationen har uppdaterats utifrån genomförda ändringar och tester. |

AI har fungerat som ett stöd i utvecklings- och lärandeprocessen,
bland annat genom att förklara tekniska koncept, diskutera
alternativa lösningar och ge konkreta kodförslag.

Vi har själva tagit ställning till vilka lösningar som passar
projektet och ansvarat för att koden fungerar och uppfyller
beställarens krav.

## Tekniker

- C#
- .NET 10
- MongoDB 8
- MongoDB.Driver
- Docker
- Microsoft.Extensions.Configuration
- Microsoft.Extensions.Configuration.UserSecrets
- LINQ
- ISOWeek
- Extension methods
- Tuples
- Pattern matching
- Events
- Dependency Injection
- Git
- GitHub
- Trello
- Mermaid
- Visual Studio
