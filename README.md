# 🚀 Podstawy C# (.NET)

> 📚 Krótki poradnik dla początkujących programistów C#.

---

# 📑 Spis treści

- 🚀 Uruchamianie projektu
- 📂 Tworzenie nowego projektu
- 📁 Poruszanie się po folderach
- 🔢 Typy danych
- 🏛 Klasy (class)
- 🌍 public
- 🔒 private
- 🔨 Konstruktor
- ⚙️ Metody
- 🔄 Instrukcje warunkowe
- 🔁 Pętle
- 📥 Wczytywanie danych
- 📤 Wyświetlanie danych
- 💬 Komentarze
- 🛠 Przydatne komendy .NET CLI
- 📚 Podsumowanie

---

# 🚀 Jak uruchomić projekt w Visual Studio Code

Otwórz terminal w VS Code (`Ctrl + \``).

Przejdź do folderu projektu:

```bash
cd ConsoleApp1
```

Uruchom aplikację:

```bash
dotnet run
```

---

# 📂 Jak utworzyć nowy projekt

### Utworzenie projektu

```bash
dotnet new console -n ConsoleApp1
```

### Wejście do folderu

```bash
cd ConsoleApp1
```

### Otworzenie projektu

```bash
code .
```

### Uruchomienie

```bash
dotnet run
```

---

# 📁 Poruszanie się po folderach

Przejście do folderu:

```bash
cd ConsoleApp1
```

Powrót:

```bash
cd ..
```

Lista plików:

Windows:

```bash
dir
```

Linux / macOS:

```bash
ls
```

---

# 🔢 Podstawowe typy danych

## 🔹 int

Liczby całkowite.

```csharp
int wiek = 20;
```

---

## 🔹 string

Przechowuje tekst.

```csharp
string imie = "Jan";
```

---

## 🔹 bool

Przechowuje wartość logiczną.

```csharp
bool czyPelnoletni = true;
```

---

## 🔹 double

Liczby zmiennoprzecinkowe.

```csharp
double cena = 15.99;
```

---

## 🔹 char

Jeden znak.

```csharp
char litera = 'A';
```

---

# 🏛 Klasy (class)

Klasa jest szablonem, na podstawie którego tworzymy obiekty.

```csharp
class Osoba
{
    public string Imie;
    public int Wiek;
}
```

Tworzenie obiektu:

```csharp
Osoba osoba = new Osoba();

osoba.Imie = "Adam";
osoba.Wiek = 20;
```

---

# 🌍 public

Element oznaczony jako `public` jest dostępny z innych klas.

```csharp
class Osoba
{
    public string Imie = "Adam";

    public void Przywitaj()
    {
        Console.WriteLine($"Cześć {Imie}");
    }
}
```

Użycie:

```csharp
Osoba osoba = new Osoba();

osoba.Przywitaj();
```

---

# 🔒 private

Element oznaczony jako `private` jest widoczny tylko wewnątrz klasy.

```csharp
class Konto
{
    private double saldo = 1000;

    public void PokazSaldo()
    {
        Console.WriteLine(saldo);
    }
}
```

---

# 🔨 Konstruktor

Konstruktor uruchamia się automatycznie podczas tworzenia obiektu.

```csharp
class Osoba
{
    public string Imie;
    public int Wiek;

    public Osoba(string imie, int wiek)
    {
        Imie = imie;
        Wiek = wiek;
    }
}
```

Tworzenie obiektu:

```csharp
Osoba osoba = new Osoba("Jan", 20);
```

---

# 📦 Przykład kompletnej klasy

```csharp
class Samochod
{
    public string Marka;
    public string Model;

    public Samochod(string marka, string model)
    {
        Marka = marka;
        Model = model;
    }

    public void Informacje()
    {
        Console.WriteLine($"Marka: {Marka}");
        Console.WriteLine($"Model: {Model}");
    }
}
```

Użycie:

```csharp
Samochod auto = new Samochod("BMW", "M5");

auto.Informacje();
```

---

# 💡 Szablon klasy

```csharp
class NazwaKlasy
{
    public string Nazwa;

    public NazwaKlasy(string nazwa)
    {
        Nazwa = nazwa;
    }

    public void Pokaz()
    {
        Console.WriteLine(Nazwa);
    }
}
```

---

# ⚙️ Metody

Metoda wykonuje określone zadanie.

```csharp
class Kalkulator
{
    public int Dodaj(int a, int b)
    {
        return a + b;
    }
}
```

Użycie:

```csharp
Kalkulator k = new Kalkulator();

Console.WriteLine(k.Dodaj(5, 3));
```

---

# 🔄 Instrukcja if

```csharp
int wiek = 18;

if (wiek >= 18)
{
    Console.WriteLine("Pełnoletni");
}
else
{
    Console.WriteLine("Niepełnoletni");
}
```

---

# 🔁 Pętla for

```csharp
for (int i = 0; i < 5; i++)
{
    Console.WriteLine(i);
}
```

---

# 🔁 Pętla while

```csharp
int i = 0;

while (i < 5)
{
    Console.WriteLine(i);
    i++;
}
```

---

# 📥 Pobieranie danych od użytkownika

```csharp
Console.Write("Podaj swoje imię: ");

string imie = Console.ReadLine();

Console.WriteLine($"Witaj {imie}");
```

---

# 📤 Wyświetlanie tekstu

```csharp
Console.WriteLine("Hello World!");
```

---

# 💬 Komentarze

Komentarz jednoliniowy:

```csharp
// To jest komentarz
```

Komentarz wieloliniowy:

```csharp
/*
To jest
komentarz
wieloliniowy
*/
```

---

# 🛠 Najważniejsze komendy .NET CLI

### Nowy projekt

```bash
dotnet new console -n ConsoleApp1
```

### Wejście do projektu

```bash
cd ConsoleApp1
```

### Uruchomienie

```bash
dotnet run
```

### Kompilacja

```bash
dotnet build
```

### Czyszczenie projektu

```bash
dotnet clean
```

### Przywrócenie pakietów

```bash
dotnet restore
```

### Wersja .NET

```bash
dotnet --version
```

---

# 📚 Podsumowanie

✅ `int` – liczby całkowite

✅ `string` – tekst

✅ `bool` – wartość logiczna

✅ `double` – liczby zmiennoprzecinkowe

✅ `char` – pojedynczy znak

✅ `class` – szablon obiektów

✅ `public` – dostęp z każdej klasy

✅ `private` – dostęp tylko wewnątrz klasy

✅ Konstruktor – uruchamia się podczas tworzenia obiektu

✅ Metody – wykonują określone zadania

✅ `if / else` – instrukcje warunkowe

✅ `for` i `while` – pętle

✅ `Console.WriteLine()` – wyświetlanie tekstu

✅ `Console.ReadLine()` – pobieranie danych od użytkownika

---
