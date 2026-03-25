using WypozyczalniaApp.Models;

namespace WypozyczalniaApp.Services
{
    public class SerwisSprzet
    {
        public List<Uzytkownik> Uzytkownicy { get; } = new();
        public List<Sprzet> Sprzet { get; } = new();
        public List<Wypozyczenie> Wypozyczenia { get; } = new();

        public void DodajUzytkownika(Uzytkownik u)
        {
            Uzytkownicy.Add(u);
        }

        public void DodajSprzet(Sprzet s)
        {
            Sprzet.Add(s);
        }

        public List<Sprzet> CalySprzet() => Sprzet;

        public List<Sprzet> DostepnySprzet() =>
            Sprzet.Where(s => s.Status == StatusDostepnosci.Dostepny).ToList();

        public void Wypozycz(Uzytkownik u, Sprzet s, int dni, DateTime dataWypozyczenia)
        {
            if (s.Status != StatusDostepnosci.Dostepny)
                throw new InvalidOperationException($"\nSprzęt '{s.Nazwa}' nie jest dostępny.");

            int aktywne = Wypozyczenia.Count(w => w.Uzytkownik == u && w.Status == StatusWypozyczenia.Wypozyczone);

            if (aktywne > u.MaxWypozyczen)
                throw new InvalidOperationException("\nPrzekroczono limit wypożyczeń.");

            var w = new Wypozyczenie(u, s, dni, dataWypozyczenia);
            Wypozyczenia.Add(w);
        }

        public void Zwroc(Wypozyczenie w, DateTime dataZwrotu)
        {
            w.Zwrot(dataZwrotu); 

            if (w.Kara > 0)
                Console.WriteLine($"\nSprzęt '{w.Sprzet.Nazwa}' zwrócono po terminie. Kara: {w.Kara} zł.");
            else
                Console.WriteLine($"\nSprzęt '{w.Sprzet.Nazwa}' zwrócono w terminie.");
        }

        public void SprzetNiedostepny(Sprzet s)
        {
            s.Status = StatusDostepnosci.Niedostepny;
            Console.WriteLine($"\nSprzęt został oznaczony jako niedostępny.");
        }

        public List<Wypozyczenie> AktywneWypozyczeniaUzytkownika(Uzytkownik u)
        {
            return Wypozyczenia.Where(w => w.Uzytkownik == u && w.Status == StatusWypozyczenia.Wypozyczone).ToList();
        }

        public List<Wypozyczenie> PrzeterminowaneWypozyczenia(DateTime czas)
        {
            return Wypozyczenia
                .Where(w => w.Status == StatusWypozyczenia.Wypozyczone && czas > w.TerminZwrotu)
                .ToList();
        }

        public void RaportPodsumowanie()
        {
            Console.WriteLine("\nRaport wypożyczalni");
            Console.WriteLine($"Łączna liczba sprzętu: {Sprzet.Count}");
            Console.WriteLine($"Dostępny sprzęt: {Sprzet.Count(s => s.Status == StatusDostepnosci.Dostepny)}");
            Console.WriteLine($"Niedostępny sprzęt: {Sprzet.Count(s => s.Status == StatusDostepnosci.Niedostepny)}");
            Console.WriteLine($"Wypożyczony sprzęt: {Sprzet.Count(s => s.Status == StatusDostepnosci.Wypozyczony)}");
            Console.WriteLine($"Łączna liczba wypożyczeń: {Wypozyczenia.Count}");
            Console.WriteLine($"Łączna liczba zwrotów: {Wypozyczenia.Count(w => w.Status == StatusWypozyczenia.Zwrocone)}");
            Console.WriteLine($"Suma wszystkich kar: {Wypozyczenia.Sum(w => w.Kara)}");
        }
    }
}
