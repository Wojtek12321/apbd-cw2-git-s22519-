namespace WypozyczalniaApp.Models
{
    public enum StatusDostepnosci
    {
        Dostepny,
        Niedostepny,
        Wypozyczony
    }

    public abstract class Sprzet
    {
        private static int _idCounter = 1;

        public int Id { get; }
        public string Nazwa { get; set; }
        public StatusDostepnosci Status { get; set; }

        protected Sprzet(string nazwa)
        {
            Id = _idCounter++;
            Nazwa = nazwa;
            Status = StatusDostepnosci.Dostepny;
        }
    }
}
