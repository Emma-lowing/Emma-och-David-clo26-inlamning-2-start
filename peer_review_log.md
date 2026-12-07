
# Peer review-logg

## Granskning

| Fält | Värde |
|------|-------|
| Granskad grupp (ni) | Emma och David |
| Granskare (grupp, personer) | Kompletteras gemensamt |
| Datum för granskningen | Kompletteras gemensamt |
| Granskaren har bjudits in som medarbetare | Ej verifierat |
| Granskningen klar och godkänd av den granskade gruppen | Ej verifierat |

**Regel:** En annan grupp måste granska det slutliga resultatet. Två grupper får inte granska varandra.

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
| P7 | 2026-12-07 | Bugg | Emma | Övningsstatistiken innehöll fortfarande fasta exempelvärden. | Statistiken ska beräknas från registrerade övningar. | Öppen | Behöver verifieras efter integration av Davids kod. |
| P8 | 2026-12-07 | Bugg | Emma | Träningstid över en timme visades enbart i minuter. | 65 minuter ska visas som 1 h 05 min. | Löst | FormatDuration kompletterades. |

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
- **Steg för att återskapa:** Granska GetExerciseStats i StatisticsService.cs.
- **Förväntat:** Högsta vikt och totalt antal set ska beräknas från utövarens registrerade övningar.
- **Faktiskt:** Metoden returnerade de fasta värdena 65 kg och 7 set.
- **Orsak:** Metoden innehöll fortfarande startkodens demodata.
- **Åtgärd:** Behöver kontrolleras efter integration av den färdiga statistikfunktionen.
- **Verifierad av:** Sluttest återstår.
- **Status:** Öppen.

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

---

## Genomförda funktionstester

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

## Gemensamma sluttester

| Test | Status |
|------|--------|
| Story 1 – Registrera träningspass och visa veckoöversikt | Sluttest återstår |
| Story 2 – Veckans gränser, måndag till söndag | Sluttest återstår |
| Story 3 – Målmeddelanden utan upprepning | Sluttest återstår |
| Story 4 – Borttagning av träningstyp och flytt till Övrigt | Sluttest återstår |
| Story 5 – Bekräftelse före borttagning | Tidigare testat, gemensamt sluttest återstår |
| Story 6 – Felaktig inmatning | Tidigare testat, gemensamt sluttest återstår |
| Målmeddelande vid 100 procent | Sluttest återstår |
| Skyddad träningstyp Övrigt | Sluttest återstår |
| Övningsstatistik med verkliga värden | Sluttest återstår |
| Automatisk seed efter integration | Sluttest återstår |
| Permanent lagring efter integration | Sluttest återstår |
| Bygge utan fel och varningar | Sluttest återstår |

---

## Sammanfattning

- Antal ärenden totalt: 8
- Antal lösta: 7
- Antal öppna: 1
- Antal accepterade: 0

### Vad tog tid och vad skulle vi göra annorlunda nästa gång?

En betydande del av arbetet bestod av att konfigurera
MongoDB, implementera permanent datalagring och kontrollera
att applikationen fungerar mot en tom databas.

Även hanteringen av brancher och pull requests krävde
extra kontroller.

Nästa gång skulle vi prioritera att testa databasanslutningen
och integrationen mellan gruppmedlemmarnas kod tidigare.

Vi skulle även dokumentera problem och lösningar direkt
när de uppstår direkt i testloggen istället för att skriva det på olika ställen och sammanställa i efterhand.
