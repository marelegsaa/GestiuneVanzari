namespace GestiuneVanzari
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabCategorii = new System.Windows.Forms.TabPage();
            this.grpDetaliiCategorie = new System.Windows.Forms.GroupBox();
            this.lblDenumireCategorie = new System.Windows.Forms.Label();
            this.txtDenumireCategorie = new System.Windows.Forms.TextBox();
            this.lblDescriere = new System.Windows.Forms.Label();
            this.txtDescriereCategorie = new System.Windows.Forms.TextBox();
            this.btnAdaugaCategorie = new System.Windows.Forms.Button();
            this.btnModificaCategorie = new System.Windows.Forms.Button();
            this.btnStergeCategorie = new System.Windows.Forms.Button();
            this.lblCautareCategorie = new System.Windows.Forms.Label();
            this.txtCautareCategorie = new System.Windows.Forms.TextBox();
            this.dgvCategorii = new System.Windows.Forms.DataGridView();
            this.tabProduse = new System.Windows.Forms.TabPage();
            this.grpDetaliiProdus = new System.Windows.Forms.GroupBox();
            this.lblDenumireProdus = new System.Windows.Forms.Label();
            this.txtDenumireProdus = new System.Windows.Forms.TextBox();
            this.lblPret = new System.Windows.Forms.Label();
            this.txtPret = new System.Windows.Forms.TextBox();
            this.lblStoc = new System.Windows.Forms.Label();
            this.txtStoc = new System.Windows.Forms.TextBox();
            this.lblCategorieProdus = new System.Windows.Forms.Label();
            this.cmbCategorieProdus = new System.Windows.Forms.ComboBox();
            this.btnAdaugaProdus = new System.Windows.Forms.Button();
            this.btnModificaProdus = new System.Windows.Forms.Button();
            this.btnStergeProdus = new System.Windows.Forms.Button();
            this.lblCautareProdus = new System.Windows.Forms.Label();
            this.txtCautareProdus = new System.Windows.Forms.TextBox();
            this.dgvProduse = new System.Windows.Forms.DataGridView();
            this.tabClienti = new System.Windows.Forms.TabPage();
            this.grpDetaliiClient = new System.Windows.Forms.GroupBox();
            this.lblNume = new System.Windows.Forms.Label();
            this.txtNume = new System.Windows.Forms.TextBox();
            this.lblPrenume = new System.Windows.Forms.Label();
            this.txtPrenume = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.btnAdaugaClient = new System.Windows.Forms.Button();
            this.btnModificaClient = new System.Windows.Forms.Button();
            this.btnStergeClient = new System.Windows.Forms.Button();
            this.lblCautareClient = new System.Windows.Forms.Label();
            this.txtCautareClient = new System.Windows.Forms.TextBox();
            this.dgvClienti = new System.Windows.Forms.DataGridView();
            this.tabTranzactii = new System.Windows.Forms.TabPage();
            this.grpDetalieTranzactie = new System.Windows.Forms.GroupBox();
            this.lblClientTranzactie = new System.Windows.Forms.Label();
            this.cmbClientTranzactie = new System.Windows.Forms.ComboBox();
            this.lblProdusTranzactie = new System.Windows.Forms.Label();
            this.cmbProdusTranzactie = new System.Windows.Forms.ComboBox();
            this.lblCantitateTranzactie = new System.Windows.Forms.Label();
            this.nudCantitate = new System.Windows.Forms.NumericUpDown();
            this.lblTotalCalculat = new System.Windows.Forms.Label();
            this.btnAdaugaTranzactie = new System.Windows.Forms.Button();
            this.btnModificaTranzactie = new System.Windows.Forms.Button();
            this.btnStergeTranzactie = new System.Windows.Forms.Button();
            this.dgvTranzactii = new System.Windows.Forms.DataGridView();

            this.tabMain.SuspendLayout();
            this.tabCategorii.SuspendLayout();
            this.grpDetaliiCategorie.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategorii)).BeginInit();
            this.tabProduse.SuspendLayout();
            this.grpDetaliiProdus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduse)).BeginInit();
            this.tabClienti.SuspendLayout();
            this.grpDetaliiClient.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClienti)).BeginInit();
            this.tabTranzactii.SuspendLayout();
            this.grpDetalieTranzactie.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantitate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTranzactii)).BeginInit();
            this.SuspendLayout();

            this.tabMain.Controls.Add(this.tabCategorii);
            this.tabMain.Controls.Add(this.tabProduse);
            this.tabMain.Controls.Add(this.tabClienti);
            this.tabMain.Controls.Add(this.tabTranzactii);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 0);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(944, 561);
            this.tabMain.TabIndex = 0;

            this.tabCategorii.Controls.Add(this.grpDetaliiCategorie);
            this.tabCategorii.Controls.Add(this.lblCautareCategorie);
            this.tabCategorii.Controls.Add(this.txtCautareCategorie);
            this.tabCategorii.Controls.Add(this.dgvCategorii);
            this.tabCategorii.Location = new System.Drawing.Point(4, 24);
            this.tabCategorii.Name = "tabCategorii";
            this.tabCategorii.Padding = new System.Windows.Forms.Padding(3);
            this.tabCategorii.Size = new System.Drawing.Size(936, 533);
            this.tabCategorii.TabIndex = 0;
            this.tabCategorii.Text = "Categorii";
            this.tabCategorii.UseVisualStyleBackColor = true;

            this.grpDetaliiCategorie.Controls.Add(this.lblDenumireCategorie);
            this.grpDetaliiCategorie.Controls.Add(this.txtDenumireCategorie);
            this.grpDetaliiCategorie.Controls.Add(this.lblDescriere);
            this.grpDetaliiCategorie.Controls.Add(this.txtDescriereCategorie);
            this.grpDetaliiCategorie.Controls.Add(this.btnAdaugaCategorie);
            this.grpDetaliiCategorie.Controls.Add(this.btnModificaCategorie);
            this.grpDetaliiCategorie.Controls.Add(this.btnStergeCategorie);
            this.grpDetaliiCategorie.Location = new System.Drawing.Point(6, 6);
            this.grpDetaliiCategorie.Name = "grpDetaliiCategorie";
            this.grpDetaliiCategorie.Size = new System.Drawing.Size(275, 521);
            this.grpDetaliiCategorie.TabIndex = 0;
            this.grpDetaliiCategorie.TabStop = false;
            this.grpDetaliiCategorie.Text = "Detalii categorie";

            this.lblDenumireCategorie.AutoSize = true;
            this.lblDenumireCategorie.Location = new System.Drawing.Point(6, 24);
            this.lblDenumireCategorie.Name = "lblDenumireCategorie";
            this.lblDenumireCategorie.TabIndex = 0;
            this.lblDenumireCategorie.Text = "Denumire:";

            this.txtDenumireCategorie.Location = new System.Drawing.Point(92, 21);
            this.txtDenumireCategorie.Name = "txtDenumireCategorie";
            this.txtDenumireCategorie.Size = new System.Drawing.Size(174, 23);
            this.txtDenumireCategorie.TabIndex = 1;

            this.lblDescriere.AutoSize = true;
            this.lblDescriere.Location = new System.Drawing.Point(6, 57);
            this.lblDescriere.Name = "lblDescriere";
            this.lblDescriere.TabIndex = 2;
            this.lblDescriere.Text = "Descriere:";

            this.txtDescriereCategorie.Location = new System.Drawing.Point(92, 54);
            this.txtDescriereCategorie.Name = "txtDescriereCategorie";
            this.txtDescriereCategorie.Size = new System.Drawing.Size(174, 23);
            this.txtDescriereCategorie.TabIndex = 3;

            this.btnAdaugaCategorie.Location = new System.Drawing.Point(6, 92);
            this.btnAdaugaCategorie.Name = "btnAdaugaCategorie";
            this.btnAdaugaCategorie.Size = new System.Drawing.Size(261, 30);
            this.btnAdaugaCategorie.TabIndex = 4;
            this.btnAdaugaCategorie.Text = "Adauga Categorie";
            this.btnAdaugaCategorie.UseVisualStyleBackColor = true;
            this.btnAdaugaCategorie.Click += new System.EventHandler(this.btnAdaugaCategorie_Click);

            this.btnModificaCategorie.Location = new System.Drawing.Point(6, 130);
            this.btnModificaCategorie.Name = "btnModificaCategorie";
            this.btnModificaCategorie.Size = new System.Drawing.Size(261, 30);
            this.btnModificaCategorie.TabIndex = 5;
            this.btnModificaCategorie.Text = "Modifica Categorie";
            this.btnModificaCategorie.UseVisualStyleBackColor = true;
            this.btnModificaCategorie.Click += new System.EventHandler(this.btnModificaCategorie_Click);

            this.btnStergeCategorie.Location = new System.Drawing.Point(6, 168);
            this.btnStergeCategorie.Name = "btnStergeCategorie";
            this.btnStergeCategorie.Size = new System.Drawing.Size(261, 30);
            this.btnStergeCategorie.TabIndex = 6;
            this.btnStergeCategorie.Text = "Sterge Categorie";
            this.btnStergeCategorie.UseVisualStyleBackColor = true;
            this.btnStergeCategorie.Click += new System.EventHandler(this.btnStergeCategorie_Click);

            this.lblCautareCategorie.AutoSize = true;
            this.lblCautareCategorie.Location = new System.Drawing.Point(289, 12);
            this.lblCautareCategorie.Name = "lblCautareCategorie";
            this.lblCautareCategorie.TabIndex = 7;
            this.lblCautareCategorie.Text = "Cautare:";

            this.txtCautareCategorie.Location = new System.Drawing.Point(351, 8);
            this.txtCautareCategorie.Name = "txtCautareCategorie";
            this.txtCautareCategorie.Size = new System.Drawing.Size(576, 23);
            this.txtCautareCategorie.TabIndex = 8;
            this.txtCautareCategorie.TextChanged += new System.EventHandler(this.txtCautareCategorie_TextChanged);

            this.dgvCategorii.AllowUserToAddRows    = false;
            this.dgvCategorii.AllowUserToDeleteRows = false;
            this.dgvCategorii.MultiSelect           = false;
            this.dgvCategorii.ReadOnly              = true;
            this.dgvCategorii.RowHeadersVisible     = false;
            this.dgvCategorii.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategorii.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.dgvCategorii.Location = new System.Drawing.Point(289, 38);
            this.dgvCategorii.Name = "dgvCategorii";
            this.dgvCategorii.Size = new System.Drawing.Size(638, 486);
            this.dgvCategorii.TabIndex = 9;
            this.dgvCategorii.SelectionChanged += new System.EventHandler(this.dgvCategorii_SelectionChanged);

            this.tabProduse.Controls.Add(this.grpDetaliiProdus);
            this.tabProduse.Controls.Add(this.lblCautareProdus);
            this.tabProduse.Controls.Add(this.txtCautareProdus);
            this.tabProduse.Controls.Add(this.dgvProduse);
            this.tabProduse.Location = new System.Drawing.Point(4, 24);
            this.tabProduse.Name = "tabProduse";
            this.tabProduse.Padding = new System.Windows.Forms.Padding(3);
            this.tabProduse.Size = new System.Drawing.Size(936, 533);
            this.tabProduse.TabIndex = 1;
            this.tabProduse.Text = "Produse";
            this.tabProduse.UseVisualStyleBackColor = true;

            this.grpDetaliiProdus.Controls.Add(this.lblDenumireProdus);
            this.grpDetaliiProdus.Controls.Add(this.txtDenumireProdus);
            this.grpDetaliiProdus.Controls.Add(this.lblPret);
            this.grpDetaliiProdus.Controls.Add(this.txtPret);
            this.grpDetaliiProdus.Controls.Add(this.lblStoc);
            this.grpDetaliiProdus.Controls.Add(this.txtStoc);
            this.grpDetaliiProdus.Controls.Add(this.lblCategorieProdus);
            this.grpDetaliiProdus.Controls.Add(this.cmbCategorieProdus);
            this.grpDetaliiProdus.Controls.Add(this.btnAdaugaProdus);
            this.grpDetaliiProdus.Controls.Add(this.btnModificaProdus);
            this.grpDetaliiProdus.Controls.Add(this.btnStergeProdus);
            this.grpDetaliiProdus.Location = new System.Drawing.Point(6, 6);
            this.grpDetaliiProdus.Name = "grpDetaliiProdus";
            this.grpDetaliiProdus.Size = new System.Drawing.Size(275, 521);
            this.grpDetaliiProdus.TabIndex = 0;
            this.grpDetaliiProdus.TabStop = false;
            this.grpDetaliiProdus.Text = "Detalii produs";

            this.lblDenumireProdus.AutoSize = true;
            this.lblDenumireProdus.Location = new System.Drawing.Point(6, 24);
            this.lblDenumireProdus.Name = "lblDenumireProdus";
            this.lblDenumireProdus.TabIndex = 0;
            this.lblDenumireProdus.Text = "Denumire:";

            this.txtDenumireProdus.Location = new System.Drawing.Point(92, 21);
            this.txtDenumireProdus.Name = "txtDenumireProdus";
            this.txtDenumireProdus.Size = new System.Drawing.Size(174, 23);
            this.txtDenumireProdus.TabIndex = 1;

            this.lblPret.AutoSize = true;
            this.lblPret.Location = new System.Drawing.Point(6, 57);
            this.lblPret.Name = "lblPret";
            this.lblPret.TabIndex = 2;
            this.lblPret.Text = "Pret (RON):";

            this.txtPret.Location = new System.Drawing.Point(92, 54);
            this.txtPret.Name = "txtPret";
            this.txtPret.Size = new System.Drawing.Size(174, 23);
            this.txtPret.TabIndex = 3;

            this.lblStoc.AutoSize = true;
            this.lblStoc.Location = new System.Drawing.Point(6, 90);
            this.lblStoc.Name = "lblStoc";
            this.lblStoc.TabIndex = 4;
            this.lblStoc.Text = "Stoc:";

            this.txtStoc.Location = new System.Drawing.Point(92, 87);
            this.txtStoc.Name = "txtStoc";
            this.txtStoc.Size = new System.Drawing.Size(174, 23);
            this.txtStoc.TabIndex = 5;

            this.lblCategorieProdus.AutoSize = true;
            this.lblCategorieProdus.Location = new System.Drawing.Point(6, 123);
            this.lblCategorieProdus.Name = "lblCategorieProdus";
            this.lblCategorieProdus.TabIndex = 6;
            this.lblCategorieProdus.Text = "Categorie:";

            this.cmbCategorieProdus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategorieProdus.FormattingEnabled = true;
            this.cmbCategorieProdus.Location = new System.Drawing.Point(92, 120);
            this.cmbCategorieProdus.Name = "cmbCategorieProdus";
            this.cmbCategorieProdus.Size = new System.Drawing.Size(174, 23);
            this.cmbCategorieProdus.TabIndex = 7;

            this.btnAdaugaProdus.Location = new System.Drawing.Point(6, 158);
            this.btnAdaugaProdus.Name = "btnAdaugaProdus";
            this.btnAdaugaProdus.Size = new System.Drawing.Size(261, 30);
            this.btnAdaugaProdus.TabIndex = 8;
            this.btnAdaugaProdus.Text = "Adauga Produs";
            this.btnAdaugaProdus.UseVisualStyleBackColor = true;
            this.btnAdaugaProdus.Click += new System.EventHandler(this.btnAdaugaProdus_Click);

            this.btnModificaProdus.Location = new System.Drawing.Point(6, 196);
            this.btnModificaProdus.Name = "btnModificaProdus";
            this.btnModificaProdus.Size = new System.Drawing.Size(261, 30);
            this.btnModificaProdus.TabIndex = 9;
            this.btnModificaProdus.Text = "Modifica Produs";
            this.btnModificaProdus.UseVisualStyleBackColor = true;
            this.btnModificaProdus.Click += new System.EventHandler(this.btnModificaProdus_Click);

            this.btnStergeProdus.Location = new System.Drawing.Point(6, 234);
            this.btnStergeProdus.Name = "btnStergeProdus";
            this.btnStergeProdus.Size = new System.Drawing.Size(261, 30);
            this.btnStergeProdus.TabIndex = 10;
            this.btnStergeProdus.Text = "Sterge Produs";
            this.btnStergeProdus.UseVisualStyleBackColor = true;
            this.btnStergeProdus.Click += new System.EventHandler(this.btnStergeProdus_Click);

            this.lblCautareProdus.AutoSize = true;
            this.lblCautareProdus.Location = new System.Drawing.Point(289, 12);
            this.lblCautareProdus.Name = "lblCautareProdus";
            this.lblCautareProdus.TabIndex = 11;
            this.lblCautareProdus.Text = "Cautare:";

            this.txtCautareProdus.Location = new System.Drawing.Point(351, 8);
            this.txtCautareProdus.Name = "txtCautareProdus";
            this.txtCautareProdus.Size = new System.Drawing.Size(576, 23);
            this.txtCautareProdus.TabIndex = 12;
            this.txtCautareProdus.TextChanged += new System.EventHandler(this.txtCautareProdus_TextChanged);

            this.dgvProduse.AllowUserToAddRows    = false;
            this.dgvProduse.AllowUserToDeleteRows = false;
            this.dgvProduse.MultiSelect           = false;
            this.dgvProduse.ReadOnly              = true;
            this.dgvProduse.RowHeadersVisible     = false;
            this.dgvProduse.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProduse.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.dgvProduse.Location = new System.Drawing.Point(289, 38);
            this.dgvProduse.Name = "dgvProduse";
            this.dgvProduse.Size = new System.Drawing.Size(638, 486);
            this.dgvProduse.TabIndex = 13;
            this.dgvProduse.SelectionChanged += new System.EventHandler(this.dgvProduse_SelectionChanged);

            this.tabClienti.Controls.Add(this.grpDetaliiClient);
            this.tabClienti.Controls.Add(this.lblCautareClient);
            this.tabClienti.Controls.Add(this.txtCautareClient);
            this.tabClienti.Controls.Add(this.dgvClienti);
            this.tabClienti.Location = new System.Drawing.Point(4, 24);
            this.tabClienti.Name = "tabClienti";
            this.tabClienti.Padding = new System.Windows.Forms.Padding(3);
            this.tabClienti.Size = new System.Drawing.Size(936, 533);
            this.tabClienti.TabIndex = 2;
            this.tabClienti.Text = "Clienti";
            this.tabClienti.UseVisualStyleBackColor = true;

            this.grpDetaliiClient.Controls.Add(this.lblNume);
            this.grpDetaliiClient.Controls.Add(this.txtNume);
            this.grpDetaliiClient.Controls.Add(this.lblPrenume);
            this.grpDetaliiClient.Controls.Add(this.txtPrenume);
            this.grpDetaliiClient.Controls.Add(this.lblEmail);
            this.grpDetaliiClient.Controls.Add(this.txtEmail);
            this.grpDetaliiClient.Controls.Add(this.lblTelefon);
            this.grpDetaliiClient.Controls.Add(this.txtTelefon);
            this.grpDetaliiClient.Controls.Add(this.btnAdaugaClient);
            this.grpDetaliiClient.Controls.Add(this.btnModificaClient);
            this.grpDetaliiClient.Controls.Add(this.btnStergeClient);
            this.grpDetaliiClient.Location = new System.Drawing.Point(6, 6);
            this.grpDetaliiClient.Name = "grpDetaliiClient";
            this.grpDetaliiClient.Size = new System.Drawing.Size(275, 521);
            this.grpDetaliiClient.TabIndex = 0;
            this.grpDetaliiClient.TabStop = false;
            this.grpDetaliiClient.Text = "Detalii client";

            this.lblNume.AutoSize = true;
            this.lblNume.Location = new System.Drawing.Point(6, 24);
            this.lblNume.Name = "lblNume";
            this.lblNume.TabIndex = 0;
            this.lblNume.Text = "Nume:";

            this.txtNume.Location = new System.Drawing.Point(92, 21);
            this.txtNume.Name = "txtNume";
            this.txtNume.Size = new System.Drawing.Size(174, 23);
            this.txtNume.TabIndex = 1;

            this.lblPrenume.AutoSize = true;
            this.lblPrenume.Location = new System.Drawing.Point(6, 57);
            this.lblPrenume.Name = "lblPrenume";
            this.lblPrenume.TabIndex = 2;
            this.lblPrenume.Text = "Prenume:";

            this.txtPrenume.Location = new System.Drawing.Point(92, 54);
            this.txtPrenume.Name = "txtPrenume";
            this.txtPrenume.Size = new System.Drawing.Size(174, 23);
            this.txtPrenume.TabIndex = 3;

            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(6, 90);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email:";

            this.txtEmail.Location = new System.Drawing.Point(92, 87);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(174, 23);
            this.txtEmail.TabIndex = 5;

            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(6, 123);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.TabIndex = 6;
            this.lblTelefon.Text = "Telefon:";

            this.txtTelefon.Location = new System.Drawing.Point(92, 120);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(174, 23);
            this.txtTelefon.TabIndex = 7;

            this.btnAdaugaClient.Location = new System.Drawing.Point(6, 158);
            this.btnAdaugaClient.Name = "btnAdaugaClient";
            this.btnAdaugaClient.Size = new System.Drawing.Size(261, 30);
            this.btnAdaugaClient.TabIndex = 8;
            this.btnAdaugaClient.Text = "Adauga Client";
            this.btnAdaugaClient.UseVisualStyleBackColor = true;
            this.btnAdaugaClient.Click += new System.EventHandler(this.btnAdaugaClient_Click);

            this.btnModificaClient.Location = new System.Drawing.Point(6, 196);
            this.btnModificaClient.Name = "btnModificaClient";
            this.btnModificaClient.Size = new System.Drawing.Size(261, 30);
            this.btnModificaClient.TabIndex = 9;
            this.btnModificaClient.Text = "Modifica Client";
            this.btnModificaClient.UseVisualStyleBackColor = true;
            this.btnModificaClient.Click += new System.EventHandler(this.btnModificaClient_Click);

            this.btnStergeClient.Location = new System.Drawing.Point(6, 234);
            this.btnStergeClient.Name = "btnStergeClient";
            this.btnStergeClient.Size = new System.Drawing.Size(261, 30);
            this.btnStergeClient.TabIndex = 10;
            this.btnStergeClient.Text = "Sterge Client";
            this.btnStergeClient.UseVisualStyleBackColor = true;
            this.btnStergeClient.Click += new System.EventHandler(this.btnStergeClient_Click);

            this.lblCautareClient.AutoSize = true;
            this.lblCautareClient.Location = new System.Drawing.Point(289, 12);
            this.lblCautareClient.Name = "lblCautareClient";
            this.lblCautareClient.TabIndex = 11;
            this.lblCautareClient.Text = "Cautare:";

            this.txtCautareClient.Location = new System.Drawing.Point(351, 8);
            this.txtCautareClient.Name = "txtCautareClient";
            this.txtCautareClient.Size = new System.Drawing.Size(576, 23);
            this.txtCautareClient.TabIndex = 12;
            this.txtCautareClient.TextChanged += new System.EventHandler(this.txtCautareClient_TextChanged);

            this.dgvClienti.AllowUserToAddRows    = false;
            this.dgvClienti.AllowUserToDeleteRows = false;
            this.dgvClienti.MultiSelect           = false;
            this.dgvClienti.ReadOnly              = true;
            this.dgvClienti.RowHeadersVisible     = false;
            this.dgvClienti.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClienti.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.dgvClienti.Location = new System.Drawing.Point(289, 38);
            this.dgvClienti.Name = "dgvClienti";
            this.dgvClienti.Size = new System.Drawing.Size(638, 486);
            this.dgvClienti.TabIndex = 13;
            this.dgvClienti.SelectionChanged += new System.EventHandler(this.dgvClienti_SelectionChanged);

            this.tabTranzactii.Controls.Add(this.grpDetalieTranzactie);
            this.tabTranzactii.Controls.Add(this.dgvTranzactii);
            this.tabTranzactii.Location = new System.Drawing.Point(4, 24);
            this.tabTranzactii.Name = "tabTranzactii";
            this.tabTranzactii.Padding = new System.Windows.Forms.Padding(3);
            this.tabTranzactii.Size = new System.Drawing.Size(936, 533);
            this.tabTranzactii.TabIndex = 3;
            this.tabTranzactii.Text = "Tranzactii";
            this.tabTranzactii.UseVisualStyleBackColor = true;

            this.grpDetalieTranzactie.Controls.Add(this.lblClientTranzactie);
            this.grpDetalieTranzactie.Controls.Add(this.cmbClientTranzactie);
            this.grpDetalieTranzactie.Controls.Add(this.lblProdusTranzactie);
            this.grpDetalieTranzactie.Controls.Add(this.cmbProdusTranzactie);
            this.grpDetalieTranzactie.Controls.Add(this.lblCantitateTranzactie);
            this.grpDetalieTranzactie.Controls.Add(this.nudCantitate);
            this.grpDetalieTranzactie.Controls.Add(this.lblTotalCalculat);
            this.grpDetalieTranzactie.Controls.Add(this.btnAdaugaTranzactie);
            this.grpDetalieTranzactie.Controls.Add(this.btnModificaTranzactie);
            this.grpDetalieTranzactie.Controls.Add(this.btnStergeTranzactie);
            this.grpDetalieTranzactie.Location = new System.Drawing.Point(6, 6);
            this.grpDetalieTranzactie.Name = "grpDetalieTranzactie";
            this.grpDetalieTranzactie.Size = new System.Drawing.Size(275, 521);
            this.grpDetalieTranzactie.TabIndex = 0;
            this.grpDetalieTranzactie.TabStop = false;
            this.grpDetalieTranzactie.Text = "Detalii tranzactie";

            this.lblClientTranzactie.AutoSize = true;
            this.lblClientTranzactie.Location = new System.Drawing.Point(6, 24);
            this.lblClientTranzactie.Name = "lblClientTranzactie";
            this.lblClientTranzactie.TabIndex = 0;
            this.lblClientTranzactie.Text = "Client:";

            this.cmbClientTranzactie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClientTranzactie.FormattingEnabled = true;
            this.cmbClientTranzactie.Location = new System.Drawing.Point(6, 44);
            this.cmbClientTranzactie.Name = "cmbClientTranzactie";
            this.cmbClientTranzactie.Size = new System.Drawing.Size(261, 23);
            this.cmbClientTranzactie.TabIndex = 1;

            this.lblProdusTranzactie.AutoSize = true;
            this.lblProdusTranzactie.Location = new System.Drawing.Point(6, 78);
            this.lblProdusTranzactie.Name = "lblProdusTranzactie";
            this.lblProdusTranzactie.TabIndex = 2;
            this.lblProdusTranzactie.Text = "Produs:";

            this.cmbProdusTranzactie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProdusTranzactie.FormattingEnabled = true;
            this.cmbProdusTranzactie.Location = new System.Drawing.Point(6, 98);
            this.cmbProdusTranzactie.Name = "cmbProdusTranzactie";
            this.cmbProdusTranzactie.Size = new System.Drawing.Size(261, 23);
            this.cmbProdusTranzactie.TabIndex = 3;
            this.cmbProdusTranzactie.SelectedIndexChanged += new System.EventHandler(this.cmbProdusTranzactie_SelectedIndexChanged);

            this.lblCantitateTranzactie.AutoSize = true;
            this.lblCantitateTranzactie.Location = new System.Drawing.Point(6, 132);
            this.lblCantitateTranzactie.Name = "lblCantitateTranzactie";
            this.lblCantitateTranzactie.TabIndex = 4;
            this.lblCantitateTranzactie.Text = "Cantitate:";

            this.nudCantitate.Location = new System.Drawing.Point(6, 152);
            this.nudCantitate.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCantitate.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.nudCantitate.Name = "nudCantitate";
            this.nudCantitate.Size = new System.Drawing.Size(261, 23);
            this.nudCantitate.TabIndex = 5;
            this.nudCantitate.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCantitate.ValueChanged += new System.EventHandler(this.nudCantitate_ValueChanged);

            this.lblTotalCalculat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalCalculat.Location = new System.Drawing.Point(6, 186);
            this.lblTotalCalculat.Name = "lblTotalCalculat";
            this.lblTotalCalculat.Size = new System.Drawing.Size(261, 20);
            this.lblTotalCalculat.TabIndex = 6;
            this.lblTotalCalculat.Text = "Total: -";

            this.btnAdaugaTranzactie.Location = new System.Drawing.Point(6, 216);
            this.btnAdaugaTranzactie.Name = "btnAdaugaTranzactie";
            this.btnAdaugaTranzactie.Size = new System.Drawing.Size(261, 30);
            this.btnAdaugaTranzactie.TabIndex = 7;
            this.btnAdaugaTranzactie.Text = "Adauga Tranzactie";
            this.btnAdaugaTranzactie.UseVisualStyleBackColor = true;
            this.btnAdaugaTranzactie.Click += new System.EventHandler(this.btnAdaugaTranzactie_Click);

            this.btnModificaTranzactie.Location = new System.Drawing.Point(6, 254);
            this.btnModificaTranzactie.Name = "btnModificaTranzactie";
            this.btnModificaTranzactie.Size = new System.Drawing.Size(261, 30);
            this.btnModificaTranzactie.TabIndex = 8;
            this.btnModificaTranzactie.Text = "Modifica Tranzactie";
            this.btnModificaTranzactie.UseVisualStyleBackColor = true;
            this.btnModificaTranzactie.Click += new System.EventHandler(this.btnModificaTranzactie_Click);

            this.btnStergeTranzactie.Location = new System.Drawing.Point(6, 292);
            this.btnStergeTranzactie.Name = "btnStergeTranzactie";
            this.btnStergeTranzactie.Size = new System.Drawing.Size(261, 30);
            this.btnStergeTranzactie.TabIndex = 9;
            this.btnStergeTranzactie.Text = "Sterge Tranzactie";
            this.btnStergeTranzactie.UseVisualStyleBackColor = true;
            this.btnStergeTranzactie.Click += new System.EventHandler(this.btnStergeTranzactie_Click);

            this.dgvTranzactii.AllowUserToAddRows    = false;
            this.dgvTranzactii.AllowUserToDeleteRows = false;
            this.dgvTranzactii.MultiSelect           = false;
            this.dgvTranzactii.ReadOnly              = true;
            this.dgvTranzactii.RowHeadersVisible     = false;
            this.dgvTranzactii.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTranzactii.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.dgvTranzactii.Location = new System.Drawing.Point(289, 6);
            this.dgvTranzactii.Name = "dgvTranzactii";
            this.dgvTranzactii.Size = new System.Drawing.Size(638, 518);
            this.dgvTranzactii.TabIndex = 1;
            this.dgvTranzactii.SelectionChanged += new System.EventHandler(this.dgvTranzactii_SelectionChanged);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 561);
            this.Controls.Add(this.tabMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(960, 600);
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestiune Vanzari";

            this.tabMain.ResumeLayout(false);
            this.tabCategorii.ResumeLayout(false);
            this.tabCategorii.PerformLayout();
            this.grpDetaliiCategorie.ResumeLayout(false);
            this.grpDetaliiCategorie.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategorii)).EndInit();
            this.tabProduse.ResumeLayout(false);
            this.tabProduse.PerformLayout();
            this.grpDetaliiProdus.ResumeLayout(false);
            this.grpDetaliiProdus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduse)).EndInit();
            this.tabClienti.ResumeLayout(false);
            this.tabClienti.PerformLayout();
            this.grpDetaliiClient.ResumeLayout(false);
            this.grpDetaliiClient.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClienti)).EndInit();
            this.tabTranzactii.ResumeLayout(false);
            this.grpDetalieTranzactie.ResumeLayout(false);
            this.grpDetalieTranzactie.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantitate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTranzactii)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabCategorii;
        private System.Windows.Forms.GroupBox grpDetaliiCategorie;
        private System.Windows.Forms.Label lblDenumireCategorie;
        private System.Windows.Forms.TextBox txtDenumireCategorie;
        private System.Windows.Forms.Label lblDescriere;
        private System.Windows.Forms.TextBox txtDescriereCategorie;
        private System.Windows.Forms.Button btnAdaugaCategorie;
        private System.Windows.Forms.Button btnModificaCategorie;
        private System.Windows.Forms.Button btnStergeCategorie;
        private System.Windows.Forms.Label lblCautareCategorie;
        private System.Windows.Forms.TextBox txtCautareCategorie;
        private System.Windows.Forms.DataGridView dgvCategorii;
        private System.Windows.Forms.TabPage tabProduse;
        private System.Windows.Forms.GroupBox grpDetaliiProdus;
        private System.Windows.Forms.Label lblDenumireProdus;
        private System.Windows.Forms.TextBox txtDenumireProdus;
        private System.Windows.Forms.Label lblPret;
        private System.Windows.Forms.TextBox txtPret;
        private System.Windows.Forms.Label lblStoc;
        private System.Windows.Forms.TextBox txtStoc;
        private System.Windows.Forms.Label lblCategorieProdus;
        private System.Windows.Forms.ComboBox cmbCategorieProdus;
        private System.Windows.Forms.Button btnAdaugaProdus;
        private System.Windows.Forms.Button btnModificaProdus;
        private System.Windows.Forms.Button btnStergeProdus;
        private System.Windows.Forms.Label lblCautareProdus;
        private System.Windows.Forms.TextBox txtCautareProdus;
        private System.Windows.Forms.DataGridView dgvProduse;
        private System.Windows.Forms.TabPage tabClienti;
        private System.Windows.Forms.GroupBox grpDetaliiClient;
        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.Label lblPrenume;
        private System.Windows.Forms.TextBox txtPrenume;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Button btnAdaugaClient;
        private System.Windows.Forms.Button btnModificaClient;
        private System.Windows.Forms.Button btnStergeClient;
        private System.Windows.Forms.Label lblCautareClient;
        private System.Windows.Forms.TextBox txtCautareClient;
        private System.Windows.Forms.DataGridView dgvClienti;
        private System.Windows.Forms.TabPage tabTranzactii;
        private System.Windows.Forms.GroupBox grpDetalieTranzactie;
        private System.Windows.Forms.Label lblClientTranzactie;
        private System.Windows.Forms.ComboBox cmbClientTranzactie;
        private System.Windows.Forms.Label lblProdusTranzactie;
        private System.Windows.Forms.ComboBox cmbProdusTranzactie;
        private System.Windows.Forms.Label lblCantitateTranzactie;
        private System.Windows.Forms.NumericUpDown nudCantitate;
        private System.Windows.Forms.Label lblTotalCalculat;
        private System.Windows.Forms.Button btnAdaugaTranzactie;
        private System.Windows.Forms.Button btnModificaTranzactie;
        private System.Windows.Forms.Button btnStergeTranzactie;
        private System.Windows.Forms.DataGridView dgvTranzactii;
    }
}
