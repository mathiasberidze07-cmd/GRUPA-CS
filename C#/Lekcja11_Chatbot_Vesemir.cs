// ============================================================
//  LEKCJA 11 – Chatbot: tablice, string.Contains(), pętla while
// ============================================================
// Czego się uczymy:
//   • tablica tablic string[][] (jagged array)
//   • string.ToLower() – zamiana na małe litery (case-insensitive)
//   • string.Contains() – czy tekst zawiera dane słowo?
//   • pętla while z flagą bool (running = true/false)
//   • rozdzielanie logiki na metody prywatne
//   • chatbot oparty na słowach kluczowych
// ============================================================

using System;

class Lekcja11
{
    // ============================================================
    // SŁOWA KLUCZOWE – tablica tablic (string[][])
    // Każdy wiersz = jedna kategoria odpowiedzi
    // Indeks wiersza → indeks odpowiedzi w tablicy "odpowiedzi"
    // ============================================================
    static string[][] slowaKluczowe = new string[][]
    {
        // [0] Pożegnanie
        new string[] { "do zobaczenia", "koniec", "kończymy", "żegnaj",
                       "nara", "do widzenia", "dzięk", "wszystko" },
        // [1] Bestie / potwory / polowanie
        new string[] { "besti", "potw", "stworzeni", "polowan", "trop", "łow" },
        // [2] Taktyka / walka
        new string[] { "taktyk", "walk", "pokona", "strateg" },
        // [3] Eliksiry / mikstury
        new string[] { "eliksir", "mikstur", "zioł" },
        // [4] Znaki / czary / magia
        new string[] { "czar", "znak", "zaklę", "mag" },
        // [5] Strzyga / klątwa
        new string[] { "strzyg", "klątw", "krypt", "pazur" },
        // [6] Leczenie / regeneracja
        new string[] { "lecz", "ran", "zdrowi", "regener" }
    };

    // ============================================================
    // ODPOWIEDZI – indeksy odpowiadają słowom kluczowym powyżej
    // ============================================================
    static string[] odpowiedzi = new string[]
    {
        // [0] Pożegnanie
        "Do zobaczenia, młody. Pamiętaj, by zawsze być przygotowanym na to, co niesie los.",

        // [1] Bestie
        "Wiedźmin musi znać swoją bestię. Najpierw zwróć uwagę na jej ślady i zachowanie. " +
        "Obserwuj jej ruchy i analizuj otoczenie – każda bestia zostawia inne tropy. " +
        "Kiedy znajdziesz tropy, sprawdź bestiariusz, by upewnić się, z czym masz do czynienia.",

        // [2] Taktyka / walka
        "Walka z potworami to coś więcej niż tylko miecz. Kluczowe są taktyka i przygotowanie. " +
        "Używaj odpowiednich eliksirów i olejów, dopasowanych do konkretnej bestii. " +
        "Pamiętaj, by unikać ataków wroga i czekać na odpowiedni moment do zadania ciosu.",

        // [3] Eliksiry
        "Tworzenie eliksirów wymaga wiedzy i precyzji. Zbieraj zioła, takie jak wilcza jagoda " +
        "czy krwawnik, i przygotowuj mikstury przy alchemicznym stole. Pamiętaj, że niektóre " +
        "eliksiry mają silne działanie, ale mogą także zatruwać organizm – używaj ich ostrożnie.",

        // [4] Znaki
        "Znaki, które poznałeś, są proste, ale skuteczne. Quen – by się bronić, " +
        "Igni – by spalić wroga, Aard – do ogłuszania. Ćwicz, a staną się nieodłączną częścią " +
        "twojego arsenału w walce z potworami.",

        // [5] Strzyga
        "Strzygi to jedne z najbardziej niebezpiecznych bestii, z którymi przyjdzie ci się " +
        "zmierzyć, Geralcie. Pamiętaj, że strzyga to ofiara klątwy. " +
        "Unikaj jej pazurów, są wyjątkowo ostre. Olej przeciwko upiorom może okazać się pomocny, " +
        "a Aard pozwoli ci zyskać przewagę. Nie każda strzyga musi zostać zabita – " +
        "czasem można spróbować zdjąć klątwę.",

        // [6] Leczenie
        "Leczenie się, Geralcie, to nie tylko mikstury. Wiedźmini mają zwiększoną regenerację " +
        "dzięki mutacjom, ale to czasem nie wystarcza. Najskuteczniejsza jest mikstura Jaskółka, " +
        "która przyspiesza gojenie się ran. Warto też pamiętać o medytacji – to naturalny " +
        "sposób na odpoczynek i powrót do formy."
    };


    static void Main(string[] args)
    {
        bool rozmowaSieToczy = true;

        Console.WriteLine("Vesemir: Witaj, młody wiedźminie. O co chcesz zapytać?");
        Console.WriteLine("(napisz np. 'bestie', 'walka', 'eliksiry', 'znaki', 'strzyga', 'leczenie', lub 'do zobaczenia')");

        while (rozmowaSieToczy)
        {
            Console.Write("\nTy: ");
            string tekst = Console.ReadLine().ToLower();
            // .ToLower() zamienia wszystkie litery na małe,
            // dzięki temu "Bestia" i "bestia" i "BESTIA" zadziałają tak samo

            int klucz = ZnajdzKlucz(tekst);

            if (klucz < 0)
            {
                // Żadne słowo kluczowe nie pasowało
                Console.WriteLine("Vesemir: O co ci znowu chodzi? Mów jaśniej.");
            }
            else if (klucz == 0)
            {
                // Pożegnanie – wychodzimy z pętli
                WyswietlOdpowiedz(klucz);
                rozmowaSieToczy = false;
            }
            else
            {
                WyswietlOdpowiedz(klucz);
            }
        }
    }


    // Szuka słowa kluczowego we wprowadzonym tekście.
    // Zwraca indeks kategorii lub -1 gdy nic nie pasuje.
    private static int ZnajdzKlucz(string tekst)
    {
        // Iterujemy po każdej kategorii
        for (int i = 0; i < slowaKluczowe.Length; i++)
        {
            // Iterujemy po każdym słowie w kategorii
            foreach (string slowo in slowaKluczowe[i])
            {
                if (tekst.Contains(slowo))   // czy tekst zawiera to słowo?
                    return i;                // tak! zwracamy indeks kategorii
            }
        }
        return -1;   // nic nie znaleziono
    }

    private static void WyswietlOdpowiedz(int klucz)
    {
        Console.WriteLine($"Vesemir: {odpowiedzi[klucz]}");
    }
}
