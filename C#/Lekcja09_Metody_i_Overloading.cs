// ============================================================
//  LEKCJA 9 – Metody: parametry, return, przeciążanie (overloading)
// ============================================================
// Czego się uczymy:
//   • void vs zwracanie wartości (return typ)
//   • parametry wejściowe metody
//   • przeciążanie metod (overloading) – ta sama nazwa, różne parametry
//   • metody jako "klocki" – każda robi jedną rzecz
//   • GetPercent – obliczanie % HP
//   • Attack – wersja bez parametrów, z imieniem, z imieniem i siłą
//   • CzyZaklecie – bool z warunkiem
// ============================================================

using System;

class Lekcja09
{
    static void Main(string[] args)
    {
        // ---- STATYSTYKI POSTACI ----
        string nick    = "GP";
        int maxHP      = 100;
        int currentHP  = 90;
        int sila       = 5;
        int zrecznosc  = 7;
        int inteligencja = 10;
        int monety     = 100;

        // Wywołujemy metodę – przekazujemy wszystkie dane jako parametry
        WyswietlStatystyki(nick, maxHP, currentHP, sila, zrecznosc, inteligencja);

        // GetPercent – zwraca int, więc możemy go użyć w Console.WriteLine
        int procentHP = GetPercent(currentHP, maxHP);
        Console.WriteLine($"HP: {currentHP}/{maxHP} ({procentHP}%)");


        // ---- PRZECIĄŻANIE METOD (OVERLOADING) ----
        // Ta sama nazwa Attack(), ale różne wersje zależnie od parametrów.
        // C# sam wybiera odpowiednią wersję na podstawie podanych argumentów.
        Attack();                    // wersja bez parametrów
        Attack("Geralt");            // wersja z imieniem
        Attack("Geralt", 15);        // wersja z imieniem i siłą


        // ---- CZY MOŻNA RZUCIĆ ZAKLĘCIE? ----
        int kosztZaklecia = 20;
        int obecnaMana    = 15;

        // Metoda zwraca bool – używamy go w warunku
        bool moznaRzucic = CzyZaklecie(kosztZaklecia, obecnaMana);
        if (moznaRzucic)
            Console.WriteLine("Rzucasz zaklęcie!");
        else
            Console.WriteLine("Za mało many!");


        // ---- CZY POSTAĆ ŻYJE PO OBRAŻENIACH? ----
        int obrazenia = 15;
        bool zyje = CzyZyje(currentHP, obrazenia);
        Console.WriteLine(zyje ? "Postać przeżyła!" : "Postać zginęła...");


        // ---- DRUGA POSTAĆ ----
        string nick2       = "FN";
        int maxHP2         = 80;
        int currentHP2     = 80;
        int sila2          = 6;
        int zrecznosc2     = 10;
        int inteligencja2  = 6;

        WyswietlStatystyki(nick2, maxHP2, currentHP2, sila2, zrecznosc2, inteligencja2);
    }


    // ---- METODY ----

    // void – metoda nic nie zwraca, tylko wyświetla
    static void WyswietlStatystyki(string imie, int maksHP, int obecneHP,
                                    int sila, int zrecznosc, int intel)
    {
        Console.WriteLine($"\n=== Postać: {imie} ===");
        Console.WriteLine($"HP          : {obecneHP}/{maksHP}");
        Console.WriteLine($"Siła        : {sila}");
        Console.WriteLine($"Zręczność   : {zrecznosc}");
        Console.WriteLine($"Inteligencja: {intel}");
    }

    // int – metoda zwraca liczbę całkowitą
    // Oblicza ile procent stanowi "obecne" z "maksymalne"
    static int GetPercent(int obecne, int maksymalne)
    {
        return obecne * 100 / maksymalne;
        //     ↑ wynik tej operacji jest "wysyłany" z powrotem do miejsca wywołania
    }

    // bool – zwraca true/false: czy postać żyje po obrażeniach?
    static bool CzyZyje(int obecneHP, int obrazenia)
    {
        obecneHP -= obrazenia;   // odejmujemy obrażenia
        return obecneHP > 0;     // true jeśli HP > 0
    }

    // bool – czy mana wystarczy na zaklęcie?
    static bool CzyZaklecie(int kosztZaklecia, int obecnaMana)
    {
        if (kosztZaklecia > obecnaMana)
            return false;
        else
            return true;
        // Krócej można napisać: return kosztZaklecia <= obecnaMana;
    }


    // ---- PRZECIĄŻANIE METOD – trzy wersje Attack() ----

    // Wersja 1: bez parametrów – generyczny atak
    static void Attack()
    {
        Console.WriteLine("Normalny atak!");
    }

    // Wersja 2: z imieniem – wiemy kto atakuje
    static void Attack(string imie)
    {
        Console.WriteLine($"Normalny atak wykonany przez {imie}!");
    }

    // Wersja 3: z imieniem i siłą – pełna informacja
    static void Attack(string imie, int sila)
    {
        Console.WriteLine($"Wzmocniony atak o {sila} punktów, wykonany przez {imie}!");
    }
}
