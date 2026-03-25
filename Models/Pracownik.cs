namespace WypozyczalniaApp.Models
{
    public class Pracownik : Uzytkownik
    {
        public Pracownik(string imie, string nazwisko)
            : base(imie, nazwisko) { }

        public override int MaxWypozyczen => 5;
    }
}
