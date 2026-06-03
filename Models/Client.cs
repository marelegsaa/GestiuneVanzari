namespace GestiuneVanzari.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string Nume { get; set; }
        public string Prenume { get; set; }
        public string Email { get; set; }
        public string Telefon { get; set; }

        public override string ToString()
        {
            return $"{Prenume} {Nume}";
        }
    }
}
