namespace WypozyczalniaApp.Models
{
    public class Klawiatura : Sprzet
    {
        public string Typ { get; set; }
        public int Szerokosc { get; set; }

        public Klawiatura(string nazwa, string typ, int szerokosc)
            : base(nazwa)
        {
            Typ = typ;
            Szerokosc = szerokosc;
        }
    }
}
