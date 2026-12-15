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
| Emma Löwing | Emma-lowing | MongoWorkoutRepository, RepositoryFactory, IRepositoryFactory, Counter, träningsregistrering i WorkoutMenu, hantering av egna träningstyper och felhantering vid uppstart. Efter lärarens kodgranskning har Emma även arbetat med R1, R4, R5, R6, R7, R8, R10, R11, R12 och R13 enligt arbetsfördelningen i codereview-log.md. | Har arbetat med README, GRUPP.md, GRANSKNINGSNOTIS.md, peer_review_log.md, codereview.md och codereview-log.md samt dokumentation av databasval, datalagring och testresultat. |
| David Sundkvist | DavidSundkvist | StatisticsService, GoalNotifier, veckomål, konsolmenyer, AthleteSession, AthleteSelector, datum- och formateringshjälp samt Observer-integrationen tillsammans med Emma. Efter lärarens kodgranskning har David åtgärdat R2, R3, R6, R9 och R13. | Har arbetat med README, GRUPP.md, GRANSKNINGSNOTIS.md, peer_review_log.md och codereview-log.md samt dokumentation av arkitektur, designmönster, refactoring och testresultat. |

Båda ansvarar gemensamt för datamodellen, UML-diagrammet, arkitekturen, val av designmönster, integration, testning, refactoring, kodgranskning och dokumentation.

## Vem gjorde vad

| Namn            | Git-namn (`user.name`) | Ansvar i koden                                                                                                                                                             | Ansvar i dokument                                                                                                                            |
| --------------- | ---------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------- |
| Emma Löwing     | Emma-lowing            | MongoWorkoutRepository, RepositoryFactory, IRepositoryFactory, Counter, träningsregistrering i WorkoutMenu, hantering av egna träningstyper och felhantering vid uppstart. | Har arbetat med README, GRUPP.md, GRANSKNINGSNOTIS.md och peer_review_log.md samt dokumentation av databasval, datalagring och testresultat. |
| David Sundkvist | DavidSundkvist         | StatisticsService, GoalNotifier, veckomål, konsolmenyer, AthleteSession, AthleteSelector, datum- och formateringshjälp samt Observer-integrationen tillsammans med Emma.   | Har arbetat med README, bland annat arkitektur, designmönster, C#-tekniker, UML, fältmotiveringar, refactoring och AI-deklaration.           |

Ansvarsområdena beskriver huvudsakliga bidrag. Gemensamma filer har samordnats mellan båda medlemmarna.

### Gemensamt arbete efter andra kodgranskningen

Den 15 december 2026 genomförde Emma och David tillsammans de återstående obligatoriska kompletteringarna efter lärarens andra kodgranskning. Arbetet genomfördes på Emmas dator och omfattade:

- Borttagning av oanvända repositorymetoder och modellfält.
- Optimering av GoalNotifier och databasfrågor.
- Borttagning av oanvänd kod och ZIP-filer.
- Uppdatering av .gitignore.
- Kompletterande byggen och manuella tester mot MongoDB.
- Uppdatering av UML-diagram, fältmotiveringar och projektdokumentation.

Ändringarna har committats och pushats från Emmas dator. Granskningsärendena R14–R18 och testresultaten T44–T48 dokumenteras i codereview-log.md.

Tidigare individuellt arbete och individuell testning har genomförts på respektive gruppmedlems egen dator.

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

Senast verifierade status den 10 december 2026:

- **Antal kort i Klart (Done):** 26
- **Antal kort i Att göra (Backlog):** 2
- **Antal kort i Pågår:** 0
- **Antal kort i Testning:** 0
- **Antal kort i Granskning:** 0


