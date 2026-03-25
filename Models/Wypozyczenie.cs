using System;

namespace WypozyczalniaApp.Models
{
    public enum StatusWypozyczenia
    {
        Wypozyczone,
        Zwrocone
    }

    public class Wypozyczenie
    {
        public Uzytkownik Uzytkownik { get; }
        public Sprzet Sprzet { get; }
        public DateTime DataWypozyczenia { get; }
        public DateTime TerminZwrotu { get; }
        public DateTime? FaktycznaDataZwrotu { get; private set; }
        public StatusWypozyczenia Status { get; private set; }
        public decimal Kara { get; private set; }

        public Wypozyczenie(Uzytkownik uzytkownik, Sprzet sprzet, int dni, DateTime dataWypozyczenia)
        {
            Uzytkownik = uzytkownik;
            Sprzet = sprzet;
            DataWypozyczenia = dataWypozyczenia;
            TerminZwrotu = DataWypozyczenia.AddDays(dni);
            Status = StatusWypozyczenia.Wypozyczone;
            Sprzet.Status = StatusDostepnosci.Wypozyczony;
        }

        public void Zwrot(DateTime dataZwrotu)
        {
            if (Status == StatusWypozyczenia.Zwrocone)
                throw new InvalidOperationException("To wypożyczenie zostało już zakończone.");

            FaktycznaDataZwrotu = dataZwrotu;
            Kara = 0;

            if (FaktycznaDataZwrotu > TerminZwrotu)
            {
                Kara = (FaktycznaDataZwrotu.Value - TerminZwrotu).Days * 15;
            }

            Status = StatusWypozyczenia.Zwrocone;
            Sprzet.Status = StatusDostepnosci.Dostepny;
        }
    }
}
