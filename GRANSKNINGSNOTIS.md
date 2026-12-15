
# Granskningsnotis (F4)

**Grupp:** Emma och David  
**Datum:** 2026-12-07  
**Senast uppdaterad:** 2026-12-11

---

## Vilket område?

ID-genereringen i `Traningsbok-Konsol/Data/MongoWorkoutRepository.cs`, framför allt metoden:

```csharp
private int GetNextId(string collectionName)
```

Metoden använder klassen Counter och en separat collection i MongoDB för att generera heltals-ID.

## Vad är svagt?

Vi har valt att behålla heltals-ID i stället för att använda MongoDB:s inbyggda ObjectId.

Det innebär att vi själva behöver hantera ID-genereringen, vilket ökar kodens komplexitet och skapar ett beroende av en separat collection.

Detta kan diskuteras utifrån KISS-principen, eftersom MongoDB redan har en inbyggd lösning för unika ID.

Vår nuvarande lösning använder dock en atomisk operation för att öka räknaren och undviker att ID återanvänds efter borttagning och omstart.

## Vad skulle behöva ändras?

Ett alternativ skulle vara att använda ObjectId.

För att genomföra förändringen skulle vi behöva:

1. Ändra ID-typerna i datamodellerna.
2. Anpassa referenserna mellan modellerna.
3. Uppdatera repositoryt och dess interface.
4. Anpassa menyvalen så att användaren fortfarande kan välja träningspass och utövare med enkla nummer.
5. Ta bort Counter och den egna ID-genereringen.
6. Testa samtliga funktioner på nytt.

## Varför har ni inte ändrat det än?

Vi valde att behålla heltals-ID eftersom det passar konsolapplikationens numrerade menyval och gör det möjligt att återanvända projektets befintliga modeller och interface.

Vi bedömer att den nuvarande lösningen är tillräcklig för projektets omfattning.

Att byta till ObjectId skulle innebära förändringar i flera delar av applikationen och medföra risk för nya fel.

Vid vidareutveckling av applikationen skulle vi kunna undersöka om ObjectId är ett bättre alternativ.

---

## Komplettering efter lärarens kodgranskning

Efter lärarens kodgranskning den 8 december 2026 har vi genomfört flera förbättringar av applikationen.

Vi har samtidigt valt att acceptera vissa kvarstående begränsningar.

### R7 – Databastransaktioner

Borttagning av träningstyper genomförs med flera separata databasoperationer.

Vi har valt att inte införa transaktioner eftersom det skulle kräva en mer komplex MongoDB-konfiguration. Vi är medvetna om risken för att en borttagning endast genomförs delvis om ett databasfel uppstår.

### R8 – Ansvarsfördelning

Gemensamma gränsvärden har flyttats till modellerna för att undvika hårdkodade värden på flera ställen.

Kontrollen av maximalt antal utövare ligger fortfarande i repositoryt. Vid vidareutveckling skulle denna kontroll kunna flyttas till en separat service för en tydligare ansvarsfördelning.

### R11 – Repository-interface

Vi har valt att behålla ett gemensamt IWorkoutRepository i stället för att dela upp det i flera mindre interface.

Mindre interface skulle följa Interface Segregation Principle bättre, men vi bedömer att ett gemensamt interface är tillräckligt för projektets nuvarande omfattning.

### Sammanfattning

Vi har prioriterat att åtgärda funktionella fel, förbättra valideringen och minska onödiga databasanrop utan att göra applikationen mer komplicerad än nödvändigt.

Samtliga granskningsärenden, lösningar och genomförda tester redovisas i codereview-log.md.
