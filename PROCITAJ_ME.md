# Projekat 2 — LDPC (C# .NET 8, SR)

Parametri: n=15, m=9, wr=5, wc=3.

## Komande
```
dotnet build
dotnet run --project LDPC-Projekat2.csproj -- gen-h 12345 stampaj
dotnet run --project LDPC-Projekat2.csproj -- rastojanje 12345
dotnet run --project LDPC-Projekat2.csproj -- sindrom-tabela 12345
dotnet run --project LDPC-Projekat2.csproj -- gallagerB-test 12345 20
dotnet run --project LDPC-Projekat2.csproj -- sve 12345
```
Seed postavi na tvoj **broj indeksa**.

- `gen-h`: generiše H i (opciono) štampa matricu i težine redova/kolona.
- `sindrom-tabela`: pravi tabelu sindroma → minimalni korektor; upis u `IZVESTAJ2.txt`.
- `rastojanje`: računa kodno rastojanje (min težina nenultog kodnog reči).
- `gallagerB-test`: traži najmanju težinu greške koju Gallager B (th0=th1=0.5) ne ispravlja.
- `sve`: pravi kompletan izveštaj u `IZVESTAJ2.txt`.
