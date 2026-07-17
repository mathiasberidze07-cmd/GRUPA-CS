// ============================================================
//  LEKCJA 1 – Zmienne, typy danych, Console.ReadLine / Write
// ============================================================
// Czego się uczymy:
//   • deklarowanie zmiennych (string, int, long, char)
//   • wczytywanie danych od użytkownika: Console.ReadLine()
//   • konwersja tekstu na liczby: int.Parse(), long.Parse()
//   • wyświetlanie wyników: Console.WriteLine()
//   • podstawowy warunek if / else
// ============================================================

using System;

class Lekcja01
{
    static void Main(string[] args)
    {
        // --- 1. Powitanie użytkownika ---
        Console.WriteLine("Witaj w rejestracji gracza!");

        // --- 2. Login (string – tekst) ---
        Console.Write("Twój login: ");
        string login = Console.ReadLine();   // ReadLine() zawsze zwraca string

        // --- 3. Hasło – UWAGA: w prawdziwej aplikacji hasło
        //        powinno być stringiem, nie int-em!
        //        Tutaj zostawiamy int tylko dla ćwiczenia Parse().
        Console.Write("Wpisz hasło (tylko cyfry): ");
        int haslo = int.Parse(Console.ReadLine());   // int.Parse zamienia "123" → 123

        // --- 4. Wiek ---
        Console.Write("Wpisz wiek: ");
        int wiek = int.Parse(Console.ReadLine());

        // --- 5. E-mail ---
        Console.Write("Wpisz e-mail: ");
        string email = Console.ReadLine();

        // --- 6. Nick ---
        Console.Write("Wpisz nick: ");
        string nick = Console.ReadLine();

        // --- 7. Wyświetlamy zebranie danych ---
        Console.WriteLine("\n=== DANE GRACZA ===");
        Console.WriteLine("Login : " + login);
        Console.WriteLine("Wiek  : " + wiek);
        Console.WriteLine("Nick  : " + nick);
        Console.WriteLine("E-mail: " + email);

        // --- 8. Klasa postaci – char (pojedynczy znak) ---
        // Console.ReadKey().KeyChar pobiera jeden klawisz bez Enter
        Console.Write("\nPodaj klasę postaci (W = Wojownik, M = Mag): ");
        char klasaPostaci = Console.ReadKey().KeyChar;
        Console.WriteLine();   // przejście do nowej linii po ReadKey

        // --- 9. Płeć (M / K) ---
        Console.Write("Podaj płeć (M = mężczyzna, K = kobieta): ");
        char plec = Console.ReadKey().KeyChar;
        Console.WriteLine();

        // --- 10. ID gracza – long, bo może być bardzo duże ---
        Console.Write("Podaj ID gracza: ");
        long idGracza = long.Parse(Console.ReadLine());
        Console.WriteLine($"ID gracza: {idGracza}");

        // --- 11. PESEL – long, bo 11 cyfr nie mieści się w int ---
        Console.Write("Podaj PESEL: ");
        long pesel = long.Parse(Console.ReadLine());
        Console.WriteLine($"PESEL: {pesel}");

        // --- 12. Warunek – czy gracz może grać? ---
        // BŁĄD POPRAWIONY: oryginał miał dwa osobne if, przez co
        // osoba w wieku 16-17 lat nie dostawała żadnej informacji.
        if (wiek < 16)
        {
            Console.WriteLine("\nNie możesz grać – jesteś za młody.");
        }
        else if (wiek < 18)
        {
            Console.WriteLine("\nMożesz grać, ale potrzebujesz zgody rodziców.");
        }
        else
        {
            Console.WriteLine("\nMożesz grać – jesteś pełnoletni!");
        }
    }
}
