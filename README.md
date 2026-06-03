# Gestiune Vânzări — Windows Forms C#

Aplicație desktop pentru gestiunea unui magazin: produse, clienți, categorii și tranzacții de vânzare. Construită ca proiect de laborator pentru materia **Programarea Aplicațiilor Windows** (PAW).

---

## Screenshots

| Categorii | Produse |
|-----------|---------|
| ![Categorii](Screenshots/categorii.png) | ![Produse](Screenshots/produse.png) |

| Clienți | Tranzacții |
|---------|------------|
| ![Clienți](Screenshots/clienti.png) | ![Tranzacții](Screenshots/tranzactii.png) |

---

## Structura proiectului

```
GestiuneVanzari/
├── DataAccess/
│   └── DatabaseInitializer.cs   ← creare DB + tabele + date inițiale
├── Models/
│   ├── Categorie.cs
│   ├── Client.cs
│   ├── Produs.cs
│   └── Tranzactie.cs
├── Repositories/
│   ├── CategorieRepository.cs
│   ├── ClientRepository.cs
│   ├── ProdusRepository.cs
│   └── TranzactieRepository.cs
├── FormPrincipal.cs             ← UI principal, 4 tab-uri
├── Program.cs                   ← punct de intrare
└── App.config
```

---

## Baza de date

### Creare automată

La prima rulare, `Program.cs` apelează `DatabaseInitializer.Initializeaza()`, care execută trei pași în ordine:

```
Initializeaza()
  ├── CreeazaFisierBazaDeDate()  → creează fișierul .mdf pe disc (doar dacă nu există)
  ├── CreeazaTabele()            → creează cele 4 tabele (IF NOT EXISTS)
  └── PopuleazaDateInitiale()    → inserează date demo (doar dacă DB este goală)
```

Aplicația se auto-configurează — nu este nevoie să rulezi niciun script SQL manual.

### LocalDB cu AttachDbFilename

```
Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\GestiuneVanzari.mdf;Integrated Security=True
```

`|DataDirectory|` este rezolvat în `Program.cs` cu `AppDomain.CurrentDomain.SetData("DataDirectory", Application.StartupPath)`, astfel că fișierul `.mdf` se creează în același folder cu executabilul — portabil, fără server SQL separat.

### Schema

```
Categorii (Id, Denumire, Descriere)
    │
    └── Produse (Id, Denumire, Pret, Stoc, CategorieId → FK)
                    │
Clienti (Id, Nume, Prenume, Email, Telefon)
    │   │
    └───┴── Tranzactii (Id, ClientId → FK, ProdusId → FK, Cantitate, PretUnitar, DataTranzactie)
```

Constrângerile de unicitate sunt aplicate atât la nivel de DB (`UNIQUE` constraint) cât și în formular:

| Câmp | Regulă |
|---|---|
| `Categorii.Denumire` | unic |
| `Produse.Denumire` | unic |
| `Clienti.Email` | unic, trebuie să conțină `@` |
| `Clienti.Telefon` | unic, exact 10 cifre |

Dacă o constrângere e violată la nivel DB, repository-ul prinde `SqlException` (codul 2627/2601) și aruncă un mesaj lizibil în loc de eroarea tehnică SQL.

### Date inițiale

La prima pornire se inserează automat:
- 5 categorii (Electronice, Îmbrăcăminte, Alimente, Papetărie, Sport)
- 5 clienți
- 13 produse distribuite pe categorii
- 10 tranzacții istorice (ianuarie–martie 2025)

Inserarea se face într-o singură `SqlTransaction` pentru consistență.

---

## Modele

| Clasă | Proprietăți notabile |
|---|---|
| `Categorie` | `Id`, `Denumire`, `Descriere`; `ToString()` returnează `Denumire` (util în ComboBox) |
| `Client` | `Id`, `Nume`, `Prenume`, `Email`, `Telefon` |
| `Produs` | `Id`, `Denumire`, `Pret`, `Stoc`, `CategorieId`, `NumeCategorie` (populat din JOIN) |
| `Tranzactie` | `Id`, `ClientId`, `NumeClient`, `ProdusId`, `NumeProdus`, `Cantitate`, `PretUnitar`, `DataTranzactie`; `Total` calculat (`Cantitate × PretUnitar`) |

`NumeCategorie`, `NumeClient`, `NumeProdus` nu există în baza de date — sunt populați prin `INNER JOIN` în repository, pentru a nu afișa ID-uri brute în interfață.

---

## Repository Pattern

Fiecare entitate are propriul repository cu operațiile standard:

```csharp
public class CategorieRepository
{
    private const string CONNECTION_STRING = @"...";

    public List<Categorie> GetAll() { ... }
    public Categorie GetById(int id) { ... }
    public void Add(Categorie c) { ... }
    public void Update(Categorie c) { ... }
    public void Delete(int id) { ... }

    private Categorie CitesteCategorie(SqlDataReader reader) { ... }
}
```

`CitesteEntitate(SqlDataReader)` este un helper privat care mapează coloanele la proprietățile modelului — dacă se adaugă o coloană, se modifică doar acolo.

Excepțiile `SqlException` sunt prinse și re-aruncate cu mesaj contextual, păstrând `InnerException` pentru debugging:

```csharp
catch (SqlException ex)
{
    throw new Exception("Eroare la adăugarea produsului.", ex);
}
```

### Operații atomice în TranzactieRepository

Adăugarea sau ștergerea unei tranzacții modifică și stocul produsului. Cele două operații sunt învelite într-o `SqlTransaction`:

```
Add:
  BEGIN TRANSACTION
    INSERT INTO Tranzactii (...)
    UPDATE Produse SET Stoc = Stoc - @Cantitate WHERE Id = @ProdusId
  COMMIT

Delete:
  BEGIN TRANSACTION
    UPDATE Produse SET Stoc = Stoc + @Cantitate WHERE Id = @ProdusId
    DELETE FROM Tranzactii WHERE Id = @Id
  COMMIT
```

---

## Formularul principal

`FormPrincipal` conține un `TabControl` cu 4 tab-uri (câte unul per entitate), fiecare cu un formular de editare în stânga și un `DataGridView` în dreapta.

**DataGridView:**
- `ReadOnly = true` — editarea se face prin formular, nu direct în grilă
- `FullRowSelect` — click pe orice celulă selectează rândul întreg
- `RowHeadersVisible = false` — aspect mai curat
- Coloanele `Id` sunt ascunse — necesare intern pentru CRUD, dar irelevante pentru utilizator

**Căutare:** filtrare in-memory pe lista deja încărcată, fără interogare SQL la fiecare tastă.

**Selectare automată:** `SelectionChanged` completează automat câmpurile formularului când utilizatorul face click pe un rând din grilă.

---

## Cum rulezi proiectul

**Cerințe:**
- Visual Studio 2022+
- .NET Framework 4.8.1
- SQL Server LocalDB (instalat automat cu Visual Studio)

**Pași:**
1. Deschide `GestiuneVanzari.sln` în Visual Studio
2. Apasă `F5`
3. La prima rulare, aplicația creează automat baza de date și o populează cu date demo

> **Notă:** pe unele versiuni de LocalDB în VM-uri, `sp_detachdb` nu este disponibil. Codul folosește `sp_detach_db`, compatibil cu toate versiunile moderne.
