namespace GestiuneVanzari.Models
{
    public class Categorie
    {
        public int Id { get; set; }
        public string Denumire { get; set; }
        public string Descriere { get; set; }

        public override string ToString()
        {
            return Denumire;
        }
    }
}
