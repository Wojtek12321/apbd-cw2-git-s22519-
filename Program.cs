using WypozyczalniaApp.Models;
using WypozyczalniaApp.Services;

class Program
{
    static void Main()
    {
        var service = new SerwisSprzet();

        // Dodanie użytkowników
        var student1 = new Student("Anna", "Kowalska");
        var student2 = new Student("Piotr", "Sawicki");

        var pracownik1 = new Pracownik("Jan", "Nowak");
        var pracownik2 = new Pracownik("Katarzyna", "Wiśniewska");

        service.DodajUzytkownika(student1);
        service.DodajUzytkownika(student2);
        service.DodajUzytkownika(pracownik1);
        service.DodajUzytkownika(pracownik2);

        // Dodanie sprzętu
        var laptop1 = new Laptop("Dell XPS", 15, "Czarny");
        var laptop2 = new Laptop("HP Pavilion", 17, "Srebrny");

        var klawiatura1 = new Klawiatura("Logitech K120", "Standard", 40);
        var klawiatura2 = new Klawiatura("Razer Huntsman", "Gaming", 30);

        var myszka1 = new Myszka("Roccat Kone", 4, "przewodowa");
        var myszka2 = new Myszka("Logitech G502", 12, "bezprzewodowa");

        service.DodajSprzet(laptop1);
        service.DodajSprzet(laptop2);
        service.DodajSprzet(klawiatura1);
        service.DodajSprzet(klawiatura2);
        service.DodajSprzet(myszka1);
        service.DodajSprzet(myszka2);

        // Wyświetlenie listy całego sprzętu z aktualnym statusem
        Console.WriteLine("\nCaly sprzęt z aktualnym statusem:");
        foreach (var s in service.CalySprzet())
        {
            Console.WriteLine($"{s.GetType().Name} Id: {s.Id} {s.Nazwa} - {s.Status}");
        }

        // Poprawne wypożyczenie sprzętu użytkownikowi
        try
        {
            service.Wypozycz(student1, laptop1, 14, new DateTime(2026, 2, 15));
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        try
        {
            service.Wypozycz(pracownik2, klawiatura1, 15, new DateTime(2026, 3, 10));
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        try
        {
            service.Wypozycz(pracownik2, myszka2, 25, new DateTime(2026, 3, 10));
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

         try
        {
            service.Wypozycz(student2, laptop2, 26, new DateTime(2026, 3, 15));
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        // Wyświetlenie wyłącznie sprzętu dostępnego do wypożyczenia
        Console.WriteLine("\nDostępny sprzęt:");
        foreach (var s in service.DostepnySprzet())
        {
            Console.WriteLine($"{s.GetType().Name} Id: {s.Id} {s.Nazwa}");
        }

        // Niepoprawne wypożyczenie sprzętu użytkownikowi 
        try
        {
            service.Wypozycz(pracownik1, myszka2, 25, new DateTime(2026, 3, 10));
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        // Zwrot sprzętu w terminie
        service.Zwroc(service.Wypozyczenia[0], new DateTime(2026, 2, 18));

        // Zwrot opóźniony skutkujący naliczeniem kary
        service.Zwroc(service.Wypozyczenia[1], new DateTime(2026, 4, 10));
        service.Zwroc(service.Wypozyczenia[2], new DateTime(2026, 4, 10));

        // Wyświetlenie raportu końcowego o stanie systemu
        service.RaportPodsumowanie();

       
    }
}
