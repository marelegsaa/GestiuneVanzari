using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using GestiuneVanzari.Models;

namespace GestiuneVanzari.DataAccess
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["GestiuneVanzari"].ConnectionString;

        public static void InitializeazaBazaDeDate()
        {
            var masterConnStr = ConnectionString.Replace("Database=GestiuneVanzari", "Database=master");
            using (var conn = new SqlConnection(masterConnStr))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'GestiuneVanzari') CREATE DATABASE GestiuneVanzari";
                    cmd.ExecuteNonQuery();
                }
            }

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Produse' AND xtype='U')
                        CREATE TABLE Produse (
                            Id          INT IDENTITY(1,1) PRIMARY KEY,
                            Denumire    NVARCHAR(100) NOT NULL,
                            Pret        DECIMAL(10,2) NOT NULL,
                            Stoc        INT NOT NULL DEFAULT 0,
                            Categorie   NVARCHAR(50)
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Clienti' AND xtype='U')
                        CREATE TABLE Clienti (
                            Id          INT IDENTITY(1,1) PRIMARY KEY,
                            Nume        NVARCHAR(50) NOT NULL,
                            Prenume     NVARCHAR(50) NOT NULL,
                            Email       NVARCHAR(100),
                            Telefon     NVARCHAR(20)
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Tranzactii' AND xtype='U')
                        CREATE TABLE Tranzactii (
                            Id              INT IDENTITY(1,1) PRIMARY KEY,
                            ClientId        INT NOT NULL,
                            ProdusId        INT NOT NULL,
                            Cantitate       INT NOT NULL,
                            PretUnitar      DECIMAL(10,2) NOT NULL,
                            DataTranzactie  DATETIME NOT NULL DEFAULT GETDATE(),
                            FOREIGN KEY (ClientId) REFERENCES Clienti(Id),
                            FOREIGN KEY (ProdusId) REFERENCES Produse(Id)
                        );";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        #region Produse

        public static List<Produs> GetAllProduse()
        {
            var lista = new List<Produs>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, Denumire, Pret, Stoc, Categorie FROM Produse ORDER BY Denumire";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Produs
                            {
                                Id = reader.GetInt32(0),
                                Denumire = reader.GetString(1),
                                Pret = reader.GetDecimal(2),
                                Stoc = reader.GetInt32(3),
                                Categorie = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public static void AdaugaProdus(Produs produs)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO Produse (Denumire, Pret, Stoc, Categorie) VALUES (@Denumire, @Pret, @Stoc, @Categorie)";
                    cmd.Parameters.AddWithValue("@Denumire", produs.Denumire);
                    cmd.Parameters.AddWithValue("@Pret", produs.Pret);
                    cmd.Parameters.AddWithValue("@Stoc", produs.Stoc);
                    cmd.Parameters.AddWithValue("@Categorie", string.IsNullOrEmpty(produs.Categorie) ? (object)DBNull.Value : produs.Categorie);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void ModificaProdus(Produs produs)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE Produse SET Denumire=@Denumire, Pret=@Pret, Stoc=@Stoc, Categorie=@Categorie WHERE Id=@Id";
                    cmd.Parameters.AddWithValue("@Id", produs.Id);
                    cmd.Parameters.AddWithValue("@Denumire", produs.Denumire);
                    cmd.Parameters.AddWithValue("@Pret", produs.Pret);
                    cmd.Parameters.AddWithValue("@Stoc", produs.Stoc);
                    cmd.Parameters.AddWithValue("@Categorie", string.IsNullOrEmpty(produs.Categorie) ? (object)DBNull.Value : produs.Categorie);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void StergeProdus(int id)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM Produse WHERE Id=@Id";
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        #endregion

        #region Clienti

        public static List<Client> GetAllClienti()
        {
            var lista = new List<Client>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Id, Nume, Prenume, Email, Telefon FROM Clienti ORDER BY Nume, Prenume";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Client
                            {
                                Id = reader.GetInt32(0),
                                Nume = reader.GetString(1),
                                Prenume = reader.GetString(2),
                                Email = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                                Telefon = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public static void AdaugaClient(Client client)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO Clienti (Nume, Prenume, Email, Telefon) VALUES (@Nume, @Prenume, @Email, @Telefon)";
                    cmd.Parameters.AddWithValue("@Nume", client.Nume);
                    cmd.Parameters.AddWithValue("@Prenume", client.Prenume);
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(client.Email) ? (object)DBNull.Value : client.Email);
                    cmd.Parameters.AddWithValue("@Telefon", string.IsNullOrEmpty(client.Telefon) ? (object)DBNull.Value : client.Telefon);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void ModificaClient(Client client)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE Clienti SET Nume=@Nume, Prenume=@Prenume, Email=@Email, Telefon=@Telefon WHERE Id=@Id";
                    cmd.Parameters.AddWithValue("@Id", client.Id);
                    cmd.Parameters.AddWithValue("@Nume", client.Nume);
                    cmd.Parameters.AddWithValue("@Prenume", client.Prenume);
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(client.Email) ? (object)DBNull.Value : client.Email);
                    cmd.Parameters.AddWithValue("@Telefon", string.IsNullOrEmpty(client.Telefon) ? (object)DBNull.Value : client.Telefon);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void StergeClient(int id)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM Clienti WHERE Id=@Id";
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        #endregion

        #region Tranzactii

        public static List<Tranzactie> GetAllTranzactii()
        {
            var lista = new List<Tranzactie>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT t.Id,
                               t.ClientId, c.Prenume + ' ' + c.Nume AS NumeClient,
                               t.ProdusId, p.Denumire AS NumeProdus,
                               t.Cantitate, t.PretUnitar, t.DataTranzactie
                        FROM Tranzactii t
                        INNER JOIN Clienti c ON t.ClientId = c.Id
                        INNER JOIN Produse p ON t.ProdusId = p.Id
                        ORDER BY t.DataTranzactie DESC";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Tranzactie
                            {
                                Id = reader.GetInt32(0),
                                ClientId = reader.GetInt32(1),
                                NumeClient = reader.GetString(2),
                                ProdusId = reader.GetInt32(3),
                                NumeProdus = reader.GetString(4),
                                Cantitate = reader.GetInt32(5),
                                PretUnitar = reader.GetDecimal(6),
                                DataTranzactie = reader.GetDateTime(7)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public static void AdaugaTranzactie(Tranzactie tranzactie)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tran;
                            cmd.CommandText = @"
                                INSERT INTO Tranzactii (ClientId, ProdusId, Cantitate, PretUnitar, DataTranzactie)
                                VALUES (@ClientId, @ProdusId, @Cantitate, @PretUnitar, @DataTranzactie)";
                            cmd.Parameters.AddWithValue("@ClientId", tranzactie.ClientId);
                            cmd.Parameters.AddWithValue("@ProdusId", tranzactie.ProdusId);
                            cmd.Parameters.AddWithValue("@Cantitate", tranzactie.Cantitate);
                            cmd.Parameters.AddWithValue("@PretUnitar", tranzactie.PretUnitar);
                            cmd.Parameters.AddWithValue("@DataTranzactie", tranzactie.DataTranzactie);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tran;
                            cmd.CommandText = "UPDATE Produse SET Stoc = Stoc - @Cantitate WHERE Id = @ProdusId";
                            cmd.Parameters.AddWithValue("@Cantitate", tranzactie.Cantitate);
                            cmd.Parameters.AddWithValue("@ProdusId", tranzactie.ProdusId);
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

        public static void ModificaTranzactie(Tranzactie tranzactie)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        int oldProdusId, oldCantitate;
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tran;
                            cmd.CommandText = "SELECT ProdusId, Cantitate FROM Tranzactii WHERE Id = @Id";
                            cmd.Parameters.AddWithValue("@Id", tranzactie.Id);
                            using (var reader = cmd.ExecuteReader())
                            {
                                reader.Read();
                                oldProdusId = reader.GetInt32(0);
                                oldCantitate = reader.GetInt32(1);
                            }
                        }

                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tran;
                            cmd.CommandText = "UPDATE Produse SET Stoc = Stoc + @Cantitate WHERE Id = @ProdusId";
                            cmd.Parameters.AddWithValue("@Cantitate", oldCantitate);
                            cmd.Parameters.AddWithValue("@ProdusId", oldProdusId);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tran;
                            cmd.CommandText = "UPDATE Produse SET Stoc = Stoc - @Cantitate WHERE Id = @ProdusId";
                            cmd.Parameters.AddWithValue("@Cantitate", tranzactie.Cantitate);
                            cmd.Parameters.AddWithValue("@ProdusId", tranzactie.ProdusId);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tran;
                            cmd.CommandText = @"
                                UPDATE Tranzactii
                                SET ClientId=@ClientId, ProdusId=@ProdusId,
                                    Cantitate=@Cantitate, PretUnitar=@PretUnitar
                                WHERE Id=@Id";
                            cmd.Parameters.AddWithValue("@Id", tranzactie.Id);
                            cmd.Parameters.AddWithValue("@ClientId", tranzactie.ClientId);
                            cmd.Parameters.AddWithValue("@ProdusId", tranzactie.ProdusId);
                            cmd.Parameters.AddWithValue("@Cantitate", tranzactie.Cantitate);
                            cmd.Parameters.AddWithValue("@PretUnitar", tranzactie.PretUnitar);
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

        public static void StergeTranzactie(int id)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tran;
                            cmd.CommandText = @"
                                UPDATE p SET p.Stoc = p.Stoc + t.Cantitate
                                FROM Produse p
                                INNER JOIN Tranzactii t ON p.Id = t.ProdusId
                                WHERE t.Id = @Id";
                            cmd.Parameters.AddWithValue("@Id", id);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tran;
                            cmd.CommandText = "DELETE FROM Tranzactii WHERE Id = @Id";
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

        #endregion
    }
}
