# Codereview

**Granskad grupp:** Demma (Emma och David), Träningsbok
**Vill ha GitHub-issues:** Nej

> Gruppen: ändra till **Ja** om ni vill att granskaren skapar en GitHub-issue per punkt i backloggen.

## Granskning 2026-12-08 (MM)

Så här granskade jag: klonade repot till en tom mapp, läste dokumenten och koden, byggde med `dotnet build` (0 fel, 0 varningar) och körde programmet mot en **tom MongoDB 8.0 i Docker** med en egen databas. Connectionstringen låg i user-secrets, inte i någon fil. Jag testade alla sex user stories, de fem önskemålen, felinmatning, omstart och fel anslutning. Detaljerna står i [codereview-log.md](codereview-log.md).

Det som är markerat *"från koden, ej kört"* har jag läst mig till men inte sett hända själv.

### Gates

| Gate | Resultat |
|------|----------|
| Bygger utan fel och varningar | ✅ 0 fel, 0 varningar |
| Bara ett projekt kvar | ✅ `Projekt.slnx` har en rad |
| `bin/`, `obj/`, `.vs/` och databasfiler finns inte i repot | ✅ |
| Inga hemligheter, inte heller i historiken | ✅ Inga riktiga connectionstrings hittades i er historik |
| Connectionstring från user-secrets (`DB_CONNECTION`) | ✅ `Program.cs` rad 17-21 |
| Seedar själv mot en tom databas | ✅ Kim, fem träningstyper, fyra pass och ett veckomål |
| Alla har committat kod | ✅ Båda har `.cs`-commits |
| Inga rester från mallen | ✅ |
| Dokument finns och är ifyllda | ✅ UML, Fält och data, refactoring-logg (4 st), granskningsnotis och AI-deklaration |
| Reflektionen ligger inte i repot | ✅ |
| `GRUPP.md` är ifylld | ⚠️ Rad 56 är en instruktion som ser ut att vara kvar från mallen (se R13) |

### Testat och misslyckats

| ID | Vad jag gjorde | Vad hände | Vad jag väntade mig |
|----|----------------|-----------|---------------------|
| R1 | Stängde indata mitt i en fråga (Ctrl+D i terminalen, eller en pipe som tar slut), till exempel vid "Passets nummer" | Programmet skriver samma felmeddelande om och om igen utan att stanna. På 5 sekunder blev det över 1,5 miljoner rader | Att programmet avslutas, eller i alla fall inte fastnar för alltid |
| R2 | La in två pass på `2147483647` minuter vardera och bad om veckoöversikten för den veckan | `Något gick fel: Arithmetic operation resulted in an overflow.` Det händer igen efter omstart, så den veckan går inte att titta på längre | Ett tydligt meddelande vid inmatningen, och att veckoöversikten fungerar |
| R13 | Skrev bokstäver vid "Längd i minuter" | `Skriv ett heltal mellan 1 och 2147483647.` | Ett meddelande som en människa kan förstå, till exempel utan det stora talet |
| R3 | Lade till en övning med vikten `99999999999999999999999` | Övningen sparas och visas som `99999999999999999999999,0 kg` | Att orimliga vikter nekas som övriga fält (set har max 100, reps max 1000) |
| R13 | Listade pass med ett pass som har en övning | `(1 övningar)` | `(1 övning)` |
| R12 | Pekade `DB_CONNECTION` mot en port där ingen databas lyssnar | Efter ungefär 30 sekunder kommer rätt felmeddelande, men under tiden händer ingenting alls på skärmen | Att jag förstår att programmet försöker ansluta |

### Testat och lyckats

| ID | Vad jag testade | Resultat |
|----|-----------------|----------|
| T1 | Första start mot tom databas: seed körs själv | OK |
| T2 | Omstart: data finns kvar och seeden dupliceras inte | OK |
| T3 | Story 1: pass 65 min med anteckning och övningen Knäböj 3×8, 62,5 kg. Veckan visar `Styrka` med rätt tid | OK |
| T4 | Story 2: pass söndag 15 nov hör till vecka 46 och inte vecka 47 | OK |
| T5 | Story 3: veckomål 100 min. 75 min ger inget, +6 min ger `81 %`, +5 min ger inget nytt, +14 min ger `Grattis`-meddelandet | OK |
| T6 | Story 3, efter omstart mellan varje steg: meddelandet för 80 % kommer inte tillbaka | OK |
| T7 | Story 4: träningstypen med två pass tas bort, passen ligger kvar under `Övrigt` | OK |
| T8 | Story 5: `n` lämnar passet kvar, `x` frågar igen, `j` tar bort | OK |
| T9 | Story 6: vikt `abc` och `-5` ger meddelande och frågar igen, ingenting sparas | OK |
| T10 | Önskemål 1: `62,5 kg`, `1 h 05 min`, `45 min` | OK |
| T11 | Ogiltigt datum (`2026-02-30`, `15/11`, `2026-13-01`, `20261115`), minuter `0`, `-5` och text | OK, ett meddelande och ny fråga |
| T12 | Tom träningstyp, dubblett (`styrka` mot `Styrka`), ta bort `Övrigt`, ta bort okänd typ | OK |
| T13 | Veckomål `0`, `10081`, `abc`. Vecka 53 i ett år som bara har 52 veckor | OK |
| T14 | Sex utövare: den sjätte nekas. Tomt förnamn nekas | OK |
| T15 | Menyval utan aktiv utövare, och okända menyval | OK |
| T16 | Fel anslutning: felskriven sträng, databasnamn saknas, ingen server, ingen secret | OK, fyra olika begripliga meddelanden |

### Styrkor

1. **Felhantering vid start.** `Program.cs` rad 33-67 fångar fyra olika fel och ger varje fel ett eget meddelande som säger vad man ska kontrollera. Jag provade alla fyra och ingen kraschade. `MongoWorkoutRepository.cs` rad 20-27 kontrollerar dessutom att databasnamnet finns.
2. **Målmeddelandena håller även efter omstart.** `GoalNotifier.cs` rad 59-83 sparar vilket meddelande som redan visats i databasen, med år och vecka. Jag startade om programmet mellan varje steg i Story 3 och meddelandet kom bara en gång. Det är en svår sak att få rätt, och ni har tänkt på den.
3. **Tydlig uppdelning.** `UI/`, `Services/`, `Data/` och `Models/` har var sitt ansvar. Menyerna pratar med interface (`IWorkoutRepository`, `IStatisticsService`, `IGoalNotifier`) och `Program.cs` kopplar ihop allt. Observer är en egen lösning: `WorkoutMenu.cs` rad 19 och 84 och `Program.cs` rad 77-83.
4. **Veckan börjar på måndag.** `DateOnlyExtensions.StartOfWeek` och `ISOWeek` används på rätt sätt, och söndagsfallet i Story 2 fungerar.
5. **Dokumentationen är ifylld och ärlig.** "Fält och data" har en rad för varje fält, `GRANSKNINGSNOTIS.md` beskriver svagheten med `Counter` och varför ni behöll den, och refaktoreringsloggen har före/efter-kod.
6. **Ingångsvakter i `ConsoleInput`.** Alla inmatningsmetoder använder `TryParse` och frågar igen. Därför klarade programmet nästan allt jag skrev.

### Backlog

Viktigast först. Ingen punkt har en färdig lösning, bara vad som är fel och varför det spelar roll.

- [ ] **R1** · `UI/ConsoleInput.cs` rad 16 och loopen i `ReadRequiredText`, `ReadInt`, `ReadDecimal`, `ReadDate` och `Confirm` · När indata tar slut ger `Console.ReadLine()` värdet `null`, som blir en tom text, och alla läsmetoder frågar då om igen för alltid. Det spelar roll för en användare som stänger terminalen eller trycker Ctrl+D, och för varje test som kör programmet med en pipe.
- [ ] **R2** · `Services/StatisticsService.cs` rad 48 och 63, `Services/GoalNotifier.cs` rad 43 och `UI/WorkoutMenu.cs` rad 76 · Summan av minuter räknas i ett `int`. Två rimliga-men-orimliga pass räcker för att veckan inte går att visa, och felet ligger kvar i databasen. Det spelar roll eftersom en enda felinmatning förstör en hel veckas översikt.
- [ ] **R3** · `UI/WorkoutMenu.cs` rad 102 · Vikten saknar övre gräns, till skillnad från set och reps på raderna ovanför. Det spelar roll för statistiken ("Högsta vikt") och för utskriften.
- [ ] **R4** · `UI/Menu.cs` rad 72-75 · Alla oväntade fel visas som `Något gick fel: <originaltexten>`. Det spelar roll eftersom användaren får en teknisk text (som i R2) som hen inte kan göra något åt, och eftersom databasfel kan innehålla interna detaljer.
- [ ] **R5** · `Program.cs` rad 5 och 58 · `Program.cs` känner till `MongoException` trots att `IRepositoryFactory` ska dölja att det är MongoDB. Det spelar roll för er egen beskrivning i README: att databasen går att byta utan att resten skrivs om. Vad händer med `catch`-blocken om databasen byts?
- [ ] **R6** · `Services/GoalNotifier.cs` rad 38, `Services/StatisticsService.cs` rad 35, 51 och 70, `Services/TrainingTypeService.cs` rad 68 · Alla pass hämtas från databasen och filtreras sedan i minnet med LINQ. I veckoöversikten ställs dessutom en fråga till databasen per träningstyp (`GetWeeklyGoal` på rad 51). Det spelar roll när träningsboken fyllts med flera års pass. *(från koden, ej kört)*
- [ ] **R7** · `Services/TrainingTypeService.cs` rad 45-89 · Borttagningen av en träningstyp gör många separata skrivningar (flytta varje pass, ta bort mål, ta bort meddelanden, ta bort typen). Om något går fel halvvägs kan passen ligga under `Övrigt` medan typen finns kvar. Dessutom säger frågan i `UI/TrainingTypeMenu.cs` rad 53 bara att passen flyttas, men veckomål tas också bort. *(från koden, ej kört)*
- [ ] **R8** · `Services/TrainingTypeService.cs` rad 60 och 94-96, `UI/TrainingTypeMenu.cs` rad 75, `Data/MongoWorkoutRepository.cs` rad 79 · `"Övrigt"` och `10080` skrivs på flera ställen, och regeln "max fem utövare" ligger i databaslagret. Om en regel ändras måste man hitta alla kopior. Var hör varje regel hemma?
- [ ] **R9** · `UI/WorkoutMenu.cs` rad 129 och 179, `UI/AthleteSelector.cs` rad 39 · `{FirstName} {LastName}` byggs på tre ställen. Jag såg också att efternamn är valfritt (`WorkoutMenu.cs` rad 188), så utövaren Bo skrivs ut som `Bo ` med ett blanksteg efter.
- [ ] **R10** · `Services/InMemoryWorkoutRepository.cs` och `Data/MongoWorkoutRepository.cs` rad 237 · Seed-datan finns i två kopior. README säger att InMemory användes under utvecklingen, men `Program.cs` använder den inte. Det spelar roll för den som läser koden och undrar vad som körs. Ska filen vara kvar i leveransen?
- [ ] **R11** · `Services/IWorkoutRepository.cs` · Ett interface med 20 metoder för fem olika sorters data. Det spelar roll eftersom `GoalNotifier` bara behöver pass och meddelanden men får se allt, och eftersom en testversion måste implementera allt. *(från koden, ej kört)*
- [ ] **R12** · `Program.cs` rad 35 · Under de ungefär 30 sekunder det tar att ge upp en anslutning visas inget. Det spelar roll för den som tror att programmet hängt sig.
- [ ] **R13** · `GRUPP.md` rad 56 och `UI/ConsoleInput.cs` rad 41 · Raden "Antalen ska uppdateras …" ser ut som en instruktion till er själva. Felmeddelandet `Skriv ett heltal mellan 1 och 2147483647.` visar gränser som användaren inte ska behöva tänka på. Och `(1 övningar)` på `UI/WorkoutMenu.cs` rad 51.

### Förslag som förklarar

**R1:** Fråga er: *vad är skillnaden mellan "användaren skrev ingenting" och "det finns inget mer att läsa"?* `Console.ReadLine()` kan svara på båda, men på olika sätt. Ett exempel från en pizzeria: en kassa läser beställningar från en lista tills listan är slut. Om kassan bara frågar "nästa pizza?" och en tom rad får betyda "ingen pizza vald, fråga igen", så finns det ingen väg ut när det inte kommer fler rader. Fundera på vad en loop behöver för att veta när den ska ge upp.

**R2:** Fundera på vad som händer i en bokhandel om kassan summerar 2 miljarder exemplar av två titlar i ett fält som bara rymmer 2,1 miljarder. Siffran "går över kanten" och ger ett fel först när man tittar på summan, inte när man matade in den. Fråga er: *var är det billigast att stoppa ett orimligt värde, vid inmatningen eller när summan räknas?* Och: *vilket värde tycker ni är rimligt som längsta pass?*

**R6:** Tänk på ett bibliotek. Om bibliotekarien ska veta hur många böcker Lisa lånat i oktober kan hen antingen hämta *alla* lån i hela biblioteket och räkna högen, eller be systemet om bara Lisas lån i oktober. Fråga er: *vad ska databasen göra, och vad ska C#-koden göra?*

**R8:** Tänk på en pizzeria där "Margherita" står på menytavlan, i kassan och i köket. När pizzan får nytt namn måste någon komma ihåg alla tre ställen. Vad skulle det betyda att ha en enda tavla som alla tittar på?

### Beslut

- [ ] Godkänd
- [x] Ändring begärd: **R1** och **R2** behövs för att programmet inte ska fastna eller förstöra en veckas översikt. R3, R4 och R6 är starkt rekommenderade. Övriga är kodkvalitet som ni själva bedömer.

**Godkänd av gruppen:** [gruppnamn och datum, fylls i av gruppen]
