# Gruppen

## Grupp

- **Gruppnamn:** Demma
- **Projekt:** Träningsbok
- **Databas:** MongoDB med MongoDB.Driver. Vi har valt MongoDB eftersom vi båda tidigare har arbetat med SQLite och nu vill lära oss att använda en serverbaserad dokumentdatabas. MongoDB passar även projektet eftersom övningar kan lagras direkt i träningspassens dokument.
- **Databastyp i Inlämning 1:**
  - Emma Löwing: Fildatabas, SQLite med Entity Framework Core.
  - David Sundkvist: Fildatabas, SQLite med Entity Framework Core.
- **Gränssnitt:** Konsol

## Medlemmar

| Namn            | Roll i gruppen                                | Ansvar i koden                                                                                                                                                                                         |
| --------------- | --------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Emma Löwing     | Databas och träningsregistrering              | Databasanslutning, MongoDB-repository, automatisk databasinitiering, seed, hantering av utövare och träningstyper samt registrering, visning och borttagning av träningspass och tillhörande övningar. |
| David Sundkvist | Statistik, träningsmål och användargränssnitt | Konsolmenyer, navigering, veckoöversikt, veckoberäkningar, övningsstatistik, veckomål, målmeddelanden samt gemensamma metoder för formatering och validering.                                          |

Båda ansvarar gemensamt för datamodellen, UML-diagrammet, arkitekturen, val av designmönster, integration, testning, refactoring, kodgranskning och dokumentation.

## Vem gjorde vad

| Namn            | Git-namn (`user.name`) | Ansvar i koden                                                                                                                                                             | Ansvar i dokument                                                                                                                            |
| --------------- | ---------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------- |
| Emma Löwing     | Emma-lowing            | MongoWorkoutRepository, RepositoryFactory, IRepositoryFactory, Counter, träningsregistrering i WorkoutMenu, hantering av egna träningstyper och felhantering vid uppstart. | Har arbetat med README, GRUPP.md, GRANSKNINGSNOTIS.md och peer_review_log.md samt dokumentation av databasval, datalagring och testresultat. |
| David Sundkvist | DavidSundkvist         | StatisticsService, GoalNotifier, veckomål, konsolmenyer, AthleteSession, AthleteSelector, datum- och formateringshjälp samt Observer-integrationen tillsammans med Emma.   | Har arbetat med README, bland annat arkitektur, designmönster, C#-tekniker, UML, fältmotiveringar, refactoring och AI-deklaration.           |

Ansvarsområdena beskriver huvudsakliga bidrag. Gemensamma filer har samordnats mellan båda medlemmarna.

## Kanban

- **Verktyg:** Trello
- **Länk:** [Inlämning 2 – Träningsbok Konsol](https://trello.com/b/HMpA8ZNu)
- **Inbjudan till `marcusjobb` bekräftad:** Ja. Medlemskapet på Trello-tavlan verifierades den 8 december 2026.
- **Medlemmar på tavlan:** Emma Löwing, David Sundkvist och marcusjobb.

## Gruppregler

1. **Avstämningar:** Vi stämmer av vid början och slutet av gemensamma arbetspass samt när någon behöver hjälp eller ändrar något som påverkar den andras arbete.
2. **Brancher och merge:** Vi använder egna arbetsbrancher för större ändringar. Innan vi slår ihop kod bygger vi projektet och kontrollerar ändringarna. Vi samordnar särskilt ändringar i gemensamma filer som Program.cs och TrainingTypeService.cs.
3. **Arbetsfördelning:** Vi fördelar arbetet genom Trello och våra huvudsakliga ansvarsområden. Vi uppdaterar kortens status när arbetet går vidare och hjälps åt vid integration och felsökning.
4. **Oenighet:** Vi diskuterar alternativen utifrån uppgiftskraven, begriplighet och testresultat. Om vi inte kommer överens tar vi hjälp av läraren.
5. **AI-stöd:** AI får användas för förklaringar, planering, kodförslag, felsökning och dokumentationsstöd. Vi granskar förslagen, kontrollerar att vi förstår dem och testar ändringar innan vi betraktar dem som färdiga. AI-stödet redovisas i README och våra individuella reflektioner.

## Kanban-status vid inlämning

Senast verifierade status den 8 december 2026, före de sista dokumentationskompletteringarna:

- **Antal kort i Klart (Done):** 26
- **Antal kort i Att göra (Backlog):** 2
- **Antal kort i Pågår:** 0
- **Antal kort i Testning:** 0
- **Antal kort i Granskning:** 0

Antalen ska uppdateras till den faktiska statusen när projektet lämnas in.
