using System;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace GestiuneVanzari.DataAccess
{
    public static class DatabaseInitializer
    {
        private static readonly string MdfPath =
            Path.Combine(Application.StartupPath, "GestiuneVanzari.mdf");

        private static readonly string LogPath =
            Path.Combine(Application.StartupPath, "GestiuneVanzari_log.ldf");

        private static readonly string ConnectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;" +
            $@"AttachDbFilename={MdfPath};" +
            @"Integrated Security=True;Connect Timeout=30";

        public static void Initializeaza()
        {
            CreeazaFisierBazaDeDate();
            CreeazaTabele();
            PopuleazaDateInitiale();
        }

        private static void CreeazaFisierBazaDeDate()
        {
            if (File.Exists(MdfPath)) return;

            if (File.Exists(LogPath)) File.Delete(LogPath);

            using (var conn = new SqlConnection(
                @"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;Connect Timeout=30"))
            {
                conn.Open();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"IF EXISTS (SELECT 1 FROM sys.databases WHERE name = 'GestiuneVanzari')
                                            EXEC sp_detach_db 'GestiuneVanzari'";
                    try { cmd.ExecuteNonQuery(); } catch { }
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $@"
                        CREATE DATABASE GestiuneVanzari
                        ON PRIMARY (NAME = 'GestiuneVanzari', FILENAME = '{MdfPath}')
                        LOG ON  (NAME = 'GestiuneVanzari_log', FILENAME = '{LogPath}')";
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "EXEC sp_detach_db 'GestiuneVanzari'";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void CreeazaTabele()
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Categorii' AND xtype='U')
                        CREATE TABLE Categorii (
                            Id        INT IDENTITY(1,1) PRIMARY KEY,
                            Denumire  NVARCHAR(50)  NOT NULL,
                            Descriere NVARCHAR(200)
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Clienti' AND xtype='U')
                        CREATE TABLE Clienti (
                            Id      INT IDENTITY(1,1) PRIMARY KEY,
                            Nume    NVARCHAR(50) NOT NULL,
                            Prenume NVARCHAR(50) NOT NULL,
                            Email   NVARCHAR(100),
                            Telefon NVARCHAR(20)
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Produse' AND xtype='U')
                        CREATE TABLE Produse (
                            Id          INT IDENTITY(1,1) PRIMARY KEY,
                            Denumire    NVARCHAR(100) NOT NULL,
                            Pret        DECIMAL(10,2) NOT NULL,
                            Stoc        INT NOT NULL DEFAULT 0,
                            CategorieId INT NOT NULL,
                            FOREIGN KEY (CategorieId) REFERENCES Categorii(Id)
                        );

                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Tranzactii' AND xtype='U')
                        CREATE TABLE Tranzactii (
                            Id             INT IDENTITY(1,1) PRIMARY KEY,
                            ClientId       INT NOT NULL,
                            ProdusId       INT NOT NULL,
                            Cantitate      INT NOT NULL,
                            PretUnitar     DECIMAL(10,2) NOT NULL,
                            DataTranzactie DATETIME NOT NULL DEFAULT GETDATE(),
                            FOREIGN KEY (ClientId) REFERENCES Clienti(Id),
                            FOREIGN KEY (ProdusId) REFERENCES Produse(Id)
                        );";
                    cmd.ExecuteNonQuery();
                }

                var constrAngeri = new[]
                {
                    "IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UQ_Categorii_Denumire') ALTER TABLE Categorii ADD CONSTRAINT UQ_Categorii_Denumire UNIQUE (Denumire)",
                    "IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UQ_Produse_Denumire')   ALTER TABLE Produse    ADD CONSTRAINT UQ_Produse_Denumire   UNIQUE (Denumire)",
                    "IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UQ_Clienti_Email')      ALTER TABLE Clienti    ADD CONSTRAINT UQ_Clienti_Email      UNIQUE (Email)",
                    "IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UQ_Clienti_Telefon')    ALTER TABLE Clienti    ADD CONSTRAINT UQ_Clienti_Telefon    UNIQUE (Telefon)",
                };

                foreach (var sql in constrAngeri)
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = sql;
                        try { cmd.ExecuteNonQuery(); } catch { }
                    }
                }
            }
        }

        private static void PopuleazaDateInitiale()
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM Categorii";
                    if ((int)cmd.ExecuteScalar() > 0) return;
                }

                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        InserareCategorie(conn, tran, "Electronice",  "Laptopuri, telefoane, accesorii electronice");
                        InserareCategorie(conn, tran, "Imbracaminte", "Haine, incaltaminte si accesorii vestimentare");
                        InserareCategorie(conn, tran, "Alimente",     "Produse alimentare si bauturi");
                        InserareCategorie(conn, tran, "Papetarie",    "Rechizite, caiete si articole de birou");
                        InserareCategorie(conn, tran, "Sport",        "Echipamente si articole sportive");

                        int eId = GetId(conn, tran, "Categorii", "Denumire", "Electronice");
                        int iId = GetId(conn, tran, "Categorii", "Denumire", "Imbracaminte");
                        int aId = GetId(conn, tran, "Categorii", "Denumire", "Alimente");
                        int pId = GetId(conn, tran, "Categorii", "Denumire", "Papetarie");
                        int sId = GetId(conn, tran, "Categorii", "Denumire", "Sport");

                        InserareClient(conn, tran, "Popescu",    "Ion",       "ion.popescu@gmail.com",     "0721 234 567");
                        InserareClient(conn, tran, "Ionescu",    "Maria",     "maria.ionescu@yahoo.com",   "0733 456 789");
                        InserareClient(conn, tran, "Dumitrescu", "Alexandru", "alex.dumitrescu@gmail.com", "0745 678 901");
                        InserareClient(conn, tran, "Popa",       "Elena",     "elena.popa@outlook.com",    "0756 789 012");
                        InserareClient(conn, tran, "Constantin", "Mihai",     "mihai.constantin@email.ro", "0767 890 123");

                        int c1 = GetId(conn, tran, "Clienti", "Nume", "Popescu");
                        int c2 = GetId(conn, tran, "Clienti", "Nume", "Ionescu");
                        int c3 = GetId(conn, tran, "Clienti", "Nume", "Dumitrescu");
                        int c4 = GetId(conn, tran, "Clienti", "Nume", "Popa");
                        int c5 = GetId(conn, tran, "Clienti", "Nume", "Constantin");

                        InsarareProdus(conn, tran, "Laptop ASUS VivoBook 15",       2499.99m,  7, eId);
                        InsarareProdus(conn, tran, "Telefon Samsung Galaxy A54",    1299.99m, 12, eId);
                        InsarareProdus(conn, tran, "Casti Audio Sony WH-1000XM5",   999.99m, 18, eId);
                        InsarareProdus(conn, tran, "Tricou Nike Dri-FIT",            89.99m, 43, iId);
                        InsarareProdus(conn, tran, "Pantaloni Levis 501",           279.99m, 27, iId);
                        InsarareProdus(conn, tran, "Geaca Columbia Sportswear",     549.99m, 14, iId);
                        InsarareProdus(conn, tran, "Paste fainoase 500g",             5.99m, 196, aId);
                        InsarareProdus(conn, tran, "Ulei de masline 750ml",          29.99m, 80, aId);
                        InsarareProdus(conn, tran, "Cafea Lavazza Qualita Oro 250g", 38.99m, 63, aId);
                        InsarareProdus(conn, tran, "Caiet matematica A4 100 file",   4.99m, 95, pId);
                        InsarareProdus(conn, tran, "Set pixuri Schneider 10 buc",    8.99m, 74, pId);
                        InsarareProdus(conn, tran, "Minge fotbal Select Numero 10", 149.99m, 17, sId);
                        InsarareProdus(conn, tran, "Racheta tenis Babolat Drive",   349.99m,  9, sId);

                        int p1  = GetId(conn, tran, "Produse", "Denumire", "Laptop ASUS VivoBook 15");
                        int p2  = GetId(conn, tran, "Produse", "Denumire", "Telefon Samsung Galaxy A54");
                        int p3  = GetId(conn, tran, "Produse", "Denumire", "Casti Audio Sony WH-1000XM5");
                        int p4  = GetId(conn, tran, "Produse", "Denumire", "Tricou Nike Dri-FIT");
                        int p5  = GetId(conn, tran, "Produse", "Denumire", "Pantaloni Levis 501");
                        int p7  = GetId(conn, tran, "Produse", "Denumire", "Paste fainoase 500g");
                        int p12 = GetId(conn, tran, "Produse", "Denumire", "Minge fotbal Select Numero 10");

                        InsarareTranzactie(conn, tran, c1, p1,  1, 2499.99m, new DateTime(2025, 1, 10,  9, 15, 0));
                        InsarareTranzactie(conn, tran, c2, p2,  2, 1299.99m, new DateTime(2025, 1, 15, 11, 30, 0));
                        InsarareTranzactie(conn, tran, c3, p4,  3,   89.99m, new DateTime(2025, 1, 22, 14,  0, 0));
                        InsarareTranzactie(conn, tran, c1, p7,  4,    5.99m, new DateTime(2025, 1, 28, 16, 45, 0));
                        InsarareTranzactie(conn, tran, c4, p5,  1,  279.99m, new DateTime(2025, 2,  3, 10,  0, 0));
                        InsarareTranzactie(conn, tran, c5, p3,  1,  999.99m, new DateTime(2025, 2, 10, 13, 20, 0));
                        InsarareTranzactie(conn, tran, c2, p2,  1, 1299.99m, new DateTime(2025, 2, 18, 15,  0, 0));
                        InsarareTranzactie(conn, tran, c3, p12, 2,  149.99m, new DateTime(2025, 2, 25, 17, 30, 0));
                        InsarareTranzactie(conn, tran, c4, p4,  2,   89.99m, new DateTime(2025, 3,  5, 11, 15, 0));
                        InsarareTranzactie(conn, tran, c5, p7,  4,    5.99m, new DateTime(2025, 3, 12,  9,  0, 0));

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

        private static void InserareCategorie(SqlConnection conn, SqlTransaction tran,
            string denumire, string descriere)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tran;
                cmd.CommandText = "INSERT INTO Categorii (Denumire, Descriere) VALUES (@D, @Desc)";
                cmd.Parameters.AddWithValue("@D",    denumire);
                cmd.Parameters.AddWithValue("@Desc", (object)descriere ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        private static void InserareClient(SqlConnection conn, SqlTransaction tran,
            string nume, string prenume, string email, string telefon)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tran;
                cmd.CommandText = "INSERT INTO Clienti (Nume, Prenume, Email, Telefon) VALUES (@N, @P, @E, @T)";
                cmd.Parameters.AddWithValue("@N", nume);
                cmd.Parameters.AddWithValue("@P", prenume);
                cmd.Parameters.AddWithValue("@E", (object)email   ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@T", (object)telefon ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        private static void InsarareProdus(SqlConnection conn, SqlTransaction tran,
            string denumire, decimal pret, int stoc, int categorieId)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tran;
                cmd.CommandText = "INSERT INTO Produse (Denumire, Pret, Stoc, CategorieId) VALUES (@D, @P, @S, @C)";
                cmd.Parameters.AddWithValue("@D", denumire);
                cmd.Parameters.AddWithValue("@P", pret);
                cmd.Parameters.AddWithValue("@S", stoc);
                cmd.Parameters.AddWithValue("@C", categorieId);
                cmd.ExecuteNonQuery();
            }
        }

        private static void InsarareTranzactie(SqlConnection conn, SqlTransaction tran,
            int clientId, int produsId, int cantitate, decimal pretUnitar, DateTime data)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tran;
                cmd.CommandText = @"INSERT INTO Tranzactii (ClientId, ProdusId, Cantitate, PretUnitar, DataTranzactie)
                                    VALUES (@Cl, @Pr, @Ca, @Pu, @D)";
                cmd.Parameters.AddWithValue("@Cl", clientId);
                cmd.Parameters.AddWithValue("@Pr", produsId);
                cmd.Parameters.AddWithValue("@Ca", cantitate);
                cmd.Parameters.AddWithValue("@Pu", pretUnitar);
                cmd.Parameters.AddWithValue("@D",  data);
                cmd.ExecuteNonQuery();
            }
        }

        private static int GetId(SqlConnection conn, SqlTransaction tran,
            string tabela, string coloana, string valoare)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tran;
                cmd.CommandText = $"SELECT Id FROM {tabela} WHERE {coloana} = @V";
                cmd.Parameters.AddWithValue("@V", valoare);
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
