namespace GestiuneVanzari.Models
{
    public class Produs
    {
        public int Id { get; set; }
        public string Denumire { get; set; }
        public decimal Pret { get; set; }
        public int Stoc { get; set; }
        public int CategorieId { get; set; }
        public string NumeCategorie { get; set; }

        public override string ToString()
        {
            return $"{Denumire} ({NumeCategorie}) - {Pret:0.00} RON";
        }
    }
}
