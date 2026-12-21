# Lexicon MovieApi

Detta är ett webbapi för att hantera en filmdatabas.

Det är gjort som en lösning på en övningsuppgift
under en kurs i .NET fullstackutveckling hos Lexicon.

## Versionshantering

API:et finns i två versioner:
* I version 1 returneras paginerade resultat med metadata i HTTP headers
(`X-Pagination` samt `Link`).
* I version 2 returneras paginerade resultat med metadata även i svarets body.
* I version 2 finns även en särskild endpoint för genrer.

## Tester

Det finns tre olika typer av tester:

* Testerna av ActorService använder Moq.
* Testerna av MovieService använder SQLite.
* Testerna av alla Controllers använder SQLite och är integrationstester
  som testar alla lager i applikationen utom den ordinarie databasen.

## Databasen

API:et använder två databaser:
en som innehåller information om filmer, och en för identitetshantering.
Databaserna skapas automatiskt första gången man startar API:et.

Alternativt kan man skapa databaserna genom att köra följande
kommandon från rotkatalogen:
```
dotnet ef database update --context MovieContext --project MovieData --startup-project MovieApi

dotnet ef database update --context IdentityContext --project MovieInfrastructure --startup-project MovieApi
```

## Frontend

Det finns ett enkelt webbgränssnitt till filmdatabasen skapat med Blazor.

Det är bara en mindre del av API:ets funktioner som är tillgängliga genom
webbgränssnittet.

## Arkitektur

Koden är strukturerad enligt principerna för Clean Architecture.

## URL:er

Följande URL:er används för de olika delarna av projektet:

### HTTP

API v1:
<http://localhost:5141/api/v1/movies>

API v2:
<http://localhost:5141/api/v2/movies>

Scalar:
<http://localhost:5141/scalar/>

Blazor-frontend:
<http://localhost:5022>

### HTTPS

API v1:
<https://localhost:7166/api/v1/movies>

API v2:
<https://localhost:7166/api/v2/movies>

Scalar:
<https://localhost:7166/scalar/>

Blazor-frontend:
<https://localhost:7152>
