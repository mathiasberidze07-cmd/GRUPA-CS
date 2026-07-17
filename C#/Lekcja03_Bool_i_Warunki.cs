// ============================================================
//  LEKCJA 3 – Typ bool, warunki if/else, operator ? :
// ============================================================
// Czego się uczymy:
//   • typ bool (true / false)
//   • operatory porównania: == != > < >= <=
//   • operatory logiczne: && (AND)  || (OR)  ! (NOT)
//   • operator trójargumentowy (ternary): warunek ? "tak" : "nie"
//   • łączenie wielu warunków
// ============================================================

using System;

class Lekcja03
{
    static void Main(string[] args)
    {
        // ---- OPERATORY PORÓWNANIA ----
        // Każde porównanie zwraca bool: true albo false
        Console.WriteLine(1 == 1);    // true  (równe)
        Console.WriteLine(1 != 1);    // false (różne)
        Console.WriteLine(1 > 2);     // false (większe)
        Console.WriteLine(1 < 2);     // true  (mniejsze)
        Console.WriteLine(1 >= 1);    // true  (większe lub równe)
        Console.WriteLine(1 <= 1);    // true  (mniejsze lub równe)
        Console.WriteLine("halo" == "hej");  // false – porównanie stringów


        // ---- KINO – czy możesz wejść? ----
        Console.Write("\nIle masz lat? ");
        int wiek = int.Parse(Console.ReadLine());

        Console.Write("Ile masz pieniędzy? ");
        int forsa = int.Parse(Console.ReadLine());

        // && = AND – OBA warunki muszą być spełnione
        bool minionki = (wiek >= 7  && forsa >= 15);
        bool avengers = (wiek >= 15 && forsa >= 25);
        bool avatar   = (wiek >= 18 && forsa >= 30);

        Console.WriteLine($"\nMinionki  (7+ lat, 15+ zł): {minionki}");
        Console.WriteLine($"Avengers (15+ lat, 25+ zł): {avengers}");
        Console.WriteLine($"Avatar   (18+ lat, 30+ zł): {avatar}");

        // Operator ? : (ternary) – skrócona wersja if/else
        // składnia: warunek ? "wynik jeśli true" : "wynik jeśli false"
        string komunikat = minionki ? "Możesz wejść!" : "Nie możesz wejść.";
        Console.WriteLine(komunikat);


        // ---- || (OR) – wystarczy jeden warunek ----
        Console.Write("\nPodaj wzrost (cm): ");
        int wzrost = int.Parse(Console.ReadLine());

        // || = OR – PRZYNAJMNIEJ JEDEN warunek musi być spełniony
        bool czyWejdziesNaAttrakcje = (wiek >= 15 || wzrost > 150);
        Console.WriteLine($"Wchodzisz na atrakcję: {czyWejdziesNaAttrakcje}");


        // ---- PEŁNOLETNIOŚĆ ----
        // BŁĄD Z ORYGINAŁU POPRAWIONY:
        // "wiek = (wiek >= 18)" – nie można przypisać bool do int!
        // Poprawna wersja:
        bool czyPelnoletni = (wiek >= 18);
        Console.WriteLine($"\nCzy jesteś pełnoletni? {czyPelnoletni}");


        // ---- OCENA Z PRZEDMIOTU ----
        Console.Write("\nPodaj trzy oceny (1-6), każda po Enter:\n> ");
        int ocena1 = int.Parse(Console.ReadLine());
        Console.Write("> "); int ocena2 = int.Parse(Console.ReadLine());
        Console.Write("> "); int ocena3 = int.Parse(Console.ReadLine());

        // Dzielimy przez 3.0 (double) żeby dostać ułamek
        double srednia = (ocena1 + ocena2 + ocena3) / 3.0;
        Console.WriteLine($"Twoja średnia: {srednia:F2}");

        // ! (NOT) – odwraca warunek
        bool maszStypendium = (srednia >= 4.75);
        string wynikStypendium = maszStypendium ? "Masz stypendium!" : "Nie masz stypendium.";
        Console.WriteLine(wynikStypendium);
    }
}
