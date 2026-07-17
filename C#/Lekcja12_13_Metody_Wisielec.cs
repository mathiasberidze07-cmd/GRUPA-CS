// ============================================================
//  LEKCJA 12 – Zaawansowane metody (z lekcja14.cs i screenshotów)
// ============================================================
// Czego się uczymy:
//   • metody które modyfikują stan (HP, mana)
//   • GetPercent – obliczanie procentów
//   • CzyZyje – sprawdzanie stanu postaci
//   • CzyZaklecie – walidacja many
//   • Attack() z przeciążaniem
//   • dobrze zorganizowany kod z namespace
// ============================================================

using System;

namespace Lekcja12
{
    class PostacRPG
    {
        public string Nick;
        public int    MaxHP;
        public int    CurrentHP;
        public int    Mana;

        public PostacRPG(string nick, int maxHP, int mana)
        {
            Nick      = nick;
            MaxHP     = maxHP;
            CurrentHP = maxHP;   // zaczynamy z pełnym HP
            Mana      = mana;
        }

        public void WyswietlStatus()
        {
            int procent = GetPercent(CurrentHP, MaxHP);
            Console.WriteLine($"[{Nick}] HP: {CurrentHP}/{MaxHP} ({procent}%) | Mana: {Mana}");
        }

        // ---- METODY (ze screenshotów lekcji 12) ----

        // Oblicza procent (np. ile % HP zostało)
        // BŁĄD W ORYGINALE: metoda nazywała się "ImiePostaci" ale
        // robiła coś kompletnie innego – obliczała HP. Poprawiona nazwa:
        static int GetPercent(int obecne, int maksymalne)
        {
            return obecne * 100 / maksymalne;
        }

        // Sprawdza czy postać przeżyje obrazenia
        public bool CzyZyje(int obrazenia)
        {
            CurrentHP -= obrazenia;
            return CurrentHP > 0;
        }

        // Sprawdza czy starczy many na zaklęcie
        public bool CzyZaklecie(int kosztZaklecia)
        {
            if (kosztZaklecia > Mana)
                return false;
            else
                return true;
        }

        // Zużywa manę i zwraca true jeśli zaklęcie rzucono
        public bool RzucZaklecie(int koszt)
        {
            if (!CzyZaklecie(koszt))
            {
                Console.WriteLine($"{Nick}: za mało many! (potrzeba {koszt}, masz {Mana})");
                return false;
            }
            Mana -= koszt;
            Console.WriteLine($"{Nick} rzuca zaklęcie! Mana: {Mana}");
            return true;
        }
    }

    // ============================================================
    // PRZECIĄŻANIE Attack() (overloading) – ze screenshotów lekcji
    // ============================================================
    class Walka
    {
        // Wersja 1 – generyczny atak
        public static void Attack()
        {
            Console.WriteLine("Normalny atak!");
        }

        // Wersja 2 – atak z imieniem
        public static void Attack(string imie)
        {
            Console.WriteLine($"Normalny atak wykonany przez {imie}!");
        }

        // Wersja 3 – atak z imieniem i siłą
        public static void Attack(string imie, int sila)
        {
            Console.WriteLine($"Wzmocniony atak o {sila} punktów, wykonany przez {imie}!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            PostacRPG gracz = new PostacRPG("GP", 100, 50);
            gracz.WyswietlStatus();

            // Testujemy obrażenia
            bool zyje = gracz.CzyZyje(15);
            Console.WriteLine(zyje ? "Przeżył!" : "Zginął...");
            gracz.WyswietlStatus();

            // Testujemy zaklęcia
            gracz.RzucZaklecie(20);   // uda się (mana = 50)
            gracz.RzucZaklecie(20);   // uda się (mana = 30)
            gracz.RzucZaklecie(40);   // nie uda się (mana = 10)

            // Testujemy Attack() z przeciążaniem
            Console.WriteLine();
            Walka.Attack();
            Walka.Attack("Geralt");
            Walka.Attack("Geralt", 25);
        }
    }
}


// ============================================================
//  LEKCJA 13 – Gra: Wisielec (Hangman)
// ============================================================
// Czego się uczymy:
//   • tuple zwracany z metody: (string, int)
//   • char.IsLetter() – czy znak jest literą?
//   • string z tablicy char[]: new string(tablica)
//   • while z wieloma warunkami wyjścia (wygrana / przegrana)
//   • string.Contains(char) – szukanie litery w haśle
//   • formatowanie ekranu: Console.Clear()
//   • licznik prób i odkrytych liter
// ============================================================

namespace Lekcja13
{
    class WisielecProgram
    {
        static void Main(string[] args)
        {
            // Przygotowujemy zasoby gry
            List<string> rysunki   = UtworzRysunki();
            List<string> hasla     = UtworzListeHasel();
            string       haslo     = WylosujHaslo(hasla);

            // ZakryjHaslo zwraca krotkę (tuple): dwa wyniki naraz
            (string hasloWyswietlane, int liczbaNieLiter) = ZakryjHaslo(haslo);

            // Główna pętla gry
            OdgadnijHaslo(haslo, hasloWyswietlane, liczbaNieLiter, rysunki);
        }


        // ============================================================
        // ODGADYWANIE HASŁA – główna logika gry
        // ============================================================
        private static void OdgadnijHaslo(string haslo, string hasloWyswietlane,
                                           int liczbaNieLiter, List<string> rysunki)
        {
            int liczbaPomylek         = 0;
            int liczbaOdslonietychLiter = 0;
            string uzyteLitery        = "";

            int maxPomylek = rysunki.Count - 1;   // tyle rysunków ile prób

            // Gramy dopóki nie odkryjemy wszystkich liter LUB nie skończy się życie
            while (liczbaOdslonietychLiter < haslo.Length - liczbaNieLiter
                   && liczbaPomylek < maxPomylek)
            {
                Console.Clear();
                Console.WriteLine(hasloWyswietlane);
                Console.WriteLine(rysunki[liczbaPomylek]);   // rysunek wisielca
                Console.WriteLine($"Użyte litery: {uzyteLitery}");
                Console.WriteLine($"Pozostałe próby: {maxPomylek - liczbaPomylek}");
                Console.Write("Podaj kolejną literę: ");

                // Pobieramy pierwszą literę wpisanego tekstu
                char litera = Console.ReadLine()[0];
                litera = char.ToUpper(litera);   // normalizujemy do wielkich liter

                // Czy litera była już użyta?
                if (uzyteLitery.Contains(litera))
                {
                    Console.WriteLine("Ta litera już była! Naciśnij Enter...");
                    Console.ReadLine();
                    continue;   // wróć na początek pętli
                }

                // Zapisujemy literę jako użytą
                uzyteLitery += litera;

                // Czy litera jest w haśle?
                if (haslo.ToUpper().Contains(litera) && !hasloWyswietlane.Contains(litera))
                {
                    // Odkrywamy literę we wszystkich miejscach gdzie wystąpiła
                    char[] tablicaHasla = hasloWyswietlane.ToCharArray();
                    for (int i = 0; i < haslo.Length; i++)
                    {
                        if (char.ToUpper(haslo[i]) == litera)
                        {
                            tablicaHasla[i] = litera;
                            liczbaOdslonietychLiter++;
                        }
                    }
                    hasloWyswietlane = new string(tablicaHasla);
                    Console.WriteLine($"✅ Litera '{litera}' jest w haśle!");
                }
                else
                {
                    // Pomyłka – rysujemy kolejną część wisielca
                    liczbaPomylek++;
                    Console.WriteLine($"❌ Nie ma litery '{litera}'!");
                }

                System.Threading.Thread.Sleep(800);   // pauza 0.8s dla efektu
            }

            // ---- EKRAN KOŃCOWY ----
            Console.Clear();
            Console.WriteLine(hasloWyswietlane);

            if (liczbaOdslonietychLiter >= haslo.Length - liczbaNieLiter)
            {
                Console.WriteLine($"\n🎉 BRAWO! WYGRAŁEŚ! Hasło: {haslo}");
            }
            else
            {
                Console.WriteLine(rysunki[liczbaPomylek]);
                Console.WriteLine($"\n💀 PRZEGRAŁEŚ! Hasło to było: {haslo}");
            }
        }


        // ---- Zakrywa litery hasła znakami '_' ----
        // Zwraca krotkę: (zakryte hasło, liczba znaków które NIE są literami)
        private static (string hasloWyswietlane, int liczbaNieLiter) ZakryjHaslo(string haslo)
        {
            int    liczbaNieLiter    = 0;
            char[] hasloWyswietlane  = new char[haslo.Length];

            for (int i = 0; i < haslo.Length; i++)
            {
                char znak = haslo[i];
                if (char.IsLetter(znak))
                    hasloWyswietlane[i] = '_';   // litera → zakrywamy
                else
                {
                    hasloWyswietlane[i] = znak;   // spacja, myślnik itp. → zostawiamy
                    liczbaNieLiter++;
                }
            }

            return (new string(hasloWyswietlane), liczbaNieLiter);
        }


        private static string WylosujHaslo(List<string> hasla)
        {
            Random rng = new Random();
            return hasla[rng.Next(0, hasla.Count)];
        }


        private static List<string> UtworzListeHasel()
        {
            return new List<string>
            {
                "PUBG",
                "FORTNITE",
                "MINECRAFT",
                "WIEDZMIIN",
                "CYBERPUNK"
            };
        }


        // ---- Rysunki wisielca – im więcej błędów, tym dalej na liście ----
        private static List<string> UtworzRysunki()
        {
            return new List<string>
            {
                // [0] Brak błędów
                "  +---+\n  |   |\n      |\n      |\n      |\n      |\n=========",
                // [1]
                "  +---+\n  |   |\n  O   |\n      |\n      |\n      |\n=========",
                // [2]
                "  +---+\n  |   |\n  O   |\n  |   |\n      |\n      |\n=========",
                // [3]
                "  +---+\n  |   |\n  O   |\n /|   |\n      |\n      |\n=========",
                // [4]
                "  +---+\n  |   |\n  O   |\n /|\\  |\n      |\n      |\n=========",
                // [5]
                "  +---+\n  |   |\n  O   |\n /|\\  |\n /    |\n      |\n=========",
                // [6] Koniec gry
                "  +---+\n  |   |\n  O   |\n /|\\  |\n / \\  |\n      |\n========="
            };
        }
    }
}
