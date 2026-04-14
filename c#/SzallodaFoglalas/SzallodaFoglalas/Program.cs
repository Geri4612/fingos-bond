using System;
using System.Collections.Generic;
using System.Linq;

namespace SzallodaFoglalas
{
    class Program
    {
        private static readonly List<Foglalas> foglalasok = new List<Foglalas>();
        private static readonly List<int> szobak = Enumerable.Range(101, 20).ToList(); // 101-120 szobák

        static void Main(string[] args)
        {
            Console.Title = "Szállodai Foglalási Rendszer";
            Console.ForegroundColor = ConsoleColor.Cyan;

            
            BetoltMintaAdatok();

            while (true)
            {
                MenuKiir();
                string valasztas = Console.ReadLine() ?? "";

                switch (valasztas)
                {
                    case "1": UjFoglalas(); break;
                    case "2": FoglalasokListazasa(); break;
                    case "3": FoglalasModositasa(); break;
                    case "4": FoglalasTorlese(); break;
                    case "5": SzabadSzobakKeresese(); break;
                    case "6": SzamlaKeszites(); break;
                    case "7": NapiKihasznaltsag(); break;
                    case "0": Console.WriteLine("Kilépés"); return;
                    default: Console.WriteLine("Érvénytelen választás!"); break;
                }

                Console.WriteLine("\nNyomj egy gombot a folytatáshoz...");
                Console.ReadKey();
            }
        }

        static void MenuKiir()
        {
            Console.Clear();
            Console.WriteLine("============================================");
            Console.WriteLine("     SZÁLLODAI FOGLALÁSI RENDSZER");
            Console.WriteLine("============================================");
            Console.WriteLine("1. Új foglalás hozzáadása");
            Console.WriteLine("2. Foglalások listázása");
            Console.WriteLine("3. Foglalás módosítása");
            Console.WriteLine("4. Foglalás törlése");
            Console.WriteLine("5. Szabad szobák keresése");
            Console.WriteLine("6. Számla készítése");
            Console.WriteLine("7. Napi kihasználtság jelentés");
            Console.WriteLine("0. Kilépés");
            Console.WriteLine("============================================");
            Console.Write("Válasszon menüpontot: ");
        }

        //FOGLALÁS KEZELÉSE

        static void UjFoglalas()
        {
            Console.Clear();
            Console.WriteLine("--- Új foglalás ---");

            Console.Write("Szoba szám (101-120): ");
            if (!int.TryParse(Console.ReadLine(), out int szoba) || !szobak.Contains(szoba))
            {
                Console.WriteLine("Érvénytelen szoba szám!");
                return;
            }

            Console.Write("Vendég neve: ");
            string nev = Console.ReadLine() ?? "";

            Console.Write("Érkezés dátuma (év, hónap, nap): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime erkezes))
            {
                Console.WriteLine("Hibás dátum formátum!");
                return;
            }

            Console.Write("Távozás dátuma (év, honap, nap): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime tavozas) || tavozas <= erkezes)
            {
                Console.WriteLine("A távozás dátumának az érkezés után kell lennie!");
                return;
            }

            Console.Write("Ár éjszakánként (Ft): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal ar) || ar <= 0)
            {
                Console.WriteLine("Érvénytelen ár!");
                return;
            }

            if (VanAtfedes(szoba, erkezes, tavozas))
            {
                Console.WriteLine("Hiba: A szoba foglalt");
                return;
            }

            var ujFoglalas = new Foglalas(szoba, nev, erkezes, tavozas, ar);
            foglalasok.Add(ujFoglalas);

            Console.WriteLine("Foglalás rögzítve!");
        }

        static void FoglalasokListazasa()
        {
            Console.Clear();
            Console.WriteLine("--- Összes foglalás ---\n");

            if (!foglalasok.Any())
            {
                Console.WriteLine("Nincs egyetlen foglalás sem.");
                return;
            }

            foreach (var f in foglalasok.OrderBy(x => x.SzobaSzam))
            {
                Console.WriteLine(f);
            }
        }

        static void FoglalasModositasa() {  Console.WriteLine("Módosítás funkciót nem sikerült megcsinálni."); }
        static void FoglalasTorlese() {  Console.WriteLine("Törlés funkciót nem sikerült megcsinálni."); }

        //SZABAD SZOBÁK

        static void SzabadSzobakKeresese()
        {
            Console.Clear();
            Console.WriteLine("--- Szabad szobák keresése ---");

            Console.Write("Érkezés (év, hónap, nap): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime erkezes)) return;

            Console.Write("Távozás (év, hónap, nap): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime tavozas) || tavozas <= erkezes)
            {
                Console.WriteLine("Hibás dátum!");
                return;
            }

            var szabadSzobak = szobak.Where(s => !VanAtfedes(s, erkezes, tavozas)).ToList();

            Console.WriteLine($"\nSzabad szobák ({szabadSzobak.Count} db):");
            if (szabadSzobak.Any())
                Console.WriteLine(string.Join(", ", szabadSzobak));
            else
                Console.WriteLine("Nincs szabad szoba a megadott időszakban. MUHAHAHAHA 😂");
        }

        //3. SZÁMLÁZÁS

        static void SzamlaKeszites()
        {
            Console.Clear();
            Console.WriteLine("--- Számla készítése ---");

            FoglalasokListazasa();

            Console.Write("\nAdd meg a foglalás sorszámát: ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > foglalasok.Count)
            {
                Console.WriteLine("Rossz sorszám!");
                return;
            }

            var f = foglalasok[index - 1];
            int ejszakak = (f.Tavozas - f.Erkezes).Days;
            decimal osszeg = f.Ar * ejszakak;

            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("                SZÁLLODAI SZÁMLA");
            Console.WriteLine(new string('=', 50));
            Console.WriteLine($"Vendég:          {f.VendegNeve}");
            Console.WriteLine($"Szoba:           {f.SzobaSzam}");
            Console.WriteLine($"Érkezés:         {f.Erkezes:yyyy.MM.dd}");
            Console.WriteLine($"Távozás:         {f.Tavozas:yyyy.MM.dd}");
            Console.WriteLine($"Éjszakák száma:  {ejszakak}");
            Console.WriteLine($"Ár/éjszaka:      {f.Ar:N0} Ft");
            Console.WriteLine(new string('-', 50));
            Console.WriteLine($"ÖSSZESEN:        {osszeg:N0} Ft");
            Console.WriteLine(new string('=', 50));
        }

        //4. NAPI KIHASZNÁLTSÁG

        static void NapiKihasznaltsag()
        {
            Console.Clear();
            Console.WriteLine("--- Napi kihasználtság jelentés ---");

            Console.Write("Kezdő dátum (év, hónap, nap): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime kezdo)) return;

            Console.Write("Vég dátum (év, hónap, nap): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime veg) || veg < kezdo)
            {
                Console.WriteLine("Hibás dátum!");
                return;
            }

            Console.WriteLine("\nDátum\t\tFoglalt szobák\tKihasználtság");
            Console.WriteLine(new string('-', 50));

            for (DateTime nap = kezdo; nap <= veg; nap = nap.AddDays(1))
            {
                int foglalt = foglalasok.Count(f => f.Erkezes <= nap && f.Tavozas > nap);
                double szazalek = (double)foglalt / szobak.Count * 100;

                Console.WriteLine($"{nap:év,hónap,nap}\t{foglalt}\t\t{szazalek:F1}%");
            }
        }

        //SEGÉD FÜGGVÉNYEK

        static bool VanAtfedes(int szobaSzam, DateTime erkezes, DateTime tavozas)
        {
            return foglalasok.Any(f =>
                f.SzobaSzam == szobaSzam &&
                f.Erkezes < tavozas &&
                f.Tavozas > erkezes);
        }

        static void BetoltMintaAdatok()
        {
            foglalasok.Add(new Foglalas(101, "Kovács Anna", new DateTime(2026, 4, 10), new DateTime(2026, 4, 15), 22500));
            foglalasok.Add(new Foglalas(105, "Nagy Péter", new DateTime(2026, 4, 12), new DateTime(2026, 4, 18), 19800));
            foglalasok.Add(new Foglalas(112, "Szabó Éva", new DateTime(2026, 4, 20), new DateTime(2026, 4, 25), 24500));
        }
    }
}
