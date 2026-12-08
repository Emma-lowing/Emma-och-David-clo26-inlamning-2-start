# Träningsbok – konsol

Träningsbok är en konsolapplikation för att registrera träningspass och övningar, följa veckostatistik och hantera individuella veckomål.

Programmet använder MongoDB för permanent lagring.

## Så kör du

1. Starta en MongoDB-server.
2. Konfigurera `DB_CONNECTION` i projektets user-secrets. Anslutningsinställningen måste innehålla databasnamnet. Se [fullständiga körinstruktioner](../README.md#så-kör-du-projektet).
3. Kör följande från repots rot:

```bash
dotnet build Projekt.slnx
dotnet run --project Traningsbok-Konsol
```

Vid första start mot en tom databas skapas och seedas data automatiskt. Befintliga data finns kvar efter omstart.

## Funktioner

- Registrera och välja mellan upp till fem utövare.
- Registrera, lista, visa och ta bort träningspass.
- Lägga till övningar med namn, set, reps och vikt.
- Hantera egna träningstyper.
- Visa veckoöversikt och övningsstatistik.
- Sätta individuella veckomål per träningstyp.
- Visa målmeddelanden vid 80 och 100 procent utan upprepning samma vecka.

Välj aktiv utövare med menyval 11 innan du använder funktioner som kräver en utövare.

## Struktur

| Del | Ansvar |
|---|---|
| Models | Datamodeller och beräknade statistikresultat |
| Data | MongoDB-repository, Factory och ID-räknare |
| Services | Interface, statistik, träningstyper och målmeddelanden |
| UI | Konsolmenyer, inmatning och val av aktiv utövare |
| Extensions | Gemensam formatering och veckoberäkning |
| Program.cs | Konfiguration och sammankoppling av programmets delar |

Fullständig dokumentation med UML, fältmotiveringar, designmönster, refactoring och AI-deklaration finns i [repots README](../README.md).