using System;

namespace GestiuneVanzari.Models
{
    public class Tranzactie
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string NumeClient { get; set; }
        public int ProdusId { get; set; }
        public string NumeProdus { get; set; }
        public int Cantitate { get; set; }
        public decimal PretUnitar { get; set; }
        public decimal Total { get { return Cantitate * PretUnitar; } }
        public DateTime DataTranzactie { get; set; }

        public override string ToString()
        {
            return $"{DataTranzactie:dd.MM.yyyy} | {NumeClient} | {NumeProdus} x{Cantitate} = {Total:0.00} RON";
        }
    }
}
