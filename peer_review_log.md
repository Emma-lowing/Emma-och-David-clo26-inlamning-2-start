# Peer review-logg

## Granskning

| Fält | Värde |
|------|-------|
| Granskad grupp (ni) | Demma (Emma och David) |
| Granskare (grupp, personer) | Marcus Ackre Medina (lärare) |
| Datum för granskningen | 2026-12-08 och 2026-12-15 |
| Granskaren har bjudits in som medarbetare | GitHub-behörighet ej verifierad i denna kontroll |
| Granskningen klar och godkänd av den granskade gruppen | Ja. Emma och David har godkänt granskningen. Samtliga obligatoriska kompletteringar efter lärarens båda kodgranskningar har genomförts och testats. |

Läraren har uttryckligen bekräftat att hans kodgranskning räknas som peer review. Detta ersätter kravet på granskning av en annan grupp.

Lärarens granskningsärenden, åtgärder och kompletterande tester dokumenteras i codereview.md och codereview-log.md.

---


## Ärenden

| ID | Datum | Typ | Vem hittade | Vad hände | Förväntat | Status | Hur löstes det |
|----|-------|-----|-------------|-----------|-----------|--------|----------------|
| P1 | 2026-12-04 | Krångel | Emma | MongoDB-containern var stoppad. | Databasen ska vara tillgänglig vid start. | Löst | Containern startades i Docker Desktop. |
| P2 | 2026-12-04 | Quirk | Emma | Databasnamnet var hårdkodat i repositoryt. | Programmet ska kunna använda en separat testdatabas. | Löst | Databasnamnet hämtas från connectionstringen. |
| P3 | 2026-12-04 | Bugg | Emma | Vikt visades som 62,50 kg. | Vikten ska visas som 62,5 kg. | Löst | Formatet ändrades i WorkoutFormatter. |
| P4 | 2026-12-04 | Bugg | Emma | Träningspassets längd, anteckning och utövare saknades i detaljvyn. | Informationen ska visas när ett pass öppnas. | Löst | ShowWorkout kompletterades. |
| P5 | 2026-12-07 | Krångel | Emma | En pull request riktades mot originalrepot i stället för gruppens fork. | Ändringarna ska integreras i gruppens main. | Löst | En korrekt pull request skapades mot den egna forken. |
| P6 | 2026-12-07 | Krångel | Emma | Visual Studio registrerade ändringar trots att kodinnehållet var identiskt. | Endast avsedda ändringar ska ingå i commits. | Löst | Filversionerna jämfördes och den oavsiktliga ändringen återställdes. |
| P7 | 2026-12-07 | Bugg | Emma | Övningsstatistiken innehöll fortfarande fasta exempelvärden. | Statistiken ska beräknas från registrerade övningar. | Löst | Davids statistikimplementation integrerades och verifierades mot verkliga testdata den 8 december. |
| P8 | 2026-12-07 | Bugg | Emma | Träningstid över en timme visades enbart i minuter. | 65 minuter ska visas som 1 h 05 min. | Löst | FormatDuration kompletterades. |
| P9 | 2026-12-08 | Bugg | Codex, vid kontroll på uppdrag av Emma | Programmet kraschade vid start när MongoDB inte kunde nås. | Ett svenskt meddelande ska visas och programmet ska avslutas kontrollerat. | Löst | Felhantering lades till runt skapandet av repositoryt i Program.cs och verifierades i commit 4aff7e1. |
| P10 | 2026-12-08 | Bugg | Codex, vid kontroll på uppdrag av Emma | Programmet kraschade när databasnamnet saknades i anslutningsinställningen. | Felaktig inställning ska ge ett begripligt meddelande utan krasch. | Löst | Databasnamnet valideras i MongoWorkoutRepository och felet fångas i Program.cs. Verifierat i commit 4aff7e1. |
| P11 | 2026-12-08 | Krångel | David | Merge-konflikt i WorkoutMenu.cs. | MongoDB och Observer ska fungera tillsammans. | Löst | Konflikten löstes och Observer behölls. Programmet byggdes utan fel. |
| P12 | 2026-12-08 | Krångel | David | DB_CONNECTION saknades i user-secrets. | Programmet ska kunna ansluta till MongoDB. | Löst | Connectionstring med databasnamn lades till i user-secrets. |

---

## Detaljer per ärende

### P1: MongoDB-containern var stoppad

- **Typ:** Krångel.
- **Hittad av:** Emma.
- **Datum:** 2026-12-04.
- **Steg för att återskapa:** Försök köra applikationen utan att MongoDB-containern är startad.
- **Förväntat:** Programmet ska kunna ansluta till databasen.
- **Faktiskt:** Containern var inte aktiv.
- **Orsak:** MongoDB-servern behöver vara startad innan applikationen kan använda databasen.
- **Åtgärd:** Containern startades i Docker Desktop.
- **Verifierad av:** Emma genom att starta programmet och genomföra databastester.
- **Status:** Löst.

### P2: Hårdkodat databasnamn

- **Typ:** Quirk.
- **Hittad av:** Emma.
- **Datum:** 2026-12-04.
- **Steg för att återskapa:** Försök använda en annan databas genom att ändra DB_CONNECTION.
- **Förväntat:** Programmet ska använda databasen som anges i connectionstringen.
- **Faktiskt:** Databasnamnet var hårdkodat i repositoryt.
- **Orsak:** Databasnamnet angavs direkt i källkoden.
- **Åtgärd:** MongoUrl används för att läsa databasnamnet från connectionstringen.
- **Verifierad av:** Emma genom att starta programmet mot en separat testdatabas och kontrollera automatisk seed.
- **Status:** Löst.

### P3: Felaktig viktformatering

- **Typ:** Bugg.
- **Hittad av:** Emma.
- **Datum:** 2026-12-04.
- **Steg för att återskapa:** Registrera en övning med vikten 62,5 kg och visa träningspasset.
- **Förväntat:** 62,5 kg.
- **Faktiskt:** 62,50 kg.
- **Orsak:** FormatWeight använde ett format som alltid visar två decimaler.
- **Åtgärd:** Formatet ändrades till 0.# i WorkoutFormatter.cs.
- **Verifierad av:** Emma genom att visa ett träningspass efter ändringen den 7 december.
- **Status:** Löst.

### P4: Information saknades i träningspassets detaljvy

- **Typ:** Bugg.
- **Hittad av:** Emma.
- **Datum:** 2026-12-04.
- **Steg för att återskapa:** Välj menyval 7 och öppna ett registrerat träningspass.
- **Förväntat:** Träningstyp, datum, längd, utövare, eventuell anteckning och övningar visas.
- **Faktiskt:** Längd, anteckning och utövare saknades.
- **Orsak:** ShowWorkout visade inte samtliga relevanta egenskaper.
- **Åtgärd:** ShowWorkout i WorkoutMenu.cs kompletterades med informationen.
- **Verifierad av:** Emma den 7 december genom att visa exempelpass med och utan anteckning.
- **Status:** Löst.

### P5: Pull request mot fel repository

- **Typ:** Krångel.
- **Hittad av:** Emma.
- **Datum:** 2026-12-07.
- **Steg för att återskapa:** Skapa en pull request från utvecklingsbranchen utan att kontrollera vilket repository som är destination.
- **Förväntat:** Ändringarna ska integreras i gruppens egen fork.
- **Faktiskt:** Pull requesten riktades mot lärarens originalrepository.
- **Orsak:** Fel base repository valdes.
- **Åtgärd:** En ny pull request skapades med gruppens fork och main som destination.
- **Verifierad av:** Emma genom att hämta main i Visual Studio och kontrollera att MongoDB-implementationen fanns där.
- **Status:** Löst.

### P6: Oavsiktliga ändringar av radbrytningar

- **Typ:** Krångel.
- **Hittad av:** Emma.
- **Datum:** 2026-12-07.
- **Förväntat:** Filen ska inte registreras som ändrad om ingen kod har ändrats.
- **Faktiskt:** StatisticsService.cs registrerades som ändrad trots identiskt kodinnehåll.
- **Trolig orsak:** Olika format för radbrytningar, exempelvis LF och CRLF.
- **Åtgärd:** Filversionerna jämfördes och den oavsiktliga ändringen återställdes.
- **Verifierad av:** Emma genom kontroll av kodinnehållet i de två versionerna.
- **Status:** Löst.

### P7: Övningsstatistik med demodata

- **Typ:** Bugg.
- **Hittad av:** Emma.
- **Datum:** 2026-12-07.
- **Steg för att återskapa det ursprungliga felet:** Granska GetExerciseStats i StatisticsService.cs.
- **Förväntat:** Högsta vikt och totalt antal set ska beräknas från utövarens registrerade övningar.
- **Faktiskt före rättning:** Metoden returnerade de fasta värdena 65 kg och 7 set.
- **Orsak:** Metoden innehöll fortfarande startkodens demodata.
- **Åtgärd:** Davids implementation integrerades. Statistiken beräknas nu från den valda utövarens sparade övningar med LINQ.
- **Verifierad av:** Codex den 8 december, på uppdrag av Emma, genom automatiserade tester mot en isolerad MongoDB-testdatabas i commit d90320e.
- **Verifierat resultat:** Seedens Knäböj gav högsta vikt 65 kg och totalt 7 set. En separat testutövares Knäböj gav 62,5 kg och 3 set. En saknad övning gav nollvärden.
- **Status:** Löst.

### P8: Felaktig tidsformatering

- **Typ:** Bugg.
- **Hittad av:** Emma.
- **Datum:** 2026-12-07.
- **Steg för att återskapa:** Formatera ett träningspass med längden 65 minuter.
- **Förväntat:** 1 h 05 min.
- **Faktiskt:** 65 min.
- **Orsak:** FormatDuration visade alltid tiden i minuter.
- **Åtgärd:** Metoden kompletterades med beräkning av timmar och återstående minuter.
- **Verifierad av:** Emma genom att visa träningspasset på 65 minuter.
- **Status:** Löst.

### P9: Krasch när MongoDB inte kunde nås vid start

- **Typ:** Bugg.
- **Hittad av:** Codex vid kontroll på uppdrag av Emma.
- **Datum:** 2026-12-08.
- **Steg för att återskapa:** Starta programmet med en separat testinställning riktad mot en oanvänd lokal port.
- **Förväntat:** Ett begripligt svenskt anslutningsmeddelande visas och programmet avslutas kontrollerat.
- **Faktiskt före rättning:** Programmet avslutades med ett ohanterat TimeoutException och stacktrace.
- **Orsak:** Skapandet av repositoryt, inklusive anslutning och seedning, utfördes utan felhantering vid uppstart.
- **Åtgärd:** Felhantering lades till runt factory.Create(connectionString) i Program.cs.
- **Verifierad av:** Codex den 8 december genom en separat programkörning med isolerade user-secrets i commit 4aff7e1.
- **Verifierat resultat:** Ett svenskt anslutningsmeddelande visades. Programmet avslutades normalt utan stacktrace.
- **Status:** Löst.

### P10: Krasch när databasnamnet saknades

- **Typ:** Bugg.
- **Hittad av:** Codex vid kontroll på uppdrag av Emma.
- **Datum:** 2026-12-08.
- **Steg för att återskapa:** Starta programmet med en separat MongoDB-testinställning utan databasnamn.
- **Förväntat:** Ett begripligt svenskt meddelande visas och programmet avslutas kontrollerat.
- **Faktiskt före rättning:** Programmet avslutades med ett ohanterat ArgumentNullException för databaseName.
- **Orsak:** Databasnamnet skickades till GetDatabase utan föregående kontroll.
- **Åtgärd:** Konstruktorn i MongoWorkoutRepository kontrollerar att databasnamnet finns. Felaktig inställning fångas i Program.cs.
- **Verifierad av:** Codex den 8 december genom en separat programkörning med isolerade user-secrets i commit 4aff7e1.
- **Verifierat resultat:** Ett svenskt meddelande om ogiltig databasinställning visades. Programmet avslutades normalt utan stacktrace.
- **Status:** Löst.

### P11: Merge-konflikt i WorkoutMenu

- **Typ:** Krångel.
- **Hittad av:** David.
- **Datum:** 2026-12-08.
- **Förväntat:** MongoDB och Observer ska fungera tillsammans.
- **Faktiskt:** Konflikter uppstod när våra brancher skulle slås ihop.
- **Orsak:** Vi hade båda arbetat i WorkoutMenu.cs.
- **Åtgärd:** Konflikterna löstes och Observer behölls.
- **Verifierad av:** David genom bygge och manuella tester.
- **Status:** Löst.

### P12: Saknad databasinställning

- **Typ:** Krångel.
- **Hittad av:** David.
- **Datum:** 2026-12-08.
- **Förväntat:** Programmet ska ansluta till MongoDB.
- **Faktiskt:** DB_CONNECTION saknades i user-secrets.
- **Åtgärd:** Connectionstring med rätt databasnamn lades till.
- **Verifierad av:** David genom att starta programmet och kontrollera sparade träningspass.
- **Status:** Löst.

---

## Genomförda funktionstester
Nedanstående funktionstester genomfördes under projektets tidigare utvecklings- och testomgångar. Resultaten avser de versioner som testades vid respektive tillfälle. Kompletterande tester efter lärarens kodgranskningar dokumenteras i codereview-log.md.

| Test | Resultat | Testad av |
|------|----------|-----------|
| Anslutning till MongoDB | Godkänt | Emma |
| Automatisk seed mot separat tom databas | Godkänt | Emma |
| Exempeldata med fyra träningspass | Godkänt | Emma |
| Fem standardiserade träningstyper | Godkänt | Emma |
| Permanent lagring efter omstart | Godkänt | Emma |
| Registrering av ny utövare | Godkänt | Emma |
| Maxgräns på fem utövare | Godkänt | Emma |
| Separering av olika utövares träningspass | Godkänt | Emma |
| Registrering och lagring av träningspass | Godkänt | Emma |
| Registrering av övningar | Godkänt | Emma |
| Ogiltig vikt, exempelvis abc | Godkänt | Emma |
| Ogiltigt datum | Godkänt | Emma |
| Borttagning av träningspass | Godkänt | Emma |
| Avbryt borttagning | Godkänt | Emma |
| ID återanvänds inte efter borttagning | Godkänt | Emma |
| Visning av träningspassets längd | Godkänt | Emma |
| Visning av träningspassets utövare | Godkänt | Emma |
| Visning av träningspassets anteckning | Godkänt | Emma |
| Formatering av vikt | Godkänt | Emma |
| Formatering av tid | Godkänt | Emma |
| Veckoöversikt med antal pass och total tid | Godkänt | David |
| Beräkning av veckomål i procent | Godkänt | David |
| Veckomål finns kvar efter omstart | Godkänt | David |
| Målmeddelande vid 81 procent | Godkänt | David |
| Målmeddelande vid 100 procent | Godkänt | David |
| Målmeddelande upprepas inte efter omstart | Godkänt | David |
| Nytt målmeddelande vid ny vecka | Godkänt | David |
| Direkt passage av båda målgränserna | Godkänt | David |
| Ogiltigt menyval | Godkänt | David |
| Negativ vikt och träningstid | Godkänt | David |
| Ogiltigt veckonummer | Godkänt | David |
| Formatering av vikt och tid | Godkänt | David |

### Davids manuella tester av veckomål

Statistik och veckomål testades först med InMemory och sedan med MongoDB efter att våra brancher hade integrerats.

Veckomålet för Bollsport sattes till 100 minuter.

| Test | Förväntat resultat | Faktiskt resultat |
|---|---|---|
| Registrera 75 minuter | Inget målmeddelande | Godkänt |
| Registrera ytterligare 6 minuter | Målmeddelande vid 81 procent | Godkänt |
| Starta om programmet | Pass och veckomål finns kvar | Godkänt |
| Registrera ytterligare 5 minuter | Inget upprepat målmeddelande | Godkänt |
| Registrera ytterligare 14 minuter | Målmeddelande vid 100 procent | Godkänt |
| Registrera ytterligare 10 minuter | Inget upprepat målmeddelande | Godkänt |
| Registrera 85 minuter under en ny vecka | Nytt målmeddelande vid 85 procent | Godkänt |
| Registrera 120 minuter under ytterligare en ny vecka | Endast målmeddelandet för 100 procent visas | Godkänt |

## Automatiserad verifiering efter integration – 2026-12-08

**Utfört av:** Codex, på uppdrag av Emma.

**Testad version:** Commit d90320e på main.

Testerna kördes mot en riktig, isolerad MongoDB 8.0.0 med egen datakatalog och separat testdatabas. Ordinarie databas användes inte.

43 automatiserade kontroller av repository, services och programmets konsolmenyfunktioner passerade. Ytterligare fem kontroller av hela programmets start, omstart och konfiguration passerade. Två negativa körningar upptäckte startfelen P9 och P10, som därefter rättades och testades igen.

| Test | Verifierat resultat |
|------|--------------------|
| Story 1 – Registrera träningspass och visa veckoöversikt | Pass och övning sparades i MongoDB. Veckoöversikten visade rätt antal pass och träningstid. |
| Story 2 – Veckans gränser, måndag till söndag | Söndag 15 november 2026 ingick i vecka 46 och inte vecka 47. Även ISO-veckan vid årsskifte kontrollerades. |
| Story 3 – Målmeddelanden utan upprepning | 75 minuter gav inget meddelande. Ytterligare 6 minuter gav ett meddelande vid 81 procent. Samma meddelande upprepades inte efter fler pass. |
| Story 4 – Borttagning av träningstyp och flytt till Övrigt | Två pass fanns kvar och tillhörde Övrigt efter att den egna träningstypen tagits bort. Tillhörande veckomål och målmeddelanden togs bort. |
| Story 5 – Bekräftelse före borttagning | Svaret n lämnade passet kvar. Svaret j tog bort passet. |
| Story 6 – Felaktig inmatning | Ogiltig vikt och ogiltigt datum gav svenska meddelanden och ny fråga. Övningen sparades först efter giltig inmatning. |
| Målmeddelande vid 100 procent | Ett annat meddelande visades när målet nåddes och upprepades inte vid fler pass. |
| Ny vecka | Ett nytt målmeddelande kunde visas när veckan byttes. |
| Skyddad träningstyp Övrigt | Försök att ta bort Övrigt avvisades. |
| Övningsstatistik med verkliga värden | Högsta vikt och totalt antal set beräknades korrekt och hölls åtskilda mellan utövare. |
| Automatisk seed efter integration | Tom databas fick en fiktiv utövare, fyra pass, fem standardtyper och ett veckomål. Återöppning duplicerade inte data. |
| Permanent lagring efter integration | Ett nytt pass fanns kvar efter avslut och start i en separat programprocess. |
| Målmeddelanden efter omstart | Tidigare skickade målmeddelanden upprepades inte efter programomstart. |
| Formatering | 62,5 kg och 80,0 kg visades med en decimal. 65 minuter visades som 1 h 05 min. |
| Bygge utan fel och varningar | 0 fel och 0 varningar efter fungerande restore. |

## Verifiering efter rättning av startfel – 2026-12-08

**Utfört av:** Codex, på uppdrag av Emma.

**Testad version:** Commit 4aff7e1 på main.

Programmet kördes med en separat testdatabas och isolerade user-secrets. Samtliga sju kontroller passerade.

| Kontroll | Resultat |
|----------|----------|
| Normal start mot tom MongoDB-testdatabas och normal avslutning | Godkänt |
| Målmeddelanden vid 80 och 100 procent genom programmets menyflöde | Godkänt |
| Träningspass finns kvar efter programomstart | Godkänt |
| Målmeddelanden upprepas inte efter omstart | Godkänt |
| Saknad DB_CONNECTION ger svenskt meddelande | Godkänt |
| Otillgänglig MongoDB ger svenskt meddelande utan krasch | Godkänt |
| Saknat databasnamn ger svenskt meddelande utan krasch | Godkänt |

Build kördes också på commit 4aff7e1 med resultatet **0 fel och 0 varningar**.

### Testernas omfattning och begränsningar

- De automatiserade testerna kompletterar Emmas och Davids tidigare manuella tester.
- Den breda funktionskontrollen genomfördes på d90320e. Efter ändringarna i Program.cs och MongoWorkoutRepository kördes de sju riktade kontrollerna på 4aff7e1.
- Docker var inte åtkomligt i Codex testmiljö. Därför användes en separat lokal MongoDB-process.
- Gruppens gemensamma kodgenomgång redovisas nedan. En kodgenomgång är inte samma sak som en gemensam manuell sluttestning.
- Marcus har genomfört två lärargranskningar och uttryckligen bekräftat att hans kodgranskning räknas som peer review. Gruppens egna tester och AI-kontroller kompletterar lärarens granskning men ersätter den inte.

---

## Gemensam kodgenomgång

**Deltagare:** Emma Löwing och David Sundkvist  
**Status:** Genomförd

Vi har gått igenom projektets kod tillsammans. Koden använder ett repository för MongoDB, separata tjänster för statistik och veckomål samt konsolmenyer för inmatning och visning.

Efter kodkontrollen kompletterades refactoring-loggen i README med GetTrainingTypeName. Metoden samlar den tidigare dubblerade uppslagningen av träningstypens namn.

De upptäckta startfelen har rättats och verifierats: otillgänglig MongoDB och saknat databasnamn ger nu svenska meddelanden och kontrollerad avslutning.

Genomgången kompletterar de manuella och automatiserade tester som redovisas i denna logg.

---

## Komplettering efter lärarens kodgranskning – 10–11 december 2026

Marcus granskade projektet den 8 december. Ärendena R1–R13 och tillhörande tester redovisas i `codereview-log.md`. Gruppens tidigare ärenden P1–P12 behålls oförändrade.

Emma genomförde 179 godkända kontroller av sina ändringar den 10 december. David genomförde därefter manuella tester av sina ändringar mot MongoDB.

| Ärende | Åtgärd och verifiering | Resultat |
|---|---|---|
| R2 | Maximal passlängd 1440 minuter och summering med long. Två befintliga pass på 2147483647 minuter testades i en separat testdatabas utan overflow. | Godkänt |
| R3 | Maximal vikt 1000 kg. Ogiltiga värden nekades och 0, 62,5 och 1000 kg accepterades. | Godkänt |
| R6 | Riktade repositorymetoder för pass och veckomål. Veckoöversikt, övningsstatistik och målmeddelanden kontrollerades. | Godkänt |
| R9 | Gemensam namnformatering med GetFullName(). Namn med och utan efternamn kontrollerades. | Godkänt |
| R13 | Korrekt singular och plural för 0–3 övningar samt uppdaterad Kanban-status i GRUPP.md. | Godkänt |

Antalet databasanrop har inte mätts separat. Emmas 179 kontroller har inte körts om i sin helhet efter Davids ändringar. Lärargranskningen och gruppens egna tester redovisas separat. Läraren har bekräftat att hans kodgranskning räknas som peer review.


---

## Sammanfattning

- Antal ärenden totalt: 12
- Antal lösta: 12
- Antal öppna: 0
- Antal accepterade: 0

Sammanfattningen gäller de registrerade ärendena P1–P12. Lärarens två kodgranskningar genomfördes den 8 och 15 december 2026 och redovisas separat i codereview.md och codereview-log.md. Läraren har bekräftat att hans kodgranskning räknas som peer review. Samtliga obligatoriska kompletteringar efter lärarens andra kodgranskning har genomförts och testats. Slutlig bedömning av den nya inlämningen återstår.


### Vad tog tid och vad skulle vi göra annorlunda nästa gång?

En betydande del av arbetet bestod av att konfigurera MongoDB, implementera permanent datalagring och kontrollera att applikationen fungerar mot en tom databas.

Även hanteringen av brancher och pull requests krävde extra kontroller.

Nästa gång skulle vi prioritera att testa databasanslutningen och integrationen mellan gruppmedlemmarnas kod tidigare.

Vi skulle även dokumentera problem och lösningar direkt när de uppstår i testloggen i stället för att skriva det på olika ställen och sammanställa i efterhand.

Vi skulle också slå ihop våra brancher oftare för att minska risken för merge-konflikter.

### AI-stöd vid dokumentation

Vi har använt ChatGPT för att strukturera testloggen, snygga till våra texter och få förslag på tabeller och listor. Innehållet utgår från våra genomförda tester och de problem vi har stött på under projektet.
