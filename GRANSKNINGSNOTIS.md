
# Granskningsnotis (F4)

**Grupp:** Emma och David
**Datum:** 2026-12-07

---

## Vilket område?

ID-genereringen i `Traningsbok-Konsol/Data/MongoWorkoutRepository.cs`,
framför allt metoden:

```csharp
private int GetNextId(string collectionName)
```

Metoden använder klassen Counter och en separat collection
i MongoDB för att generera heltals-ID.

## Vad är svagt?

Vi har valt att behålla heltals-ID i stället för att använda
MongoDB:s inbyggda ObjectId.

Det innebär att vi själva behöver hantera ID-genereringen,
vilket ökar kodens komplexitet och skapar ett beroende av
en separat collection.

Detta kan diskuteras utifrån KISS-principen, eftersom
MongoDB redan har en inbyggd lösning för unika ID.

Vår nuvarande lösning använder dock en atomisk operation
för att öka räknaren och undviker att ID återanvänds
efter borttagning och omstart.

## Vad skulle behöva ändras?

Ett alternativ skulle vara att använda ObjectId.

För att genomföra förändringen skulle vi behöva:

1. Ändra ID-typerna i datamodellerna.
2. Anpassa referenserna mellan modellerna.
3. Uppdatera repositoryt och dess interface.
4. Anpassa menyvalen så att användaren fortfarande kan
   välja träningspass och utövare med enkla nummer.
5. Ta bort Counter och den egna ID-genereringen.
6. Testa samtliga funktioner på nytt.

## Varför har ni inte ändrat det än?

Vi valde att behålla heltals-ID eftersom det passar
konsolapplikationens numrerade menyval och gör det
möjligt att återanvända projektets befintliga modeller
och interface.

Vi bedömer att den nuvarande lösningen är tillräcklig
för projektets omfattning.

Att byta till ObjectId skulle innebära förändringar i
flera delar av applikationen och medföra risk för nya fel.

Vid vidareutveckling av applikationen skulle vi kunna
undersöka om ObjectId är ett bättre alternativ.
