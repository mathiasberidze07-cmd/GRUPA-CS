// ============================================================
//  LEKCJA 6 – Pętle for / while, tablice, klasa Random
// ============================================================
// Czego się uczymy:
//   • pętla for – gdy wiemy ile razy się powtórzy
//   • pętla while – gdy nie wiemy ile razy (warunek logiczny)
//   • tablice int[] i string[] – zbiór elementów tego samego typu
//   • tablica[i] – dostęp przez indeks (od 0!)
//   • tablica.Length – długość tablicy
//   • Random – losowanie liczb
//   • znajdowanie max/min w tablicy
//   • potęgi liczby 2 (zadanie z lekcji)
// ============================================================

using System;

class Lekcja06
{
    static void Main(string[] args)
    {
        // ---- TABLICA STRING[] ----
        // Tablica to zestaw zmiennych tego samego typu pod jedną nazwą
        // Indeksy zaczynają się od 0!
        string[] filmy = { "Minionki", "Avengers", "Hulk", "Air Man" };

        Console.WriteLine("=== Filmy ===");
        for (int i = 0; i < filmy.Length; i++)
        {
            // i=0: filmy[0]="Minionki", i=1: filmy[1]="Avengers" ...
            Console.WriteLine($"[{i}] {filmy[i]}");
        }


        // ---- TABLICA INT[] Z RANDOM ----
        Random maszynaLosujaca = new Random();
        // Random.Next(min, max) – losuje liczbę od min do max-1
        // np. Next(1, 101) daje liczby 1-100

        int[] tablica = new int[5];   // tworzymy tablicę 5 intów (wszystkie = 0)

        Console.WriteLine("\n=== Losowe liczby ===");
        for (int i = 0; i < tablica.Length; i++)
        {
            tablica[i] = maszynaLosujaca.Next(1, 101);   // losuje 1-100
            Console.WriteLine($"tablica[{i}] = {tablica[i]}");
        }

        // Suma wszystkich elementów
        int suma = 0;
        for (int i = 0; i < tablica.Length; i++)
        {
            suma += tablica[i];   // suma += x to skrót od: suma = suma + x
        }
        Console.WriteLine($"Suma wszystkich elementów = {suma}");


        // ---- ZNAJDOWANIE MAKSIMUM ----
        // Zaczynamy od założenia że pierwszy element jest największy
        int najwieksza = tablica[0];
        for (int i = 1; i < tablica.Length; i++)   // zaczynamy od 1, bo 0 już mamy
        {
            if (tablica[i] > najwieksza)
                najwieksza = tablica[i];   // aktualizujemy gdy znajdziemy większy
        }
        Console.WriteLine($"Największa liczba: {najwieksza}");


        // ---- TABLICA DYNAMICZNA (rozmiar z klawiatury) ----
        Console.Write("\nPodaj rozmiar tablicy: ");
        int rozmiar = int.Parse(Console.ReadLine());
        int[] tab = new int[rozmiar];   // rozmiar tablicy z klawiatury!

        for (int i = 0; i < tab.Length; i++)
        {
            tab[i] = maszynaLosujaca.Next(1, 50);
        }

        Console.WriteLine("Zawartość tablicy:");
        for (int i = 0; i < tab.Length; i++)
        {
            Console.Write(tab[i] + " ");
        }
        Console.WriteLine();


        // ---- POTĘGI LICZBY 2 ----
        // Zadanie: wylicz i zapisz potęgi 2 od 2^1 do 2^7
        int[] potega = new int[7];
        int wynik = 1;
        for (int i = 0; i < potega.Length; i++)
        {
            wynik *= 2;        // wynik = wynik * 2
            potega[i] = wynik; // zapisujemy kolejną potęgę
        }

        Console.WriteLine("\nPotęgi liczby 2:");
        for (int i = 0; i < potega.Length; i++)
        {
            Console.WriteLine($"2^{i + 1} = {potega[i]}");
        }


        // ---- PĘTLA WHILE – działa dopóki warunek jest true ----
        Console.WriteLine("\n=== Licznik while ===");
        int licznik = 0;
        while (licznik < 5)
        {
            Console.WriteLine($"licznik = {licznik}");
            licznik++;   // licznik++ to skrót od: licznik = licznik + 1
        }
        // Gdy licznik == 5, warunek (licznik < 5) staje się false → pętla kończy się


        // ---- NAPIS (STRING) JAKO TABLICA ZNAKÓW ----
        // String to ciąg char-ów, można po nim iterować jak po tablicy
        string napis = "Wiedzmiin";
        Console.WriteLine($"\nNapis: {napis}");
        Console.WriteLine($"Długość: {napis.Length}");

        for (int i = 0; i < napis.Length; i++)
        {
            Console.Write(napis[i] + " ");   // każda litera oddzielnie
        }
        Console.WriteLine();
        Console.WriteLine($"Typ znaku: {napis[0].GetType()}");  // System.Char
    }
}
