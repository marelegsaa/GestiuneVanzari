using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestiuneVanzari.Models;

namespace GestiuneVanzari.Repositories
{
    public class TranzactieRepository
    {
        private const string CONNECTION_STRING =
            @"Data Source=(LocalDB)\MSSQLLocalDB;" +
            @"AttachDbFilename=|DataDirectory|\GestiuneVanzari.mdf;" +
            @"Integrated Security=True";

        private Tranzactie CitesteTranzactie(SqlDataReader reader)
        {
            return new Tranzactie
            {
                Id             = (int)reader["Id"],
                ClientId       = (int)reader["ClientId"],
                NumeClient     = reader["NumeClient"].ToString(),
                ProdusId       = (int)reader["ProdusId"],
                NumeProdus     = reader["NumeProdus"].ToString(),
                Cantitate      = (int)reader["Cantitate"],
                PretUnitar     = (decimal)reader["PretUnitar"],
                DataTranzactie = (DateTime)reader["DataTranzactie"]
            };
        }

        public List<Tranzactie> GetAll()
        {
            var lista = new List<Tranzactie>();
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(@"
                        SELECT t.Id,
                               t.ClientId, c.Prenume + ' ' + c.Nume AS NumeClient,
                               t.ProdusId, p.Denumire AS NumeProdus,
                               t.Cantitate, t.PretUnitar, t.DataTranzactie
                        FROM Tranzactii t
                        INNER JOIN Clienti c ON t.ClientId = c.Id
                        INNER JOIN Produse p ON t.ProdusId = p.Id
                        ORDER BY t.DataTranzactie DESC", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            lista.Add(CitesteTranzactie(reader));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Eroare la incarcarea tranzactiilor: " + ex.Message, ex);
            }
            return lista;
        }

        public Tranzactie GetById(int id)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(@"
                        SELECT t.Id,
                               t.ClientId, c.Prenume + ' ' + c.Nume AS NumeClient,
                               t.ProdusId, p.Denumire AS NumeProdus,
                               t.Cantitate, t.PretUnitar, t.DataTranzactie
                        FROM Tranzactii t
                        INNER JOIN Clienti c ON t.ClientId = c.Id
                        INNER JOIN Produse p ON t.ProdusId = p.Id
                        WHERE t.Id = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) return CitesteTranzactie(reader);
                            return null;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Eroare la cautarea tranzactiei: " + ex.Message, ex);
            }
        }

        public void Add(Tranzactie t)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    {
                        try
                        {
                            using (var cmd = new SqlCommand(@"
                                INSERT INTO Tranzactii (ClientId, ProdusId, Cantitate, PretUnitar, DataTranzactie)
                                VALUES (@ClientId, @ProdusId, @Cantitate, @PretUnitar, @DataTranzactie)", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@ClientId",       t.ClientId);
                                cmd.Parameters.AddWithValue("@ProdusId",       t.ProdusId);
                                cmd.Parameters.AddWithValue("@Cantitate",      t.Cantitate);
                                cmd.Parameters.AddWithValue("@PretUnitar",     t.PretUnitar);
                                cmd.Parameters.AddWithValue("@DataTranzactie", t.DataTranzactie);
                                cmd.ExecuteNonQuery();
                            }

                            using (var cmd = new SqlCommand(
                                "UPDATE Produse SET Stoc = Stoc - @Cantitate WHERE Id = @ProdusId", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Cantitate", t.Cantitate);
                                cmd.Parameters.AddWithValue("@ProdusId",  t.ProdusId);
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Eroare la adaugarea tranzactiei: " + ex.Message, ex);
            }
        }

        public void Update(Tranzactie t)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    {
                        try
                        {
                            int oldProdusId, oldCantitate;
                            using (var cmd = new SqlCommand(
                                "SELECT ProdusId, Cantitate FROM Tranzactii WHERE Id = @Id", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Id", t.Id);
                                using (var reader = cmd.ExecuteReader())
                                {
                                    reader.Read();
                                    oldProdusId  = (int)reader["ProdusId"];
                                    oldCantitate = (int)reader["Cantitate"];
                                }
                            }

                            using (var cmd = new SqlCommand(
                                "UPDATE Produse SET Stoc = Stoc + @Cantitate WHERE Id = @ProdusId", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Cantitate", oldCantitate);
                                cmd.Parameters.AddWithValue("@ProdusId",  oldProdusId);
                                cmd.ExecuteNonQuery();
                            }

                            using (var cmd = new SqlCommand(
                                "UPDATE Produse SET Stoc = Stoc - @Cantitate WHERE Id = @ProdusId", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Cantitate", t.Cantitate);
                                cmd.Parameters.AddWithValue("@ProdusId",  t.ProdusId);
                                cmd.ExecuteNonQuery();
                            }

                            using (var cmd = new SqlCommand(@"
                                UPDATE Tranzactii
                                SET ClientId   = @ClientId,
                                    ProdusId   = @ProdusId,
                                    Cantitate  = @Cantitate,
                                    PretUnitar = @PretUnitar
                                WHERE Id = @Id", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Id",        t.Id);
                                cmd.Parameters.AddWithValue("@ClientId",  t.ClientId);
                                cmd.Parameters.AddWithValue("@ProdusId",  t.ProdusId);
                                cmd.Parameters.AddWithValue("@Cantitate", t.Cantitate);
                                cmd.Parameters.AddWithValue("@PretUnitar", t.PretUnitar);
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Eroare la modificarea tranzactiei: " + ex.Message, ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                using (var conn = new SqlConnection(CONNECTION_STRING))
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    {
                        try
                        {
                            using (var cmd = new SqlCommand(@"
                                UPDATE p SET p.Stoc = p.Stoc + t.Cantitate
                                FROM Produse p
                                INNER JOIN Tranzactii t ON p.Id = t.ProdusId
                                WHERE t.Id = @Id", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Id", id);
                                cmd.ExecuteNonQuery();
                            }

                            using (var cmd = new SqlCommand(
                                "DELETE FROM Tranzactii WHERE Id = @Id", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Id", id);
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Eroare la stergerea tranzactiei: " + ex.Message, ex);
            }
        }
    }
}
