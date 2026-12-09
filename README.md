# Lexicon MovieApi

Detta är ett webbapi för att hantera en filmdatabas.

Det är gjort som en lösning på en övningsuppgift 
under en kurs i .NET fullstackutveckling hos Lexicon.

## Versionshantering

API:et finns i två versioner:
* I version 1 returneras paginerade resultat med metadata i HTTP headers
(`X-Pagination` samt `Link`).
* I version 2 returneras paginerade resultat med metadata även i svarets body.
* I version 2 kan man även filtrera filmer efter titel,
  samt skådespelare och regissörer efter namn.
* I version 2 finns även en särskild endpoint för genrer.

## Tester

Det finns tre olika typer av tester:

* Testerna av ActorService använder Moq.
* Testerna av MovieService använder SQLite.
* Testerna av alla Controllers använder SQLite och är integrationstester
  som testar alla lager i applikationen utom den ordinarie databasen.

## Databasen

API:et använder en databas som innehåller information om filmer.
Databasen skapas automatiskt första gången man kör programmet.

Alternativt kan man skapa databasen genom att köra följande
kommando från rotkatalogen:
```
dotnet ef database update --startup-project MovieApi --project MovieData
```

## Frontend

Det finns ett enkelt webbgränssnitt till filmdatabasen skapat med Blazor.

Det är bara en mindre del av API:ets funktioner som är tillgängliga genom
webbgränssnittet.