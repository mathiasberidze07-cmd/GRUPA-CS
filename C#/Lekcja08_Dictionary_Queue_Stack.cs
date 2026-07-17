// ============================================================
//  LEKCJA 8 – Dictionary, Queue, Stack, tablica 2D
// ============================================================
// Czego się uczymy:
//   • Dictionary<K,V> – słownik klucz → wartość (jak mapa)
//   • Queue<T> – kolejka FIFO (pierwszy wchodzi, pierwszy wychodzi)
//     np. kolejka graczy do walki
//   • Stack<T> – stos LIFO (ostatni wchodzi, pierwszy wychodzi)
//     np. historia ruchów (Undo)
//   • int[,] – tablica dwuwymiarowa (siatka / mapa)
//   • pełne menu ekwipunku z wagą przedmiotów
// ============================================================

using System;
using System.Collections.Generic;

class Lekcja08
{
    static void Main(string[] args)
    {
        // ================================================
        // DICTIONARY<string, int> – słownik przedmiotów
        // klucz = nazwa przedmiotu, wartość = waga
        // ================================================
        // BŁĄD Z ORYGINAŁU POPRAWIONY:
        // "Antidotum" było wpisane dwa razy – Dictionary nie pozwala
        // na duplikaty kluczy, program rzucał wyjątek!
        Dictionary<string, int> przedmioty = new Dictionary<string, int>()
        {
            { "Mikstura",   1 },
            { "Antidotum",  1 },   // usuniętych zduplikowany wpis
            { "Miecz",      5 },
            { "Zbroja",     8 },
            { "Łuk",        3 }
        };

        int maxWaga = 25;
        List<string> ekwipunek = new List<string>();


        // ================================================
        // QUEUE<string> – kolejka graczy do tury
        // Enqueue = dodaj na koniec kolejki
        // Dequeue = pobierz z początku kolejki (i usuń)
        // Peek    = podejrzyj pierwszy element (bez usuwania)
        // ================================================
        Queue<string> kolejkaTur = new Queue<string>();
        kolejkaTur.Enqueue("Wojownik");
        kolejkaTur.Enqueue("Mag");
        kolejkaTur.Enqueue("Łucznik");

        Console.WriteLine("=== Kolejka tur ===");
        WyswietlKolejke(kolejkaTur);

        // Peek – patrzymy kto jest następny BEZ usuwania
        Console.WriteLine($"Następny atakujący: {kolejkaTur.Peek()}");

        // NastepnaTura – przesuwa kolejkę (aktualny gracz idzie na koniec)
        NastepnaTura(kolejkaTur);
        Console.WriteLine("\nPo przesunięciu kolejki:");
        WyswietlKolejke(kolejkaTur);


        // ================================================
        // STACK<string> – historia ruchów (Undo / Cofnij)
        // Push = dołóż na wierzch stosu
        // Pop  = zdejmij z wierzchu (i usuń)
        // Peek = podejrzyj wierzch (bez usuwania)
        // ================================================
        Stack<string> historiaRuchow = new Stack<string>();
        historiaRuchow.Push("lewo");
        historiaRuchow.Push("prawo");
        historiaRuchow.Push("dół");
        historiaRuchow.Push("góra");   // "góra" jest na wierzchu

        Console.WriteLine("\n=== Historia ruchów (od najnowszego) ===");
        WyswietlStos(historiaRuchow);

        // Cofamy ostatni ruch
        CofnijRuch(historiaRuchow);
        Console.WriteLine("\nPo cofnięciu:");
        WyswietlStos(historiaRuchow);


        // ================================================
        // MENU EKWIPUNKU
        // ================================================
        bool running = true;
        while (running)
        {
            Console.Clear();
            WyswietlEkwipunek(ekwipunek, przedmioty, maxWaga);
            WyswietlMenu();

            string wybor = Console.ReadLine() ?? "";

            if (wybor == "1")
            {
                // Pokaż sklep
                Console.Clear();
                WyswietlSklep(przedmioty);
                Pauza();
            }
            else if (wybor == "2")
            {
                // Dodaj przedmiot
                Console.Clear();
                WyswietlSklep(przedmioty);
                Console.Write("\nNazwa przedmiotu do dodania: ");
                string nazwa = (Console.ReadLine() ?? "").Trim();

                if (!przedmioty.ContainsKey(nazwa))
                {
                    Console.WriteLine("❌ Nie ma takiego przedmiotu w sklepie.");
                    Pauza(); continue;
                }

                int obecnaWaga = ObliczWage(ekwipunek, przedmioty);
                int wagaPrzedmiotu = przedmioty[nazwa];

                if (obecnaWaga + wagaPrzedmiotu > maxWaga)
                {
                    Console.WriteLine($"❌ Za ciężkie! Brakuje {wagaPrzedmiotu - (maxWaga - obecnaWaga)} kg miejsca.");
                    Pauza(); continue;
                }

                ekwipunek.Add(nazwa);
                Console.WriteLine($"✅ Dodano: {nazwa} (waga: {wagaPrzedmiotu})");
                Pauza();
            }
            else if (wybor == "3")
            {
                // Usuń przedmiot
                if (!ekwipunek.Contains(wybor))
                {
                    Console.Write("\nNazwa przedmiotu do usunięcia: ");
                    string nazwa = (Console.ReadLine() ?? "").Trim();

                    if (!ekwipunek.Contains(nazwa))
                    {
                        Console.WriteLine("❌ Nie masz tego przedmiotu.");
                        Pauza(); continue;
                    }

                    ekwipunek.Remove(nazwa);
                    Console.WriteLine($"✅ Usunięto: {nazwa}");
                    Pauza();
                }
            }
            else if (wybor == "4")
            {
                ekwipunek.Clear();
                Console.WriteLine("🧹 Ekwipunek wyczyszczony.");
                Pauza();
            }
            else if (wybor == "5")
            {
                Console.WriteLine("🏰 Wyruszasz do lochu!");
                Pauza();
                running = false;
            }
            else
            {
                Console.WriteLine("❌ Nieprawidłowy wybór.");
                Pauza();
            }
        }


        // ================================================
        // TABLICA 2D – mapa/siatka
        // int[,] to tablica o wierszach i kolumnach
        // ================================================
        int[,] mapa = new int[3, 3]
        {
            { 1, 0, 0 },
            { 0, 2, 0 },
            { 0, 0, 3 }
        };

        Console.WriteLine("\n=== Mapa (tablica 2D) ===");
        for (int wiersz = 0; wiersz < 3; wiersz++)
        {
            for (int kolumna = 0; kolumna < 3; kolumna++)
            {
                Console.Write(mapa[wiersz, kolumna] + " ");
            }
            Console.WriteLine();   // nowa linia po każdym wierszu
        }
    }


    // ---- Metody pomocnicze ----

    static void WyswietlKolejke(Queue<string> kolejka)
    {
        foreach (string gracz in kolejka)
            Console.WriteLine($"  → {gracz}");
    }

    static void NastepnaTura(Queue<string> kolejka)
    {
        // Dequeue usuwa z początku, Enqueue dodaje na koniec
        string obecny = kolejka.Dequeue();
        kolejka.Enqueue(obecny);
    }

    static void WyswietlStos(Stack<string> stos)
    {
        if (stos.Count == 0) { Console.WriteLine("  (pusty)"); return; }
        foreach (string ruch in stos)
            Console.WriteLine($"  ↑ {ruch}");
    }

    static void CofnijRuch(Stack<string> stos)
    {
        if (stos.Count == 0) { Console.WriteLine("Brak ruchów do cofnięcia."); return; }
        string ostatni = stos.Pop();
        Console.WriteLine($"Cofnięto ruch: {ostatni}");
    }

    static int ObliczWage(List<string> ekwipunek, Dictionary<string, int> przedmioty)
    {
        int suma = 0;
        foreach (string nazwa in ekwipunek)
            if (przedmioty.ContainsKey(nazwa))
                suma += przedmioty[nazwa];
        return suma;
    }

    static void WyswietlSklep(Dictionary<string, int> przedmioty)
    {
        Console.WriteLine("=== SKLEP ===");
        foreach (var pozycja in przedmioty)
            Console.WriteLine($"  {pozycja.Key,-15} waga: {pozycja.Value}");
    }

    static void WyswietlEkwipunek(List<string> ekwipunek, Dictionary<string, int> przedmioty, int maxWaga)
    {
        Console.WriteLine("=== EKWIPUNEK ===");
        if (ekwipunek.Count == 0)
            Console.WriteLine("  (pusty)");
        else
            foreach (string nazwa in ekwipunek)
                Console.WriteLine($"  • {nazwa} (waga: {przedmioty[nazwa]})");

        int waga = ObliczWage(ekwipunek, przedmioty);
        Console.WriteLine($"Łączna waga: {waga}/{maxWaga}");
    }

    static void WyswietlMenu()
    {
        Console.WriteLine("\n=== MENU ===");
        Console.WriteLine("1) Pokaż sklep");
        Console.WriteLine("2) Dodaj przedmiot");
        Console.WriteLine("3) Usuń przedmiot");
        Console.WriteLine("4) Wyczyść ekwipunek");
        Console.WriteLine("5) Wyjście do lochu");
        Console.Write("Wybór: ");
    }

    static void Pauza()
    {
        Console.WriteLine("\nNaciśnij dowolny klawisz...");
        Console.ReadKey(true);
    }
}
