using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using GestiuneVanzari.Models;
using GestiuneVanzari.Repositories;

namespace GestiuneVanzari
{
    public partial class FormPrincipal : Form
    {
        private readonly CategorieRepository _categorieRepo = new CategorieRepository();
        private readonly ProdusRepository    _produsRepo    = new ProdusRepository();
        private readonly ClientRepository    _clientRepo    = new ClientRepository();
        private readonly TranzactieRepository _tranzactieRepo = new TranzactieRepository();

        private List<Categorie>  _categorii  = new List<Categorie>();
        private List<Produs>     _produse    = new List<Produs>();
        private List<Client>     _clienti    = new List<Client>();
        private List<Tranzactie> _tranzactii = new List<Tranzactie>();

        private int _idCategorieSelectata = -1;
        private int _idProdusSelectat     = -1;
        private int _idClientSelectat     = -1;
        private int _idTranzactieSelectata = -1;

        public FormPrincipal()
        {
            InitializeComponent();
            IncarcaToateDatale();
        }

        private void IncarcaToateDatale()
        {
            _categorii  = _categorieRepo.GetAll();
            _produse    = _produsRepo.GetAll();
            _clienti    = _clientRepo.GetAll();
            _tranzactii = _tranzactieRepo.GetAll();

            RefreshGridCategorii(_categorii);
            RefreshGridProduse(_produse);
            RefreshGridClienti(_clienti);
            RefreshGridTranzactii(_tranzactii);
            PopuleazaComboBoxuri();
        }

        private void RefreshGridCategorii(List<Categorie> categorii)
        {
            dgvCategorii.DataSource = null;
            dgvCategorii.DataSource = categorii;
            ConfigureazaColoaneCategorii();
        }

        private void ConfigureazaColoaneCategorii()
        {
            if (dgvCategorii.Columns["Id"] == null) return;
            dgvCategorii.Columns["Id"].Visible = false;
            dgvCategorii.Columns["Denumire"].HeaderText  = "Denumire";
            dgvCategorii.Columns["Descriere"].HeaderText = "Descriere";
            dgvCategorii.Columns["Denumire"].Width  = 180;
            dgvCategorii.Columns["Descriere"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void btnAdaugaCategorie_Click(object sender, EventArgs e)
        {
            var categorie = CitesteFormularCategorie();
            if (categorie == null) return;

            try
            {
                _categorieRepo.Add(categorie);
                _categorii = _categorieRepo.GetAll();
                RefreshGridCategorii(_categorii);
                PopuleazaComboBoxuri();
                CurataFormularCategorie();

                MessageBox.Show("Categoria a fost adaugata!", "Succes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificaCategorie_Click(object sender, EventArgs e)
        {
            if (_idCategorieSelectata < 0)
            {
                MessageBox.Show("Selectati o categorie din tabel!", "Atentie",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var categorie = CitesteFormularCategorie();
            if (categorie == null) return;

            categorie.Id = _idCategorieSelectata;

            try
            {
                _categorieRepo.Update(categorie);
                _categorii = _categorieRepo.GetAll();
                _produse   = _produsRepo.GetAll();
                RefreshGridCategorii(_categorii);
                RefreshGridProduse(_produse);
                PopuleazaComboBoxuri();
                CurataFormularCategorie();

                MessageBox.Show("Categoria a fost modificata!", "Succes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStergeCategorie_Click(object sender, EventArgs e)
        {
            if (_idCategorieSelectata < 0)
            {
                MessageBox.Show("Selectati o categorie din tabel!", "Atentie",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var denumire = txtDenumireCategorie.Text;
            if (MessageBox.Show($"Stergeti categoria '{denumire}'? Toate produsele din ea vor fi afectate.",
                "Confirmare stergere", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _categorieRepo.Delete(_idCategorieSelectata);
                _categorii = _categorieRepo.GetAll();
                RefreshGridCategorii(_categorii);
                PopuleazaComboBoxuri();
                CurataFormularCategorie();

                MessageBox.Show("Categoria a fost stearsa!", "Succes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nu se poate sterge categoria: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCategorii_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCategorii.CurrentRow == null || dgvCategorii.CurrentRow.Index < 0) return;

            var row = dgvCategorii.CurrentRow;
            _idCategorieSelectata = (int)(row.Cells["Id"].Value ?? -1);
            if (_idCategorieSelectata < 0) return;

            txtDenumireCategorie.Text = row.Cells["Denumire"].Value?.ToString();
            txtDescriereCategorie.Text = row.Cells["Descriere"].Value?.ToString();
        }

        private void txtCautareCategorie_TextChanged(object sender, EventArgs e)
        {
            var text = txtCautareCategorie.Text.ToLower();
            var filtrate = _categorii.Where(c =>
                c.Denumire.ToLower().Contains(text) ||
                c.Descriere.ToLower().Contains(text)).ToList();
            RefreshGridCategorii(filtrate);
        }

        private Categorie CitesteFormularCategorie()
        {
            if (string.IsNullOrWhiteSpace(txtDenumireCategorie.Text))
            {
                MessageBox.Show("Denumirea categoriei este obligatorie!", "Validare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDenumireCategorie.Focus();
                return null;
            }

            return new Categorie
            {
                Denumire  = txtDenumireCategorie.Text.Trim(),
                Descriere = txtDescriereCategorie.Text.Trim()
            };
        }

        private void CurataFormularCategorie()
        {
            txtDenumireCategorie.Text  = string.Empty;
            txtDescriereCategorie.Text = string.Empty;
            _idCategorieSelectata      = -1;
            dgvCategorii.ClearSelection();
            txtDenumireCategorie.Focus();
        }

        private void RefreshGridProduse(List<Produs> produse)
        {
            dgvProduse.DataSource = null;
            dgvProduse.DataSource = produse;
            ConfigureazaColoaneProduse();
        }

        private void ConfigureazaColoaneProduse()
        {
            if (dgvProduse.Columns["Id"] == null) return;
            dgvProduse.Columns["Id"].Visible         = false;
            dgvProduse.Columns["CategorieId"].Visible = false;
            dgvProduse.Columns["Denumire"].HeaderText      = "Denumire";
            dgvProduse.Columns["Pret"].HeaderText          = "Pret (RON)";
            dgvProduse.Columns["Stoc"].HeaderText          = "Stoc";
            dgvProduse.Columns["NumeCategorie"].HeaderText = "Categorie";
            dgvProduse.Columns["Pret"].DefaultCellStyle.Format = "N2";
            dgvProduse.Columns["Denumire"].Width      = 160;
            dgvProduse.Columns["NumeCategorie"].Width = 120;
            dgvProduse.Columns["Stoc"].Width          = 60;
            dgvProduse.Columns["Pret"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void btnAdaugaProdus_Click(object sender, EventArgs e)
        {
            var produs = CitesteFormularProdus();
            if (produs == null) return;

            try
            {
                _produsRepo.Add(produs);
                _produse = _produsRepo.GetAll();
                RefreshGridProduse(_produse);
                PopuleazaComboBoxuri();
                CurataFormularProdus();

                MessageBox.Show("Produsul a fost adaugat!", "Succes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificaProdus_Click(object sender, EventArgs e)
        {
            if (_idProdusSelectat < 0)
            {
                MessageBox.Show("Selectati un produs din tabel!", "Atentie",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var produs = CitesteFormularProdus();
            if (produs == null) return;

            produs.Id = _idProdusSelectat;

            try
            {
                _produsRepo.Update(produs);
                _produse    = _produsRepo.GetAll();
                _tranzactii = _tranzactieRepo.GetAll();
                RefreshGridProduse(_produse);
                RefreshGridTranzactii(_tranzactii);
                PopuleazaComboBoxuri();
                CurataFormularProdus();

                MessageBox.Show("Produsul a fost modificat!", "Succes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStergeProdus_Click(object sender, EventArgs e)
        {
            if (_idProdusSelectat < 0)
            {
                MessageBox.Show("Selectati un produs din tabel!", "Atentie",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Stergeti produsul '{txtDenumireProdus.Text}'?",
                "Confirmare stergere", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _produsRepo.Delete(_idProdusSelectat);
                _produse = _produsRepo.GetAll();
                RefreshGridProduse(_produse);
                PopuleazaComboBoxuri();
                CurataFormularProdus();

                MessageBox.Show("Produsul a fost sters!", "Succes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nu se poate sterge produsul: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProduse_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProduse.CurrentRow == null || dgvProduse.CurrentRow.Index < 0) return;

            var row = dgvProduse.CurrentRow;
            _idProdusSelectat = (int)(row.Cells["Id"].Value ?? -1);
            if (_idProdusSelectat < 0) return;

            var produs = _produse.Find(p => p.Id == _idProdusSelectat);
            if (produs == null) return;

            txtDenumireProdus.Text = produs.Denumire;
            txtPret.Text           = produs.Pret.ToString("0.00");
            txtStoc.Text           = produs.Stoc.ToString();

            for (int i = 0; i < cmbCategorieProdus.Items.Count; i++)
            {
                if (((Categorie)cmbCategorieProdus.Items[i]).Id == produs.CategorieId)
                {
                    cmbCategorieProdus.SelectedIndex = i;
                    break;
                }
            }
        }

        private void txtCautareProdus_TextChanged(object sender, EventArgs e)
        {
            var text = txtCautareProdus.Text.ToLower();
            var filtrate = _produse.Where(p =>
                p.Denumire.ToLower().Contains(text) ||
                p.NumeCategorie.ToLower().Contains(text)).ToList();
            RefreshGridProduse(filtrate);
        }

        private Produs CitesteFormularProdus()
        {
            if (string.IsNullOrWhiteSpace(txtDenumireProdus.Text))
            {
                MessageBox.Show("Denumirea produsului este obligatorie!", "Validare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDenumireProdus.Focus();
                return null;
            }

            decimal pret;
            if (!decimal.TryParse(txtPret.Text, out pret) || pret < 0)
            {
                MessageBox.Show("Pretul trebuie sa fie un numar pozitiv!", "Validare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPret.Focus();
                return null;
            }

            int stoc;
            if (!int.TryParse(txtStoc.Text, out stoc) || stoc < 0)
            {
                MessageBox.Show("Stocul trebuie sa fie un numar intreg pozitiv!", "Validare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStoc.Focus();
                return null;
            }

            var categorie = cmbCategorieProdus.SelectedItem as Categorie;
            if (categorie == null)
            {
                MessageBox.Show("Selectati o categorie!", "Validare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategorieProdus.Focus();
                return null;
            }

            return new Produs
            {
                Denumire    = txtDenumireProdus.Text.Trim(),
                Pret        = pret,
                Stoc        = stoc,
                CategorieId = categorie.Id
            };
        }

        private void CurataFormularProdus()
        {
            txtDenumireProdus.Text       = string.Empty;
            txtPret.Text                 = string.Empty;
            txtStoc.Text                 = string.Empty;
            cmbCategorieProdus.SelectedIndex = -1;
            _idProdusSelectat            = -1;
            dgvProduse.ClearSelection();
            txtDenumireProdus.Focus();
        }

        private void RefreshGridClienti(List<Client> clienti)
        {
            dgvClienti.DataSource = null;
            dgvClienti.DataSource = clienti;
            ConfigureazaColoaneClienti();
        }

        private void ConfigureazaColoaneClienti()
        {
            if (dgvClienti.Columns["Id"] == null) return;
            dgvClienti.Columns["Id"].Visible          = false;
            dgvClienti.Columns["Nume"].HeaderText     = "Nume";
            dgvClienti.Columns["Prenume"].HeaderText  = "Prenume";
            dgvClienti.Columns["Email"].HeaderText    = "Email";
            dgvClienti.Columns["Telefon"].HeaderText  = "Telefon";
            dgvClienti.Columns["Nume"].Width    = 120;
            dgvClienti.Columns["Prenume"].Width = 120;
            dgvClienti.Columns["Telefon"].Width = 110;
            dgvClienti.Columns["Email"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void btnAdaugaClient_Click(object sender, EventArgs e)
        {
            var client = CitesteFormularClient();
            if (client == null) return;

            try
            {
                _clientRepo.Add(client);
                _clienti = _clientRepo.GetAll();
                RefreshGridClienti(_clienti);
                PopuleazaComboBoxuri();
                CurataFormularClient();

                MessageBox.Show("Clientul a fost adaugat!", "Succes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificaClient_Click(object sender, EventArgs e)
        {
            if (_idClientSelectat < 0)
            {
                MessageBox.Show("Selectati un client din tabel!", "Atentie",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var client = CitesteFormularClient();
            if (client == null) return;

            client.Id = _idClientSelectat;

            try
            {
                _clientRepo.Update(client);
                _clienti    = _clientRepo.GetAll();
                _tranzactii = _tranzactieRepo.GetAll();
                RefreshGridClienti(_clienti);
                RefreshGridTranzactii(_tranzactii);
                PopuleazaComboBoxuri();
                CurataFormularClient();

                MessageBox.Show("Clientul a fost modificat!", "Succes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStergeClient_Click(object sender, EventArgs e)
        {
            if (_idClientSelectat < 0)
            {
                MessageBox.Show("Selectati un client din tabel!", "Atentie",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Stergeti clientul '{txtNume.Text} {txtPrenume.Text}'?",
                "Confirmare stergere", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _clientRepo.Delete(_idClientSelectat);
                _clienti    = _clientRepo.GetAll();
                _tranzactii = _tranzactieRepo.GetAll();
                RefreshGridClienti(_clienti);
                RefreshGridTranzactii(_tranzactii);
                PopuleazaComboBoxuri();
                CurataFormularClient();

                MessageBox.Show("Clientul a fost sters!", "Succes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nu se poate sterge clientul: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvClienti_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClienti.CurrentRow == null || dgvClienti.CurrentRow.Index < 0) return;

            var row = dgvClienti.CurrentRow;
            _idClientSelectat = (int)(row.Cells["Id"].Value ?? -1);
            if (_idClientSelectat < 0) return;

            txtNume.Text    = row.Cells["Nume"].Value?.ToString();
            txtPrenume.Text = row.Cells["Prenume"].Value?.ToString();
            txtEmail.Text   = row.Cells["Email"].Value?.ToString();
            txtTelefon.Text = row.Cells["Telefon"].Value?.ToString();
        }

        private void txtCautareClient_TextChanged(object sender, EventArgs e)
        {
            var text = txtCautareClient.Text.ToLower();
            var filtrati = _clienti.Where(c =>
                c.Nume.ToLower().Contains(text)    ||
                c.Prenume.ToLower().Contains(text) ||
                c.Email.ToLower().Contains(text)   ||
                c.Telefon.ToLower().Contains(text)).ToList();
            RefreshGridClienti(filtrati);
        }

        private Client CitesteFormularClient()
        {
            if (string.IsNullOrWhiteSpace(txtNume.Text))
            {
                MessageBox.Show("Numele clientului este obligatoriu!", "Validare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNume.Focus();
                return null;
            }
            if (string.IsNullOrWhiteSpace(txtPrenume.Text))
            {
                MessageBox.Show("Prenumele clientului este obligatoriu!", "Validare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrenume.Focus();
                return null;
            }

            var email = txtEmail.Text.Trim();
            if (!string.IsNullOrEmpty(email) && !email.Contains("@"))
            {
                MessageBox.Show("Adresa de email trebuie sa contina '@'!", "Validare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return null;
            }

            var telefon = txtTelefon.Text.Trim().Replace(" ", "").Replace("-", "");
            if (!string.IsNullOrEmpty(telefon))
            {
                bool doar10Cifre = telefon.Length == 10;
                foreach (char ch in telefon)
                    if (!char.IsDigit(ch)) { doar10Cifre = false; break; }

                if (!doar10Cifre)
                {
                    MessageBox.Show("Numarul de telefon trebuie sa contina exact 10 cifre!", "Validare",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTelefon.Focus();
                    return null;
                }
            }

            return new Client
            {
                Nume    = txtNume.Text.Trim(),
                Prenume = txtPrenume.Text.Trim(),
                Email   = email,
                Telefon = string.IsNullOrEmpty(telefon) ? string.Empty : telefon
            };
        }

        private void CurataFormularClient()
        {
            txtNume.Text    = string.Empty;
            txtPrenume.Text = string.Empty;
            txtEmail.Text   = string.Empty;
            txtTelefon.Text = string.Empty;
            _idClientSelectat = -1;
            dgvClienti.ClearSelection();
            txtNume.Focus();
        }

        private void RefreshGridTranzactii(List<Tranzactie> tranzactii)
        {
            dgvTranzactii.DataSource = null;
            dgvTranzactii.DataSource = tranzactii;
            ConfigureazaColoaneTranzactii();
        }

        private void ConfigureazaColoaneTranzactii()
        {
            if (dgvTranzactii.Columns["Id"] == null) return;
            dgvTranzactii.Columns["Id"].Visible       = false;
            dgvTranzactii.Columns["ClientId"].Visible = false;
            dgvTranzactii.Columns["ProdusId"].Visible = false;
            dgvTranzactii.Columns["DataTranzactie"].HeaderText = "Data";
            dgvTranzactii.Columns["NumeClient"].HeaderText     = "Client";
            dgvTranzactii.Columns["NumeProdus"].HeaderText     = "Produs";
            dgvTranzactii.Columns["Cantitate"].HeaderText      = "Cantitate";
            dgvTranzactii.Columns["PretUnitar"].HeaderText     = "Pret unitar";
            dgvTranzactii.Columns["Total"].HeaderText          = "Total (RON)";
            dgvTranzactii.Columns["DataTranzactie"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            dgvTranzactii.Columns["PretUnitar"].DefaultCellStyle.Format = "N2";
            dgvTranzactii.Columns["Total"].DefaultCellStyle.Format      = "N2";
            dgvTranzactii.Columns["NumeClient"].Width     = 120;
            dgvTranzactii.Columns["NumeProdus"].Width     = 140;
            dgvTranzactii.Columns["Cantitate"].Width      = 65;
            dgvTranzactii.Columns["PretUnitar"].Width     = 90;
            dgvTranzactii.Columns["DataTranzactie"].Width = 130;
            dgvTranzactii.Columns["Total"].AutoSizeMode   = DataGridViewAutoSizeColumnMode.Fill;
            dgvTranzactii.Columns["Total"].MinimumWidth   = 90;
        }

        private void PopuleazaComboBoxuri()
        {
            var clientSelectat = cmbClientTranzactie.SelectedItem as Client;
            var produsSelectat = cmbProdusTranzactie.SelectedItem as Produs;

            cmbCategorieProdus.Items.Clear();
            foreach (var cat in _categorii)
                cmbCategorieProdus.Items.Add(cat);

            cmbClientTranzactie.Items.Clear();
            foreach (var cli in _clienti)
                cmbClientTranzactie.Items.Add(cli);

            cmbProdusTranzactie.Items.Clear();
            foreach (var pro in _produse)
                cmbProdusTranzactie.Items.Add(pro);

            if (clientSelectat != null)
            {
                var idx = _clienti.FindIndex(c => c.Id == clientSelectat.Id);
                cmbClientTranzactie.SelectedIndex = idx >= 0 ? idx : -1;
            }

            if (produsSelectat != null)
            {
                var idx = _produse.FindIndex(p => p.Id == produsSelectat.Id);
                cmbProdusTranzactie.SelectedIndex = idx >= 0 ? idx : -1;
            }
        }

        private void btnAdaugaTranzactie_Click(object sender, EventArgs e)
        {
            var tranzactie = CitesteFormularTranzactie();
            if (tranzactie == null) return;

            try
            {
                _tranzactieRepo.Add(tranzactie);
                ReincarcaDupaVanzare();
                CurataFormularTranzactie();

                MessageBox.Show("Tranzactia a fost inregistrata!", "Succes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la salvarea tranzactiei: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificaTranzactie_Click(object sender, EventArgs e)
        {
            if (_idTranzactieSelectata < 0)
            {
                MessageBox.Show("Selectati o tranzactie din tabel!", "Atentie",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tranzactie = CitesteFormularTranzactie();
            if (tranzactie == null) return;

            tranzactie.Id = _idTranzactieSelectata;

            try
            {
                _tranzactieRepo.Update(tranzactie);
                ReincarcaDupaVanzare();
                CurataFormularTranzactie();

                MessageBox.Show("Tranzactia a fost modificata!", "Succes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la modificarea tranzactiei: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStergeTranzactie_Click(object sender, EventArgs e)
        {
            if (_idTranzactieSelectata < 0)
            {
                MessageBox.Show("Selectati o tranzactie din tabel!", "Atentie",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Stergeti tranzactia? Stocul produsului va fi restaurat.",
                "Confirmare stergere", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _tranzactieRepo.Delete(_idTranzactieSelectata);
                ReincarcaDupaVanzare();
                CurataFormularTranzactie();

                MessageBox.Show("Tranzactia a fost stearsa si stocul restaurat!", "Succes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la stergerea tranzactiei: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTranzactii_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTranzactii.CurrentRow == null || dgvTranzactii.CurrentRow.Index < 0) return;

            var row = dgvTranzactii.CurrentRow;
            _idTranzactieSelectata = (int)(row.Cells["Id"].Value ?? -1);
            if (_idTranzactieSelectata < 0) return;

            var clientId = (int)(row.Cells["ClientId"].Value ?? -1);
            var produsId = (int)(row.Cells["ProdusId"].Value ?? -1);
            var cantitate = (int)(row.Cells["Cantitate"].Value ?? 1);

            for (int i = 0; i < cmbClientTranzactie.Items.Count; i++)
            {
                if (((Client)cmbClientTranzactie.Items[i]).Id == clientId)
                {
                    cmbClientTranzactie.SelectedIndex = i;
                    break;
                }
            }

            for (int i = 0; i < cmbProdusTranzactie.Items.Count; i++)
            {
                if (((Produs)cmbProdusTranzactie.Items[i]).Id == produsId)
                {
                    cmbProdusTranzactie.SelectedIndex = i;
                    break;
                }
            }

            nudCantitate.Value = cantitate;
        }

        private void cmbProdusTranzactie_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizeazaTotal();
        }

        private void nudCantitate_ValueChanged(object sender, EventArgs e)
        {
            ActualizeazaTotal();
        }

        private void ActualizeazaTotal()
        {
            var produs = cmbProdusTranzactie.SelectedItem as Produs;
            lblTotalCalculat.Text = produs != null
                ? $"Total: {produs.Pret * nudCantitate.Value:0.00} RON"
                : "Total: -";
        }

        private Tranzactie CitesteFormularTranzactie()
        {
            var client = cmbClientTranzactie.SelectedItem as Client;
            if (client == null)
            {
                MessageBox.Show("Selectati un client!", "Validare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            var produs = cmbProdusTranzactie.SelectedItem as Produs;
            if (produs == null)
            {
                MessageBox.Show("Selectati un produs!", "Validare",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            var cantitate = (int)nudCantitate.Value;
            if (produs.Stoc < cantitate)
            {
                MessageBox.Show($"Stoc insuficient pentru '{produs.Denumire}'! Disponibil: {produs.Stoc}",
                    "Validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return new Tranzactie
            {
                ClientId       = client.Id,
                ProdusId       = produs.Id,
                Cantitate      = cantitate,
                PretUnitar     = produs.Pret,
                DataTranzactie = DateTime.Now
            };
        }

        private void ReincarcaDupaVanzare()
        {
            _produse    = _produsRepo.GetAll();
            _tranzactii = _tranzactieRepo.GetAll();
            RefreshGridProduse(_produse);
            RefreshGridTranzactii(_tranzactii);
            PopuleazaComboBoxuri();
        }

        private void CurataFormularTranzactie()
        {
            cmbClientTranzactie.SelectedIndex = -1;
            cmbProdusTranzactie.SelectedIndex = -1;
            nudCantitate.Value = 1;
            lblTotalCalculat.Text = "Total: -";
            _idTranzactieSelectata = -1;
            dgvTranzactii.ClearSelection();
        }
    }
}
