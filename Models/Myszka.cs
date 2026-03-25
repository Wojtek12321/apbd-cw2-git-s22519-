namespace WypozyczalniaApp.Models
{
    public class Myszka : Sprzet
    {
        public int IloscPrzyciskow { get; set; }
        public string Typ { get; set; }

        public Myszka(string nazwa, int iloscPrzyciskow, string typ)
            : base(nazwa)
        {
            IloscPrzyciskow = iloscPrzyciskow;
            Typ = typ;
        }
    }
}
