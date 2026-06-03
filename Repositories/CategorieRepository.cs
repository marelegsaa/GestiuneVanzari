using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestiuneVanzari.Models;

namespace GestiuneVanzari.Repositories
{
    public class CategorieRepository
    {
        private const string CONNECTION_STRING =
            @"Data Source=(LocalDB)\MSSQLLocalDB;" +
            @"AttachDbFilename=|DataDirectory|\GestiuneVanzari.mdf;" +
            @"Integrated Security=True";

        private Categorie CitesteCategorie(SqlDataReader reader)
        {
            return new Categorie
            {
                Id        = (int)reader["Id"],
                Denumire  = reader["Denumire"].ToString(),
                Descriere = reader["Descriere"] == DBNull.Value
                                ? string.Empty
                                : reader["Descriere"].ToString()
            };
        }

        public List<Categorie> GetAll()
        {
            var lista = new List<Categorie>();
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "SELECT Id, Denumire, Descriere FROM Categorii ORDER BY Denumire", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            lista.Add(CitesteCategorie(reader));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Eroare la incarcarea categoriilor: " + ex.Message, ex);
            }
            return lista;
        }

        public Categorie GetById(int id)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "SELECT Id, Denumire, Descriere FROM Categorii WHERE Id = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) return CitesteCategorie(reader);
                            return null;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Eroare la cautarea categoriei: " + ex.Message, ex);
            }
        }

        public void Add(Categorie c)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "INSERT INTO Categorii (Denumire, Descriere) VALUES (@Denumire, @Descriere)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Denumire", c.Denumire);
                        cmd.Parameters.AddWithValue("@Descriere",
                            string.IsNullOrEmpty(c.Descriere) ? (object)DBNull.Value : c.Descriere);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new Exception("Exista deja o categorie cu denumirea '" + c.Denumire + "'.", ex);
                throw new Exception("Eroare la adaugarea categoriei: " + ex.Message, ex);
            }
        }

        public void Update(Categorie c)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "UPDATE Categorii SET Denumire = @Denumire, Descriere = @Descriere WHERE Id = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", c.Id);
                        cmd.Parameters.AddWithValue("@Denumire", c.Denumire);
                        cmd.Parameters.AddWithValue("@Descriere",
                            string.IsNullOrEmpty(c.Descriere) ? (object)DBNull.Value : c.Descriere);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new Exception("Exista deja o categorie cu denumirea '" + c.Denumire + "'.", ex);
                throw new Exception("Eroare la modificarea categoriei: " + ex.Message, ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("DELETE FROM Categorii WHERE Id = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Eroare la stergerea categoriei: " + ex.Message, ex);
            }
        }
    }
}
