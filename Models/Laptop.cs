namespace WypozyczalniaApp.Models
{
    public class Laptop : Sprzet
    {
        public int Przekatna { get; set; }
        public string Kolor { get; set; }

        public Laptop(string nazwa, int przekatna, string kolor)
            : base(nazwa)
        {
            Przekatna = przekatna;
            Kolor = kolor;
        }
    }
}
