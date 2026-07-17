// ============================================================
//  LEKCJA 5 – switch / case i enum
// ============================================================
// Czego się uczymy:
//   • switch/case – alternatywa dla długich if/else if
//   • słowo kluczowe break – kończy dany case
//   • default – co zrobić gdy żaden case nie pasuje
//   • enum – własny typ wyliczeniowy (lista stałych wartości)
//   • switch na enumie
// ============================================================

using System;

class Lekcja05
{
    // ---- ENUM – definiujemy POZA metodą Main, ale WEWNĄTRZ klasy ----
    // enum to własny typ danych z ustalonymi wartościami
    // Możemy też przypisać wartości liczbowe (np. dla RPG: poziom mocy)
    enum Profesja
    {
        Mag     = 10,
        Rycerz  = 20,
        Druid   = 30,
        Paladyn = 40
    }

    enum Kierunek
    {
        Polnoc,    // = 0 (domyślnie)
        Poludnie,  // = 1
        Wschod,    // = 2
        Zachod     // = 3
    }

    static void Main(string[] args)
    {
        // ---- SWITCH NA STRINGU – oceny literowe ----
        Console.Write("Podaj ocenę (A/B/C/D/F): ");
        string odp = Console.ReadLine();

        int ocena = 0;   // zmienna na wynik liczbowy oceny

        // switch sprawdza wartość zmiennej i skacze do pasującego case
        switch (odp)
        {
            case "A":
                Console.WriteLine("Świetnie!");
                ocena = 5;
                break;   // break – koniec tego case, wychodzimy ze switch

            case "B":
                Console.WriteLine("Bardzo dobrze!");
                ocena = 4;
                break;

            case "C":
                Console.WriteLine("Dobrze.");
                ocena = 3;
                break;

            case "D":
                Console.WriteLine("OK...");
                ocena = 2;
                break;

            case "F":
                Console.WriteLine("Kiepsko :(");
                ocena = 1;
                break;

            default:   // default – żaden case nie pasował
                Console.WriteLine("Nieprawidłowy wybór!");
                break;
        }

        // Sprawdzamy wynik po switch
        if (ocena >= 2)
            Console.WriteLine("Zdałeś!");
        else if (ocena == 1)
            Console.WriteLine("Nie tym razem...");


        // ---- SWITCH NA ENUMIE ----
        Profesja gracz1 = Profesja.Mag;
        Profesja gracz2 = Profesja.Paladyn;

        Console.WriteLine($"\nGracz1: {gracz1}");   // wypisze: "Mag"
        Console.WriteLine($"Gracz2: {gracz2}");

        // Wartość liczbowa enuma przez rzutowanie
        Console.WriteLine($"Siła Maga: {(int)gracz1}");  // 10

        switch (gracz1)
        {
            case Profesja.Mag:
                Console.WriteLine("Gracz1 jest Magiem – rzuca zaklęcia!");
                break;
            case Profesja.Paladyn:
                Console.WriteLine("Gracz1 jest Palladynem – ma tarczę!");
                break;
            case Profesja.Rycerz:
                Console.WriteLine("Gracz1 jest Rycerzem – mocny atak!");
                break;
            default:
                Console.WriteLine("Nieznana profesja.");
                break;
        }


        // ---- MENU GRY – switch na int ----
        Console.WriteLine("\n=== Menu ===");
        Console.WriteLine("1. Kup");
        Console.WriteLine("2. Sprzedaj");
        Console.WriteLine("3. Wynajmij");
        Console.WriteLine("4. Zakończ");
        Console.Write("Wybór: ");

        int wybor = int.Parse(Console.ReadLine());

        switch (wybor)
        {
            case 1:
                Console.WriteLine("Wybrałeś: KUP");
                break;
            case 2:
                Console.WriteLine("Wybrałeś: SPRZEDAJ");
                break;
            case 3:
                Console.WriteLine("Wybrałeś: WYNAJMIJ");
                break;
            case 4:
                Console.WriteLine("Do zobaczenia!");
                break;
            default:
                Console.WriteLine("Nieprawidłowy wybór!");
                break;
        }
    }
}
