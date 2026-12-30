using System;
using System.Collections.Generic;
using System.IO;

namespace DeathNoteKonsola
{
    // STRUKTURA - proste pudełko na dane o celu na mapie
    struct Cel
    {
        public string imie;
        public int rzad;
        public int kolumna;

        public Cel(string imie, int rzad, int kolumna)
        {
            this.imie = imie;
            this.rzad = rzad;
            this.kolumna = kolumna;
        }
    }

    // KLASA - pojedynczy wpis w notatniku Death Note
    class Wpis
    {
        public string nazwisko;
        public string przyczyna;
        public string godzina;

        public Wpis(string nazwisko, string przyczyna, string godzina)
        {
            this.nazwisko = nazwisko;
            this.przyczyna = przyczyna;
            this.godzina = godzina;
        }

        public void Wypisz()
        {
            Console.WriteLine(godzina + " | " + nazwisko + " | Przyczyna: " + przyczyna);
        }
    }

    class Program
    {
        // STAN APLIKACJI
        static List<Wpis> notatnik = new List<Wpis>();
        static Dictionary<string, int> przyczyny = new Dictionary<string, int>();
        static List<Cel> cele = new List<Cel>();
        static char[,] mapaTokio = new char[3, 3]; // mapa 3x3: '.' pusto, 'C' cel, 'L' L
        static int podejrzenieL = 0; // 0% - 100%, przy 100% przegrywasz
        static Random los = new Random();
        static string plik = "deathnote.txt";

        static void Main(string[] args)
        {
            // Słownik przyczyn śmierci -> ile % podejrzenia L dodaje dana przyczyna
            przyczyny.Add("zawał serca", 15);
            przyczyny.Add("wypadek", 25);
            przyczyny.Add("choroba", 10);

            WyczyscNotatnik();
            WygenerujMape();
            PokazWstep();
            

            bool czyDziala = true;
            while (czyDziala)
            {
                Console.Clear();

                // Jeśli L osiągnął 100% podejrzenia - koniec gry
                if (podejrzenieL >= 100)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("+------------------------------+");
                    Console.WriteLine("|          GAME OVER           |");
                    Console.WriteLine("+------------------------------+");
                    Console.ResetColor();
                    Console.WriteLine("\nL Cię namierzył. Poziom podejrzenia osiągnął 100%.");
                    Koniec();
                    break;
                }

                if (cele.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("+------------------------------+");
                    Console.WriteLine("|        MISJA UKOŃCZONA       |");
                    Console.WriteLine("+------------------------------+");
                    Console.ResetColor();
                    Console.WriteLine("\nUdało ci się namierzyć wszystki cele i L cię nie namierzył!");
                    Koniec();
                    break;
                }

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("+------------------------------+");
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("|          DEATH NOTE          |");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("+------------------------------+");

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("| 1. Zapisz nazwisko           |");
                Console.WriteLine("| 2. Pokaż notatnik            |");
                Console.WriteLine("| 3. Mapa Tokio (3x3)          |");
                Console.WriteLine("| 4. Zbadaj dzielnicę          |");
                Console.WriteLine("| 5. Status śledztwa L         |");
                Console.WriteLine("| 0. Wyjście                   |");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("+------------------------------+");
                Console.Write("Podejrzenie L: ");
                if (podejrzenieL >= 70)
                    Console.ForegroundColor = ConsoleColor.Red;
                else
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine(podejrzenieL + "%");
                Console.ResetColor();

                Console.Write("\nWybór: ");
                string wybor = Console.ReadLine() ?? "";
                Console.Clear();

                if (wybor == "1")
                {
                    ZapiszNazwisko();
                    Pauza();
                }
                else if (wybor == "2")
                {
                    PokazNotatnik();
                    Pauza();
                }
                else if (wybor == "3")
                {
                    PokazMape();
                    Pauza();
                }
                else if (wybor == "4")
                {
                    ZbadajDzielnice();
                    Pauza();
                }
                else if (wybor == "5")
                {
                    PokazStatus();
                    Pauza();
                }
                else if (wybor == "0")
                {
                    czyDziala = false;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Nieznana opcja!");
                    Console.ResetColor();
                    Pauza();
                }
            }
        }

        // METODA 1: Losuje mapę Tokio 3x3 z celami i ukrytym L
        static void WygenerujMape()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    mapaTokio[i, j] = '.';
                }
            }

            cele.Clear();
            string[] przykladoweCele = { "Kuroda", "Takahashi", "Sato" };

            for (int k = 0; k < przykladoweCele.Length; k++)
            {
                while (true)
                {
                    int r = los.Next(0, 3);
                    int c = los.Next(0, 3);
                    if (mapaTokio[r, c] == '.')
                    {
                        mapaTokio[r, c] = 'C';
                        cele.Add(new Cel(przykladoweCele[k], r, c));
                        break;
                    }
                }
            }

            // Losowe ukrycie L na wolnym polu
            while (true)
            {
                int r = los.Next(0, 3);
                int c = los.Next(0, 3);
                if (mapaTokio[r, c] == '.')
                {
                    mapaTokio[r, c] = 'L';
                    break;
                }
            }
        }

        // METODA 2: Zapisywanie nazwiska do notatnika
        static void ZapiszNazwisko()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("=== ZAPIS W NOTATNIKU ===\n");
            Console.ResetColor();

            Console.Write("Imię i nazwisko: ");
            string nazwisko = Console.ReadLine() ?? "";
            if (nazwisko.Trim() == "")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nAnulowano — nie wpisano nazwiska.");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("\nDostępne przyczyny (Enter = domyślnie zawał serca):");
            foreach (var p in przyczyny)
            {
                Console.WriteLine("- " + p.Key + " (+" + p.Value + "% podejrzenia)");
            }

            Console.Write("\nPrzyczyna śmierci: ");
            string przyczyna = (Console.ReadLine() ?? "").Trim().ToLower();

            // Klasyczna zasada Death Note: brak przyczyny = zawał serca
            if (przyczyna == "" || !przyczyny.ContainsKey(przyczyna))
            {
                if (przyczyna != "")
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("Nieznana przyczyna — ustawiono domyślną: zawał serca.");
                    Console.ResetColor();
                }
                przyczyna = "zawał serca";
            }

            int wzrost = przyczyny[przyczyna];

            // Losowość: 30% szans na dodatkową wpadkę (np. kamery / ślad)
            if (los.Next(0, 100) < 30)
            {
                wzrost = wzrost + 10;
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("\nL zauważył podejrzany zbieg okoliczności! (+10% ekstra)");
                Console.ResetColor();
            }

            podejrzenieL = podejrzenieL + wzrost;
            if (podejrzenieL > 100) podejrzenieL = 100;

            string godzina = DateTime.Now.ToString("HH:mm");
            Wpis wpis = new Wpis(nazwisko, przyczyna, godzina);
            notatnik.Add(wpis);
            ZapiszDoPliku(wpis);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nZapisano: " + nazwisko + " (" + przyczyna + ")");
            Console.ResetColor();
            Console.WriteLine("Aktualne podejrzenie L: " + podejrzenieL + "%");

            // Sprawdzamy, czy zapisane nazwisko to jeden z celów na mapie
            for (int i = 0; i < cele.Count; i++)
            {
                if (cele[i].imie.ToLower() == nazwisko.Trim().ToLower())
                {
                    mapaTokio[cele[i].rzad, cele[i].kolumna] = '.';
                    cele.RemoveAt(i);

                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("\nCel wyeliminowany z mapy Tokio!");
                    Console.ResetColor();
                    break;
                }
            }
        }

        // METODA 3: Wyświetlanie zapisanych wpisów
        static void PokazNotatnik()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("=== STRONY DEATH NOTE ===\n");
            Console.ResetColor();

            if (notatnik.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("Notatnik jest pusty.");
                Console.ResetColor();
                return;
            }

            for (int i = 0; i < notatnik.Count; i++)
            {
                Console.Write((i + 1) + ". ");
                notatnik[i].Wypisz();
            }
        }

        // Wyświetlanie mapy Tokio 3x3 (tablica dwuwymiarowa)
        static void PokazMape()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("=== MAPA TOKIO ===\n");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("     1   2   3");
            Console.WriteLine("   +-----------+");
            Console.ResetColor();

            for (int i = 0; i < 3; i++)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write(" " + (i + 1) + " | ");
                Console.ResetColor();

                for (int j = 0; j < 3; j++)
                {
                    if (mapaTokio[i, j] == 'C')
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("[C] ");
                    }
                    else if (mapaTokio[i, j] == 'L')
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("[?] "); // L jest ukryty!
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("[.] ");
                    }
                }

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("|");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("   +-----------+");
            Console.WriteLine("\nLegenda: [C] cel, [.] lub [?] nieznana dzielnica");
            Console.ResetColor();
        }

        // Prosta mechanika eksploracji mapy 2D z obsługą błędów
        static void ZbadajDzielnice()
        {
            PokazMape();
            Console.WriteLine();

            int r = 0;
            int c = 0;

            while (true)
            {
                try
                {
                    Console.Write("Podaj rząd (1-3): ");
                    r = int.Parse(Console.ReadLine() ?? "0") - 1;
                    Console.Write("Podaj kolumnę (1-3): ");
                    c = int.Parse(Console.ReadLine() ?? "0") - 1;

                    if (r >= 0 && r < 3 && c >= 0 && c < 3)
                    {
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Wybierz liczby od 1 do 3.");
                        Console.ResetColor();
                    }
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Błąd! Wpisz liczbę całkowitą.");
                    Console.ResetColor();
                }
            }

            if (mapaTokio[r, c] == 'L')
            {
                podejrzenieL = podejrzenieL + 30;
                if (podejrzenieL > 100) podejrzenieL = 100;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nTrafiłaś prosto na L! Podejrzenie rośnie o +30%!");
                Console.ResetColor();
            }
            else if (mapaTokio[r, c] == 'C')
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("\nZnalazłaś cel w tej dzielnicy!");
                for (int i = 0; i < cele.Count; i++)
                {
                    if (cele[i].rzad == r && cele[i].kolumna == c)
                    {
                        Console.WriteLine("Zidentyfikowane nazwisko: " + cele[i].imie);
                    }
                }
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\nW tej dzielnicy jest spokojnie.");
                Console.ResetColor();
            }
        }

        static void PokazStatus()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("=== STATUS ŚLEDZTWA ===\n");
            Console.ResetColor();

            Console.WriteLine("Liczba wpisów w notatniku: " + notatnik.Count);
            Console.WriteLine("Poziom podejrzenia L:      " + podejrzenieL + "%");
            Console.WriteLine("Pozostało celów na mapie:  " + cele.Count);
        }

        static void WyczyscNotatnik()
        {
            try
            {
                notatnik.Clear();
                File.WriteAllText(plik, "");
            }
            catch
            {
                Console.WriteLine("Nie udało się wyczyścić pliku deathnote.txt.");
            }
        }

        static void ZapiszDoPliku(Wpis w)
        {
            try
            {
                string linia = w.godzina + " | " + w.nazwisko + " | " + w.przyczyna + "\n";
                File.AppendAllText(plik, linia);
            }
            catch
            {
                Console.WriteLine("Nie udało się zapisać do pliku.");
            }
        }

        static void WczytajZPliku()
        {
            try
            {
                if (File.Exists(plik))
                {
                    string[] linie = File.ReadAllLines(plik);
                    foreach (string linia in linie)
                    {
                        string[] czesci = linia.Split('|');
                        if (czesci.Length == 3)
                        {
                            string godzina = czesci[0].Trim();
                            string nazwisko = czesci[1].Trim();
                            string przyczyna = czesci[2].Trim();
                            notatnik.Add(new Wpis(nazwisko, przyczyna, godzina));
                        }
                    }
                }
            }
            catch
            {
                Console.WriteLine("Nie udało się wczytać pliku deathnote.txt.");
            }
        }

static void PokazWstep()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("+----------------------------------------------------------+");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("|                        DEATH NOTE                        |");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("+----------------------------------------------------------+");
            Console.ResetColor();

            Console.WriteLine("\nCześć Kira...");
            Console.WriteLine("Widzę, że Twoim celem jest dbanie o dobro na świecie.");
            Console.WriteLine("Także do roboty...\n");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("Naciśnij Enter, aby kontynuować...");
            Console.ResetColor();

            // Czeka dokładnie na wciśnięcie Spacji
            while (Console.ReadKey(true).Key != ConsoleKey.Enter) { }

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\n\n...aha, i jeszcze jedno. Uważaj na L.");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\n Naciśnij Enter, aby otworzyć notatnik...");
            Console.ResetColor();
            Console.ReadLine();
        }
        
        static void Pauza()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\nNaciśnij Enter, aby wrócić do menu...");
            Console.ResetColor();
            Console.ReadLine();
        }

        static void Koniec()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\nKoniec gry...");
            Console.ResetColor();
            Console.ReadLine();
        }
    }
}