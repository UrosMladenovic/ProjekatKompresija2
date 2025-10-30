// ================================================
// Projekat 2 — LDPC (n=15, n-k=9, wr=5, wc=3)
// - Generisanje H (3 grupe redova; prva deterministička, 2. i 3. koriste RNG sa seed-om)
// - Tabela sindroma i korektora i kodno rastojanje
// - Gallager B (th0=th1=0.5) i pronalaženje minimalne neispravljive greške
// ================================================
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Kod;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            IspisiPomoc();
            return;
        }

        try
        {
            switch (args[0])
            {
                case "gen-h":
                {
                    int seed = int.Parse(args[1]);
                    bool stampaj = args.Length>=3;
                    var H = HGenerator.GenerisiH(seed);
                    if (stampaj) Stampaj(H);
                    break;
                }
                case "sindrom-tabela":
                {
                    int seed = int.Parse(args[1]);
                    var H = HGenerator.GenerisiH(seed);
                    var tabela = SindromTabela.NapraviTabeluMinimalnihKorektora(H);
                    using var sw = new StreamWriter("IZVESTAJ2.txt", append: false);
                    sw.WriteLine("=== Tabela sindroma (minimalni korektori) ===");
                    sw.WriteLine($"Seed: {seed}");
                    sw.WriteLine($"Dimenzije H: {H.Redovi} x {H.Kolone} (wr=5, wc=3)");
                    sw.WriteLine("Syndrome (bin) : err (hex) , tezina");
                    foreach (var (syn, info) in tabela.OrderBy(k=>k.Key))
                    {
                        sw.WriteLine($"{Convert.ToString(syn,2).PadLeft(H.Redovi,'0')} : 0x{info.error:X} , {info.weight}");
                    }
                    Console.WriteLine("Upisano u IZVESTAJ2.txt");
                    break;
                }
                case "rastojanje":
                {
                    int seed = int.Parse(args[1]);
                    var H = HGenerator.GenerisiH(seed);
                    int d = KodneMetode.KodnoRastojanje(H);
                    Console.WriteLine($"Kodno rastojanje (min tezina nenultog kodnog reci): d = {d}");
                    break;
                }
                case "gallagerB-test":
                {
                    int seed = int.Parse(args[1]);
                    int maxIter = args.Length>=3 ? int.Parse(args[2]) : 20;
                    var H = HGenerator.GenerisiH(seed);
                    int wfail = GallagerB.NadjiMinimalnuNeispravljivuGresku(H, maxIter, 0.5, 0.5, out int eMask);
                    Console.WriteLine($"Minimalna tezina greske koju GB ne ispravlja (th0=th1=0.5): {wfail}");
                    Console.WriteLine($"Primer greske (hex): 0x{eMask:X}");
                    break;
                }
                case "sve":
                {
                    int seed = int.Parse(args[1]);
                    var H = HGenerator.GenerisiH(seed);
                    using var sw = new StreamWriter("IZVESTAJ2.txt", append: false);
                    sw.WriteLine("=== PROJEKAT 2 — LDPC izvestaj ===");
                    sw.WriteLine($"Seed (broj indeksa): {seed}");
                    sw.WriteLine($"Parametri: n=15, m=n-k=9, wr=5, wc=3");
                    sw.WriteLine();
                    sw.WriteLine("Matrica H (9x15):");
                    for (int r=0;r<H.Redovi;r++)
                        sw.WriteLine(string.Join("", Enumerable.Range(0,H.Kolone).Select(c=>H[r,c] ? "1":"0")));
                    sw.WriteLine();
                    int d = KodneMetode.KodnoRastojanje(H);
                    sw.WriteLine($"Kodno rastojanje: d = {d}");
                    sw.WriteLine();
                    sw.WriteLine("Tabela sindroma (minimalni korektori):");
                    var tabela = SindromTabela.NapraviTabeluMinimalnihKorektora(H);
                    foreach (var (syn, info) in tabela.OrderBy(k=>k.Key))
                        sw.WriteLine($"{Convert.ToString(syn,2).PadLeft(H.Redovi,'0')} : 0x{info.error:X} , w={info.weight}");
                    sw.WriteLine();
                    int wfail = GallagerB.NadjiMinimalnuNeispravljivuGresku(H, 20, 0.5, 0.5, out int eMask);
                    sw.WriteLine($"GallagerB (th0=th1=0.5): minimalna tezina neispravljive greske = {wfail}");
                    sw.WriteLine($"Primer maske greske: 0x{eMask:X}");
                    sw.WriteLine();
                    sw.WriteLine("Napomena: Polazimo od nula kodne reči, primljeno=y=e. Ako posle max iteracija sindrom!=0 — neuspeh.");
                    Console.WriteLine("Zavrseno. Pogledaj IZVESTAJ2.txt");
                    break;
                }
                default:
                    IspisiPomoc();
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Greska: " + ex.Message);
        }
    }

    static void IspisiPomoc()
    {
        Console.WriteLine(@"Korišćenje:
  dotnet run --project LDPC-Projekat2.csproj -- gen-h <seed> [stampaj]
  dotnet run --project LDPC-Projekat2.csproj -- sindrom-tabela <seed>
  dotnet run --project LDPC-Projekat2.csproj -- rastojanje <seed>
  dotnet run --project LDPC-Projekat2.csproj -- gallagerB-test <seed> [maxIter=20]
  dotnet run --project LDPC-Projekat2.csproj -- sve <seed>
");
    }

    static void Stampaj(GF2Matrica H)
    {
        Console.WriteLine($"H ({H.Redovi}x{H.Kolone})");
        for (int r=0;r<H.Redovi;r++)
            Console.WriteLine(string.Join("", Enumerable.Range(0,H.Kolone).Select(c=>H[r,c] ? "1":"0")));
        Console.WriteLine();
        Console.WriteLine("wr = " + string.Join(", ", Enumerable.Range(0,H.Redovi).Select(r=>H.RednaTezina(r))));
        Console.WriteLine("wc = " + string.Join(", ", Enumerable.Range(0,H.Kolone).Select(c=>H.KolonskaTezina(c))));
    }
}
