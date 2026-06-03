using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestiuneVanzari.Models;

namespace GestiuneVanzari.Repositories
{
    public class ProdusRepository
    {
        private const string CONNECTION_STRING =
            @"Data Source=(LocalDB)\MSSQLLocalDB;" +
            @"AttachDbFilename=|DataDirectory|\GestiuneVanzari.mdf;" +
            @"Integrated Security=True";

        private Produs CitesteProdus(SqlDataReader reader)
        {
            return new Produs
            {
                Id            = (int)reader["Id"],
                Denumire      = reader["Denumire"].ToString(),
                Pret          = (decimal)reader["Pret"],
                Stoc          = (int)reader["Stoc"],
                CategorieId   = (int)reader["CategorieId"],
                NumeCategorie = reader["NumeCategorie"].ToString()
            };
        }

        public List<Produs> GetAll()
        {
            var lista = new List<Produs>();
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(@"
                        SELECT p.Id, p.Denumire, p.Pret, p.Stoc, p.CategorieId,
                               c.Denumire AS NumeCategorie
                        FROM Produse p
                        INNER JOIN Categorii c ON p.CategorieId = c.Id
                        ORDER BY p.Denumire", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            lista.Add(CitesteProdus(reader));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Eroare la incarcarea produselor: " + ex.Message, ex);
            }
            return lista;
        }

        public Produs GetById(int id)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(@"
                        SELECT p.Id, p.Denumire, p.Pret, p.Stoc, p.CategorieId,
                               c.Denumire AS NumeCategorie
                        FROM Produse p
                        INNER JOIN Categorii c ON p.CategorieId = c.Id
                        WHERE p.Id = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) return CitesteProdus(reader);
                            return null;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Eroare la cautarea produsului: " + ex.Message, ex);
            }
        }

        public void Add(Produs p)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(@"
                        INSERT INTO Produse (Denumire, Pret, Stoc, CategorieId)
                        VALUES (@Denumire, @Pret, @Stoc, @CategorieId)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Denumire",    p.Denumire);
                        cmd.Parameters.AddWithValue("@Pret",        p.Pret);
                        cmd.Parameters.AddWithValue("@Stoc",        p.Stoc);
                        cmd.Parameters.AddWithValue("@CategorieId", p.CategorieId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new Exception("Exista deja un produs cu denumirea '" + p.Denumire + "'.", ex);
                throw new Exception("Eroare la adaugarea produsului: " + ex.Message, ex);
            }
        }

        public void Update(Produs p)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(@"
                        UPDATE Produse
                        SET Denumire    = @Denumire,
                            Pret        = @Pret,
                            Stoc        = @Stoc,
                            CategorieId = @CategorieId
                        WHERE Id = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id",          p.Id);
                        cmd.Parameters.AddWithValue("@Denumire",    p.Denumire);
                        cmd.Parameters.AddWithValue("@Pret",        p.Pret);
                        cmd.Parameters.AddWithValue("@Stoc",        p.Stoc);
                        cmd.Parameters.AddWithValue("@CategorieId", p.CategorieId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new Exception("Exista deja un produs cu denumirea '" + p.Denumire + "'.", ex);
                throw new Exception("Eroare la modificarea produsului: " + ex.Message, ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("DELETE FROM Produse WHERE Id = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Eroare la stergerea produsului: " + ex.Message, ex);
            }
        }
    }
}
