using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestiuneVanzari.Models;

namespace GestiuneVanzari.Repositories
{
    public class ClientRepository
    {
        private const string CONNECTION_STRING =
            @"Data Source=(LocalDB)\MSSQLLocalDB;" +
            @"AttachDbFilename=|DataDirectory|\GestiuneVanzari.mdf;" +
            @"Integrated Security=True";

        private Client CitesteClient(SqlDataReader reader)
        {
            return new Client
            {
                Id      = (int)reader["Id"],
                Nume    = reader["Nume"].ToString(),
                Prenume = reader["Prenume"].ToString(),
                Email   = reader["Email"] == DBNull.Value ? string.Empty : reader["Email"].ToString(),
                Telefon = reader["Telefon"] == DBNull.Value ? string.Empty : reader["Telefon"].ToString()
            };
        }

        public List<Client> GetAll()
        {
            var lista = new List<Client>();
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "SELECT Id, Nume, Prenume, Email, Telefon FROM Clienti ORDER BY Nume, Prenume", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            lista.Add(CitesteClient(reader));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Eroare la incarcarea clientilor: " + ex.Message, ex);
            }
            return lista;
        }

        public Client GetById(int id)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "SELECT Id, Nume, Prenume, Email, Telefon FROM Clienti WHERE Id = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) return CitesteClient(reader);
                            return null;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Eroare la cautarea clientului: " + ex.Message, ex);
            }
        }

        public void Add(Client c)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(@"
                        INSERT INTO Clienti (Nume, Prenume, Email, Telefon)
                        VALUES (@Nume, @Prenume, @Email, @Telefon)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Nume",    c.Nume);
                        cmd.Parameters.AddWithValue("@Prenume", c.Prenume);
                        cmd.Parameters.AddWithValue("@Email",
                            string.IsNullOrEmpty(c.Email) ? (object)DBNull.Value : c.Email);
                        cmd.Parameters.AddWithValue("@Telefon",
                            string.IsNullOrEmpty(c.Telefon) ? (object)DBNull.Value : c.Telefon);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new Exception("Exista deja un client cu acelasi email sau numar de telefon.", ex);
                throw new Exception("Eroare la adaugarea clientului: " + ex.Message, ex);
            }
        }

        public void Update(Client c)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(@"
                        UPDATE Clienti
                        SET Nume    = @Nume,
                            Prenume = @Prenume,
                            Email   = @Email,
                            Telefon = @Telefon
                        WHERE Id = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id",      c.Id);
                        cmd.Parameters.AddWithValue("@Nume",    c.Nume);
                        cmd.Parameters.AddWithValue("@Prenume", c.Prenume);
                        cmd.Parameters.AddWithValue("@Email",
                            string.IsNullOrEmpty(c.Email) ? (object)DBNull.Value : c.Email);
                        cmd.Parameters.AddWithValue("@Telefon",
                            string.IsNullOrEmpty(c.Telefon) ? (object)DBNull.Value : c.Telefon);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new Exception("Exista deja un client cu acelasi email sau numar de telefon.", ex);
                throw new Exception("Eroare la modificarea clientului: " + ex.Message, ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("DELETE FROM Clienti WHERE Id = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Eroare la stergerea clientului: " + ex.Message, ex);
            }
        }
    }
}
