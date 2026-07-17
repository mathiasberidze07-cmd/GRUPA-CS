// ============================================================
//  LEKCJA 4 – Warunki if / else if / else – kalkulator
// ============================================================
// Czego się uczymy:
//   • rozbudowane bloki if / else if / else
//   • walidacja danych wejściowych (zabezpieczenie przed błędem)
//   • dzielenie przez zero – obsługa wyjątkowego przypadku
//   • rzutowanie (float) przy dzieleniu całkowitoliczbowym
// ============================================================

using System;

class Lekcja04
{
    static void Main(string[] args)
    {
        // ---- KALKULATOR ----
        Console.WriteLine("=== Kalkulator ===");

        Console.Write("Podaj pierwszą liczbę: ");
        int liczba1 = int.Parse(Console.ReadLine());

        Console.Write("Podaj drugą liczbę: ");
        int liczba2 = int.Parse(Console.ReadLine());

        Console.Write("Podaj znak działania (+, -, *, /): ");
        string znak = Console.ReadLine();

        // if / else if / else – sprawdzamy po kolei każdy przypadek
        if (znak == "+")
        {
            Console.WriteLine($"Wynik: {liczba1 + liczba2}");
        }
        else if (znak == "-")
        {
            Console.WriteLine($"Wynik: {liczba1 - liczba2}");
        }
        else if (znak == "*")
        {
            Console.WriteLine($"Wynik: {liczba1 * liczba2}");
        }
        else if (znak == "/")
        {
            // Zabezpieczenie przed dzieleniem przez zero!
            if (liczba2 == 0)
            {
                Console.WriteLine("Błąd: nie można dzielić przez zero!");
            }
            else
            {
                // Rzutujemy na float, żeby uzyskać wynik ułamkowy
                // Bez rzutowania: 7 / 2 = 3 (całkowite)
                // Z rzutowaniem:  7 / 2 = 3.5 (ułamkowe)
                float wynik = (float)liczba1 / (float)liczba2;
                Console.WriteLine($"Wynik: {wynik}");
            }
        }
        else
        {
            // else – żaden z warunków nie pasował
            Console.WriteLine("Nie ma takiego znaku działania!");
        }


        // ---- DZIEŃ TYGODNIA ----
        Console.Write("\nPodaj numer dnia (1-7): ");
        int dzien = int.Parse(Console.ReadLine());

        if (dzien == 1)
            Console.WriteLine("Poniedziałek");
        else if (dzien == 2)
            Console.WriteLine("Wtorek");
        else if (dzien == 3)
            Console.WriteLine("Środa");
        else if (dzien == 4)
            Console.WriteLine("Czwartek");
        else if (dzien == 5)
            Console.WriteLine("Piątek");
        else if (dzien == 6)
            Console.WriteLine("Sobota");
        else if (dzien == 7)
            Console.WriteLine("Niedziela");
        else
            Console.WriteLine("Nie ma takiego dnia!");


        // ---- SPRAWDZANIE HASŁA ----
        string poprawneHaslo = "maslo123";

        Console.Write("\nPodaj hasło: ");
        string podaneHaslo = Console.ReadLine();

        // Porównanie stringów operatorem ==
        bool czyPoprawne = (podaneHaslo == poprawneHaslo);

        if (czyPoprawne)
            Console.WriteLine("Zalogowano!");
        else
            Console.WriteLine("Błędne hasło!");
    }
}
