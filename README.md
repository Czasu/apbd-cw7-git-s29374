# Mini Helpdesk

Prosta aplikacja ASP.NET Core MVC do obslugi zgloszen helpdeskowych.

## Funkcje

- lista zgloszen pod adresem `/Tickets`,
- formularz dodawania zgloszenia pod adresem `/Tickets/Create`,
- zapis zgloszenia razem z pierwszym komentarzem,
- szczegoly zgloszenia pod adresem `/Tickets/Details/{id}`,
- zamykanie zgloszenia przez zmiane statusu na `Closed`,
- walidacja pustego tytulu i pustej tresci pierwszego komentarza,
- wlasne middleware logujace czas obslugi zadania,
- globalna obsluga bledow bez pokazywania stack trace uzytkownikowi,
- testy jednostkowe warstwy Service.

## Uruchomienie aplikacji

1. Uruchom SQL Server Express.
2. Wykonaj skrypt SQL:

```text
MiniHelpdesk.Web/SQL/SQL_QUERIES.sql
```

3. Sprawdz connection string:

```text
MiniHelpdesk.Web/appsettings.json
```

4. Uruchom aplikacje:

```powershell
dotnet run --project MiniHelpdesk.Web
```

Domyslne adresy aplikacji:

```text
http://localhost:5213
https://localhost:7083
```

## Uruchomienie testow

```powershell
dotnet test
```

## Baza danych

Aplikacja uzywa bazy **SQL Server Express**.

Connection string znajduje sie w:

```text
MiniHelpdesk.Web/appsettings.json
```

Skrypt tworzacy baze `MiniHelpdesk` oraz tabele `Tickets` i `TicketComments` znajduje sie w:

```text
MiniHelpdesk.Web/SQL/SQL_QUERIES.sql
```

## Middleware

Middleware pomiaru czasu znajduje sie w:

```text
MiniHelpdesk.Web/Middleware/RequestTimingMiddleware.cs
```

Jest podlaczone w:

```text
MiniHelpdesk.Web/Program.cs
```

Fragment konfiguracji:

```csharp
app.UseMiddleware<RequestTimingMiddleware>();
```

Middleware loguje metode HTTP, sciezke i czas wykonania zadania, np.:

```text
HTTP GET /Tickets executed in 35 ms
```

## Transakcja

Transakcja znajduje sie w repozytorium:

```text
MiniHelpdesk.Web/Repositories/TicketRepository.cs
```

Metoda:

```csharp
CreateWithCommentAsync
```

Zapis zgloszenia i zapis pierwszego komentarza sa wykonywane w jednej transakcji. Jezeli zapis komentarza sie nie uda, wykonywany jest rollback i w bazie nie zostaje ani zgloszenie, ani komentarz.

## Testy

Testy jednostkowe warstwy Service znajduja sie w:

```text
MiniHelpdesk.Tests/TicketServiceTests.cs
```

Testy sprawdzaja:

- poprawne zgloszenie zostaje utworzone,
- pusty `Title` powoduje blad walidacji,
- zamkniecie zgloszenia zmienia status na `Closed`.

## Podzial na warstwy

```text
Controller -> Service -> Repository -> Database
```

- `TicketsController` obsluguje HTTP i wybiera widoki.
- `TicketService` zawiera logike biznesowa i walidacje.
- `TicketRepository` odpowiada za zapis i odczyt danych z bazy.

## Odpowiedzi na pytania

### Dlaczego kolejnosc middleware w Program.cs ma znaczenie?

Middleware wykonuje sie po kolei. Kazdy element moze obsluzyc zadanie, przekazac je dalej albo przerwac pipeline. Zla kolejnosc moze np. pominac routing, autoryzacje albo logowanie.

### Czym rozni sie app.Use od app.Run?

`app.Use` moze wykonac kod przed i po kolejnym middleware, bo dostaje `next`. `app.Run` konczy pipeline i nie przekazuje zadania dalej.

### Dlaczego kontroler nie powinien zawierac calej logiki aplikacji?

Kontroler powinien obslugiwac HTTP i wybierac odpowiedz. Reguly biznesowe powinny byc w serwisie, a dostep do danych w repozytorium. Dzieki temu kod jest czytelniejszy i latwiejszy do testowania.

### Co daje test jednostkowy warstwy Service?

Pozwala sprawdzic logike biznesowa bez uruchamiania aplikacji, widokow i prawdziwej bazy danych.

### Co powinno sie stac, jesli zapis zgloszenia sie uda, ale zapis komentarza zakonczy sie bledem?

Cala transakcja powinna zostac wycofana. W bazie nie powinno zostac ani zgloszenie, ani komentarz.
