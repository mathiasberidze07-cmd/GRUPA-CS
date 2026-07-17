// ============================================================
//  LEKCJA 7 – List<T>, metody statyczne, ekwipunek gracza
// ============================================================
// Czego się uczymy:
//   • List<string> – dynamiczna lista (w przeciwieństwie do tablicy
//     jej rozmiar może się zmieniać w trakcie działania programu)
//   • Add(), Remove(), RemoveAt(), Clear(), Contains(), Count
//   • foreach – iterowanie po liście
//   • metody statyczne z parametrami i bez
//   • parametry ref / out (przekazywanie przez referencję)
//   • rozdzielanie kodu na metody (czytelność!)
// ============================================================

using System;
using System.Collections.Generic;

class Lekcja07
{
    static void Main(string[] args)
    {
        // ---- LISTA STRING – ekwipunek ----
        // List<string> = lista stringów
        // W odróżnieniu od tablicy możemy dodawać/usuwać elementy
        List<string> ekwipunek = new List<string>();

        // Dostępne przedmioty (tablica – niezmienialny katalog)
        string[] sklep = { "Miecz", "Zbroja", "Łuk", "Mikstura życia", "Kilof" };

        // ---- BŁĄD Z ORYGINAŁU POPRAWIONY ----
        // W oryginalnym kodzie metoda AddItem dodawała item, a potem
        // od razu go usuwała (RemoveAt). To był błąd logiczny!
        // Poprawna wersja: Add dodaje, RemoveAt usuwa (to są DWIE osobne operacje)

        DodajPrzedmiot(ekwipunek, sklep, 0);   // Miecz
        DodajPrzedmiot(ekwipunek, sklep, 2);   // Łuk
        DodajPrzedmiot(ekwipunek, sklep, 3);   // Mikstura życia
        DodajPrzedmiot(ekwipunek, sklep, 7);   // indeks 7 – nie istnieje, obsłużymy błąd

        Console.WriteLine("\n=== Ekwipunek po dodaniu ===");
        WyswietlEkwipunek(ekwipunek);

        // Usuwamy element po indeksie
        UsunPrzedmiotPoIndeksie(ekwipunek, 0);   // usuwa Miecz (indeks 0)

        Console.WriteLine("\n=== Ekwipunek po usunięciu ===");
        WyswietlEkwipunek(ekwipunek);

        // Sprawdzamy czy element jest w liście
        bool maLuk = ekwipunek.Contains("Łuk");
        Console.WriteLine($"\nCzy masz Łuk? {maLuk}");

        Console.WriteLine($"Liczba przedmiotów: {ekwipunek.Count}");

        // Czyścimy całą listę
        ekwipunek.Clear();
        Console.WriteLine($"\nPo wyczyszczeniu: {ekwipunek.Count} przedmiotów");
    }


    // ---- METODA: Dodaj przedmiot ----
    // Parametry: lista do modyfikacji, tablica-sklep, indeks w sklepie
    // void – metoda nic nie zwraca, tylko wykonuje akcję
    static void DodajPrzedmiot(List<string> lista, string[] sklep, int indeks)
    {
        // Walidacja indeksu – czy indeks jest prawidłowy?
        if (indeks < 0 || indeks >= sklep.Length)
        {
            Console.WriteLine($"Błąd: indeks {indeks} jest poza zakresem (sklep ma {sklep.Length} elementów).");
            return;   // return w void – wychodzi z metody wcześniej
        }

        string przedmiot = sklep[indeks];
        lista.Add(przedmiot);   // .Add() dodaje element na koniec listy
        Console.WriteLine($"Dodano: {przedmiot}");
    }


    // ---- METODA: Usuń przedmiot po indeksie ----
    static void UsunPrzedmiotPoIndeksie(List<string> lista, int indeks)
    {
        if (indeks < 0 || indeks >= lista.Count)
        {
            Console.WriteLine("Błąd: nie ma takiego indeksu w ekwipunku.");
            return;
        }

        string usuniety = lista[indeks];
        lista.RemoveAt(indeks);   // .RemoveAt() usuwa element o podanym indeksie
        Console.WriteLine($"Usunięto: {usuniety}");
    }


    // ---- METODA: Wyświetl ekwipunek ----
    // foreach – iteruje po każdym elemencie listy bez użycia indeksu
    static void WyswietlEkwipunek(List<string> lista)
    {
        if (lista.Count == 0)
        {
            Console.WriteLine("(ekwipunek jest pusty)");
            return;
        }

        foreach (string przedmiot in lista)
        {
            Console.WriteLine($"• {przedmiot}");
        }
    }
}
