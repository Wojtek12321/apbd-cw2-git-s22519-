namespace WypozyczalniaApp.Models
{
    public abstract class Uzytkownik
    {
        private static int _idCounter = 1;

        public int Id { get; }
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public abstract int MaxWypozyczen { get; }

        protected Uzytkownik(string imie, string nazwisko)
        {
            Id = _idCounter++;
            Imie = imie;
            Nazwisko = nazwisko;
        }
    }
}
