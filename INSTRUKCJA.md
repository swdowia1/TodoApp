# Start krok po kroku (PowerShell)

1. Wymagane: .NET 10 SDK, SQL Server LocalDB (instalator Visual Studio), Git, Codex.
   Do .NET 10 w IDE potrzebne jest Visual Studio 2026; w VS 2022 uzywaj terminala.
2. Utworz projekt:

       cd C:\dysk_d\projekty
       mkdir TodoApp; cd TodoApp
       git init
       dotnet new gitignore
       dotnet new sln -n TodoApp
       dotnet new webapp -o src/TodoApp
       dotnet new xunit -o tests/TodoApp.Tests
       dotnet sln add src/TodoApp tests/TodoApp.Tests
       dotnet add tests/TodoApp.Tests reference src/TodoApp

3. Rozpakuj paczke do folderu TodoApp (AGENTS.md ma lezec obok pliku solution).
4. Uruchom `codex` w tym folderze i zaufaj projektowi. Skille wywolasz przez $nazwa.
5. Pierwsze polecenie:

       $analiza Zaplanuj aplikacje todo z AGENTS.md w malych etapach.

6. Potem po jednym etapie:

       $funkcja Zrealizuj etap 1.

7. Przed commitem:

       Uruchom agenta recenzent dla biezacych zmian.

## Test na telefonie (ta sama siec Wi-Fi)

    dotnet run --project src/TodoApp --urls http://0.0.0.0:5000

Na telefonie otworz http://IP-KOMPUTERA:5000 (IP pokaze `ipconfig`).
Zezwol w zaporze tylko dla sieci prywatnej. Aplikacja nie ma logowania,
wiec nie wystawiaj jej do internetu.
