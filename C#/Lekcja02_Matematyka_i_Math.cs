// ============================================================
//  LEKCJA 2 – Obliczenia matematyczne i klasa Math
// ============================================================
// Czego się uczymy:
//   • podstawowe działania: +  -  *  /  %
//   • rzutowanie typów: (float), (int)
//   • klasa Math: Pow, Sqrt, Ceiling, Floor, Abs
//   • obliczanie pola figur geometrycznych
//   • operator modulo (%) – reszta z dzielenia
// ============================================================

using System;

class Lekcja02
{
    static void Main(string[] args)
    {
        // ---- POLE TRAPEZU ----
        // Wzór: P = (a + b) / 2 * h
        double podstawaA = 5;   // pierwsza podstawa
        double podstawaB = 3;   // druga podstawa
        double wysokosc  = 4;   // wysokość trapezu

        double poleTrapezu = (podstawaA + podstawaB) / 2.0 * wysokosc;
        // WAŻNE: dzielimy przez 2.0 (double), a nie 2 (int),
        // żeby nie stracić miejsc po przecinku!

        Console.WriteLine($"Pole trapezu = {poleTrapezu}");   // wynik: 16


        // ---- KLASA MATH ----

        // Math.Pow(podstawa, wykładnik) – potęgowanie
        double potega = Math.Pow(2, 3);   // 2^3 = 8
        Console.WriteLine($"2 do potęgi 3 = {potega}");

        // Math.Sqrt(liczba) – pierwiastek kwadratowy
        double pierwiastek = Math.Sqrt(49);   // √49 = 7
        Console.WriteLine($"Pierwiastek z 49 = {pierwiastek}");

        // Math.Ceiling – zaokrąglenie w górę (sufit)
        double sufit = Math.Ceiling(2.1);   // → 3
        Console.WriteLine($"Sufit z 2.1 = {sufit}");

        // Math.Floor – zaokrąglenie w dół (podłoga)
        double podloga = Math.Floor(2.9);   // → 2
        Console.WriteLine($"Podłoga z 2.9 = {podloga}");


        // ---- PODZIAŁ CUKIERKÓW ----
        int uczniowie = 23;
        int cukierki  = 60;

        int naUcznia = cukierki / uczniowie;        // dzielenie całkowite (bez reszty)
        int reszta   = cukierki % uczniowie;        // % = reszta z dzielenia

        // rzutowanie (float) – chwilowo traktujemy int jako float
        float dokladnie = (float)cukierki / (float)uczniowie;

        Console.WriteLine($"\nW klasie jest {uczniowie} uczniów, a cukierków {cukierki}.");
        Console.WriteLine($"Każdy dostanie po {naUcznia} cukierki.");
        Console.WriteLine($"Dokładny wynik: {dokladnie:F2} cukierka na osobę.");
        Console.WriteLine($"Nauczycielowi zostanie {reszta} cukierków.");


        // ---- MINI KALKULATOR (z klawiatury) ----
        Console.WriteLine("\n=== Mini kalkulator ===");
        Console.Write("Liczba 1: ");
        double l1 = double.Parse(Console.ReadLine());
        Console.Write("Liczba 2: ");
        double l2 = double.Parse(Console.ReadLine());

        Console.WriteLine($"{l1} + {l2} = {l1 + l2}");
        Console.WriteLine($"{l1} - {l2} = {l1 - l2}");
        Console.WriteLine($"{l1} * {l2} = {l1 * l2}");
        if (l2 != 0)
            Console.WriteLine($"{l1} / {l2} = {l1 / l2:F4}");
        else
            Console.WriteLine("Nie można dzielić przez zero!");
    }
}
