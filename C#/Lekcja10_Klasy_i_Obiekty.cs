// ============================================================
//  LEKCJA 10 – Klasy i obiekty (OOP – programowanie obiektowe)
// ============================================================
// Czego się uczymy:
//   • class – definicja własnego typu danych
//   • pola (fields) – dane przechowywane w obiekcie
//   • konstruktor – metoda wywoływana przy tworzeniu obiektu (new)
//   • metody instancji – funkcje "należące" do obiektu
//   • public / private – widoczność pól i metod
//   • new – tworzenie nowego obiektu (instancji klasy)
//   • this – odwołanie do aktualnego obiektu
// ============================================================

using System;

// ============================================================
// DEFINICJA KLASY Robot
// Klasa to "przepis" – opisuje jak wygląda każdy Robot.
// Obiekt to konkretny egzemplarz utworzony wg tego przepisu.
// ============================================================
class Robot
{
    // ---- POLA (Fields) – dane przechowywane przez każdy obiekt ----
    // public = widoczne z zewnątrz klasy
    // private = widoczne tylko wewnątrz klasy (lepsza praktyka)
    public string Imie;
    public string Kolor;
    public int    Bateria;   // poziom baterii w %


    // ---- KONSTRUKTOR ----
    // Metoda o tej samej nazwie co klasa, wywołana automatycznie przy "new Robot(...)"
    // Tutaj ustawiamy początkowe wartości pól
    public Robot(string imie, string kolor, int bateria)
    {
        // "this.Imie" odnosi się do pola obiektu, "imie" to parametr konstruktora
        Imie    = imie;
        Kolor   = kolor;
        Bateria = bateria;
        Console.WriteLine($"✅ Stworzono robota: {Imie}");
    }


    // ---- METODY INSTANCJI – "umiejętności" każdego robota ----

    // Zwraca string z danymi robota
    // BŁĄD Z ORYGINAŁU POPRAWIONY: było "bateria" (mała litera, parametr)
    // zamiast "Bateria" (wielka litera, pole klasy)
    public string PrzedstawSie()
    {
        return $"Nazwa: {Imie}, Kolor: {Kolor}, Bateria: {Bateria}%";
    }

    // Oblicza ile godzin robot może jeszcze pracować
    public void Pracuj()
    {
        int godzin = Bateria / 5;   // np. 100% / 5 = 20 godzin pracy
        Console.WriteLine($"{Imie} może jeszcze pracować przez {godzin} godzin.");
    }

    // Ładowanie baterii
    public void Laduj(int procent)
    {
        Bateria += procent;
        if (Bateria > 100) Bateria = 100;   // max 100%
        Console.WriteLine($"{Imie}: bateria naładowana do {Bateria}%");
    }
}


// ============================================================
// DODATKOWE KLASY (z komentarzy w oryginale)
// ============================================================

class Ksiazka
{
    public string Tytul;
    public string Autor;

    // Konstruktor
    public Ksiazka(string tytul, string autor)
    {
        Tytul = tytul;
        Autor = autor;
    }

    public void Wyswietl()
    {
        Console.WriteLine($"Książka: \"{Tytul}\" – {Autor}");
    }
}


class DzienTygodnia
{
    // private – numer dnia dostępny tylko przez metody
    private int Numer;

    public DzienTygodnia(int numer)
    {
        Numer = numer;
    }

    // Przejdź do następnego dnia (z zawijaniem: po 7 → 1)
    public void Nastepny()
    {
        Numer++;
        if (Numer > 7) Numer = 1;
    }

    public void ZmienDzien(int numer)
    {
        Numer = numer;
    }

    // Zwraca skróconą nazwę dnia
    public string NazwaDnia()
    {
        switch (Numer)
        {
            case 1: return "Poniedziałek";
            case 2: return "Wtorek";
            case 3: return "Środa";
            case 4: return "Czwartek";
            case 5: return "Piątek";
            case 6: return "Sobota";
            case 7: return "Niedziela";
            default: return "Nieznany";
        }
    }
}


// ============================================================
// PROGRAM GŁÓWNY
// ============================================================
class Lekcja10
{
    static void Main(string[] args)
    {
        // ---- ROBOTY ----
        // "new Robot(...)" wywołuje konstruktor – tworzy obiekt
        Robot r1 = new Robot("R1", "Biały",  20);
        Robot r2 = new Robot("R2", "Czarny", 80);

        // Wywołujemy metody na konkretnym obiekcie (r1 lub r2)
        Console.WriteLine(r1.PrzedstawSie());
        r1.Pracuj();

        Console.WriteLine(r2.PrzedstawSie());
        r2.Pracuj();

        r1.Laduj(50);   // ładujemy r1
        Console.WriteLine(r1.PrzedstawSie());


        // ---- KSIĄŻKI ----
        Ksiazka k1 = new Ksiazka("Harry Potter", "J.K. Rowling");
        Ksiazka k2 = new Ksiazka("Wiedźmin",     "Andrzej Sapkowski");
        k1.Wyswietl();
        k2.Wyswietl();


        // ---- DZIEŃ TYGODNIA ----
        DzienTygodnia d = new DzienTygodnia(5);   // Piątek
        Console.WriteLine($"\nDzisiaj: {d.NazwaDnia()}");
        d.Nastepny();
        Console.WriteLine($"Jutro:    {d.NazwaDnia()}");
        d.Nastepny();
        Console.WriteLine($"Pojutrze: {d.NazwaDnia()}");
        d.ZmienDzien(1);
        Console.WriteLine($"Po zmianie: {d.NazwaDnia()}");
    }
}
