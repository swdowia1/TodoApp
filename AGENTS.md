# Projekt: TodoApp

## Stos
- .NET 10, ASP.NET Core Razor Pages
- MS SQL (zdlanie workstation id=swHelpdesk.mssql.somee.com;packet size=4096;user id=testsw1_SQLLogin_1;pwd=ftvoclxbua;data source=swHelpdesk.mssql.somee.com;persist security info=False;initial catalog=swHelpdesk;TrustServerCertificate=True)
, Entity Framework Core z migracjami
- Bootstrap z szablonu (bez nowych frameworków JS)
- Testy: xUnit w tests/TodoApp.Tests; aplikacja w src/TodoApp

## Zakres
Zadania: tytuł (wymagany, max 200), opis, termin, priorytet, status zrobione.
Lista z filtrem i stronicowaniem, dodawanie, edycja, usuwanie z potwierdzeniem.

## Zasady
- Niczego nie usuwaj bez mojej zgody (pliki, dane, tabele, migracje, gałęzie).
- Przed `dotnet ef database update`, nową paczką NuGet i zmianą schematu zapytaj.
- Nie zapisuj haseł w repozytorium (user-secrets).
- Mobile first: każda strona działa przy szerokości 360 px.
- Po zmianie kodu uruchom `scripts/verify.ps1`. Maksymalnie 3 próby, potem stop i raport.
- Na końcu wyjaśnij krok po kroku po polsku, co zrobiłeś i jak.

## Skille
analiza, funkcja, naprawa, testy, code-review, mobile-ui

## Agenci (uruchamiaj, gdy o to poproszę)
analityk, programista, recenzent
