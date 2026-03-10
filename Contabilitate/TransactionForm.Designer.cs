using System;

namespace Contabilitate
{
    partial class TransactionForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitlu = new System.Windows.Forms.Label();
            this.grpInformatiiTranzactie = new System.Windows.Forms.GroupBox();
            this.lblCodTranzactie = new System.Windows.Forms.Label();
            this.txtCodTranzactie = new System.Windows.Forms.TextBox();
            this.lblDataTranzactie = new System.Windows.Forms.Label();
            this.dtpDataTranzactie = new System.Windows.Forms.DateTimePicker();
            this.lblSuma = new System.Windows.Forms.Label();
            this.txtSuma = new System.Windows.Forms.TextBox();
            this.lblDescriere = new System.Windows.Forms.Label();
            this.txtDescriere = new System.Windows.Forms.TextBox();
            this.lblTipTranzactie = new System.Windows.Forms.Label();
            this.cmbTipTranzactie = new System.Windows.Forms.ComboBox();
            this.lblStatusTranzactie = new System.Windows.Forms.Label();
            this.cmbStatusTranzactie = new System.Windows.Forms.ComboBox();
            this.lblNumarDocument = new System.Windows.Forms.Label();
            this.txtNumarDocument = new System.Windows.Forms.TextBox();
            this.lblObservatii = new System.Windows.Forms.Label();
            this.txtObservatii = new System.Windows.Forms.TextBox();
            this.grpConturi = new System.Windows.Forms.GroupBox();
            this.lblContDebit = new System.Windows.Forms.Label();
            this.cmbContDebit = new System.Windows.Forms.ComboBox();
            this.lblContCredit = new System.Windows.Forms.Label();
            this.cmbContCredit = new System.Windows.Forms.ComboBox();
            this.grpInformatiiSistem = new System.Windows.Forms.GroupBox();
            this.lblDataCreare = new System.Windows.Forms.Label();
            this.txtDataCreare = new System.Windows.Forms.TextBox();
            this.lblDataModificare = new System.Windows.Forms.Label();
            this.txtDataModificare = new System.Windows.Forms.TextBox();
            this.lblUtilizator = new System.Windows.Forms.Label();
            this.txtUtilizator = new System.Windows.Forms.TextBox();
            this.btnSalveaza = new System.Windows.Forms.Button();
            this.btnAnuleaza = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fisierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salvareBinarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deschideBinarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salvareXMLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deschideXMLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salvareCsvToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deschideCsvToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.printToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.previewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editareToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.completareAutomataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tranzactiiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adaugaTranzactieToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.anuleazaTranzactieToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.conturiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adaugareContToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editareContToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.grpInformatiiTranzactie.SuspendLayout();
            this.grpConturi.SuspendLayout();
            this.grpInformatiiSistem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitlu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTitlu.Location = new System.Drawing.Point(20, 30);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.Size = new System.Drawing.Size(437, 37);
            this.lblTitlu.TabIndex = 0;
            this.lblTitlu.Text = "Inregistrare Tranzactie Contabila";
            // 
            // grpInformatiiTranzactie
            // 
            this.grpInformatiiTranzactie.BackColor = System.Drawing.Color.White;
            this.grpInformatiiTranzactie.Controls.Add(this.lblCodTranzactie);
            this.grpInformatiiTranzactie.Controls.Add(this.txtCodTranzactie);
            this.grpInformatiiTranzactie.Controls.Add(this.lblDataTranzactie);
            this.grpInformatiiTranzactie.Controls.Add(this.dtpDataTranzactie);
            this.grpInformatiiTranzactie.Controls.Add(this.lblSuma);
            this.grpInformatiiTranzactie.Controls.Add(this.txtSuma);
            this.grpInformatiiTranzactie.Controls.Add(this.lblDescriere);
            this.grpInformatiiTranzactie.Controls.Add(this.txtDescriere);
            this.grpInformatiiTranzactie.Controls.Add(this.lblTipTranzactie);
            this.grpInformatiiTranzactie.Controls.Add(this.cmbTipTranzactie);
            this.grpInformatiiTranzactie.Controls.Add(this.lblStatusTranzactie);
            this.grpInformatiiTranzactie.Controls.Add(this.cmbStatusTranzactie);
            this.grpInformatiiTranzactie.Controls.Add(this.lblNumarDocument);
            this.grpInformatiiTranzactie.Controls.Add(this.txtNumarDocument);
            this.grpInformatiiTranzactie.Controls.Add(this.lblObservatii);
            this.grpInformatiiTranzactie.Controls.Add(this.txtObservatii);
            this.grpInformatiiTranzactie.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInformatiiTranzactie.Location = new System.Drawing.Point(20, 70);
            this.grpInformatiiTranzactie.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpInformatiiTranzactie.Name = "grpInformatiiTranzactie";
            this.grpInformatiiTranzactie.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpInformatiiTranzactie.Size = new System.Drawing.Size(536, 342);
            this.grpInformatiiTranzactie.TabIndex = 1;
            this.grpInformatiiTranzactie.TabStop = false;
            this.grpInformatiiTranzactie.Text = "Informatii Tranzactie";
            // 
            // lblCodTranzactie
            // 
            this.lblCodTranzactie.AutoSize = true;
            this.lblCodTranzactie.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCodTranzactie.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblCodTranzactie.Location = new System.Drawing.Point(15, 23);
            this.lblCodTranzactie.Name = "lblCodTranzactie";
            this.lblCodTranzactie.Size = new System.Drawing.Size(116, 20);
            this.lblCodTranzactie.TabIndex = 0;
            this.lblCodTranzactie.Text = "Cod Tranzactie*:";
            this.toolTip1.SetToolTip(this.lblCodTranzactie, "Introduceti un cod unic pozitiv (ex. 1001)");
            // 
            // txtCodTranzactie
            // 
            this.txtCodTranzactie.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCodTranzactie.Location = new System.Drawing.Point(150, 20);
            this.txtCodTranzactie.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCodTranzactie.Name = "txtCodTranzactie";
            this.txtCodTranzactie.Size = new System.Drawing.Size(340, 27);
            this.txtCodTranzactie.TabIndex = 1;
            this.toolTip1.SetToolTip(this.txtCodTranzactie, "Cod unic pozitiv (ex. 1001)");
            this.txtCodTranzactie.Validating += new System.ComponentModel.CancelEventHandler(this.txtCodTranzactie_Validating);
            // 
            // lblDataTranzactie
            // 
            this.lblDataTranzactie.AutoSize = true;
            this.lblDataTranzactie.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDataTranzactie.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDataTranzactie.Location = new System.Drawing.Point(15, 48);
            this.lblDataTranzactie.Name = "lblDataTranzactie";
            this.lblDataTranzactie.Size = new System.Drawing.Size(125, 20);
            this.lblDataTranzactie.TabIndex = 2;
            this.lblDataTranzactie.Text = "Data Tranzactiei*:";
            this.toolTip1.SetToolTip(this.lblDataTranzactie, "Selectati data tranzactiei (intre 01/01/2000 si astazi)");
            // 
            // dtpDataTranzactie
            // 
            this.dtpDataTranzactie.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDataTranzactie.Location = new System.Drawing.Point(150, 48);
            this.dtpDataTranzactie.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpDataTranzactie.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
            this.dtpDataTranzactie.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            this.dtpDataTranzactie.Name = "dtpDataTranzactie";
            this.dtpDataTranzactie.Size = new System.Drawing.Size(340, 27);
            this.dtpDataTranzactie.TabIndex = 3;
            this.toolTip1.SetToolTip(this.dtpDataTranzactie, "Data intre 01/01/2000 si astazi");
            this.dtpDataTranzactie.Value = new System.DateTime(2026, 3, 10, 0, 0, 0, 0);
            this.dtpDataTranzactie.Validating += new System.ComponentModel.CancelEventHandler(this.dtpDataTranzactie_Validating);
            // 
            // lblSuma
            // 
            this.lblSuma.AutoSize = true;
            this.lblSuma.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSuma.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblSuma.Location = new System.Drawing.Point(15, 80);
            this.lblSuma.Name = "lblSuma";
            this.lblSuma.Size = new System.Drawing.Size(55, 20);
            this.lblSuma.TabIndex = 4;
            this.lblSuma.Text = "Suma*:";
            this.toolTip1.SetToolTip(this.lblSuma, "Introduceti suma tranzactiei (ex. 1234.56)");
            // 
            // txtSuma
            // 
            this.txtSuma.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSuma.Location = new System.Drawing.Point(150, 80);
            this.txtSuma.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSuma.Name = "txtSuma";
            this.txtSuma.Size = new System.Drawing.Size(340, 27);
            this.txtSuma.TabIndex = 5;
            this.toolTip1.SetToolTip(this.txtSuma, "Suma pozitiva (ex. 1234.56, max. 999999999.99)");
            this.txtSuma.Validating += new System.ComponentModel.CancelEventHandler(this.txtSuma_Validating);
            // 
            // lblDescriere
            // 
            this.lblDescriere.AutoSize = true;
            this.lblDescriere.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescriere.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDescriere.Location = new System.Drawing.Point(15, 112);
            this.lblDescriere.Name = "lblDescriere";
            this.lblDescriere.Size = new System.Drawing.Size(80, 20);
            this.lblDescriere.TabIndex = 6;
            this.lblDescriere.Text = "Descriere*:";
            this.toolTip1.SetToolTip(this.lblDescriere, "Descriere intre 5 si 500 caractere");
            // 
            // txtDescriere
            // 
            this.txtDescriere.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDescriere.Location = new System.Drawing.Point(150, 112);
            this.txtDescriere.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDescriere.Multiline = true;
            this.txtDescriere.Name = "txtDescriere";
            this.txtDescriere.Size = new System.Drawing.Size(340, 49);
            this.txtDescriere.TabIndex = 7;
            this.toolTip1.SetToolTip(this.txtDescriere, "Descriere intre 5 si 500 caractere");
            this.txtDescriere.Validating += new System.ComponentModel.CancelEventHandler(this.txtDescriere_Validating);
            // 
            // lblTipTranzactie
            // 
            this.lblTipTranzactie.AutoSize = true;
            this.lblTipTranzactie.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTipTranzactie.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTipTranzactie.Location = new System.Drawing.Point(15, 168);
            this.lblTipTranzactie.Name = "lblTipTranzactie";
            this.lblTipTranzactie.Size = new System.Drawing.Size(110, 20);
            this.lblTipTranzactie.TabIndex = 8;
            this.lblTipTranzactie.Text = "Tip Tranzactie*:";
            this.toolTip1.SetToolTip(this.lblTipTranzactie, "Selectati tipul tranzactiei");
            // 
            // cmbTipTranzactie
            // 
            this.cmbTipTranzactie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipTranzactie.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbTipTranzactie.Location = new System.Drawing.Point(150, 168);
            this.cmbTipTranzactie.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbTipTranzactie.Name = "cmbTipTranzactie";
            this.cmbTipTranzactie.Size = new System.Drawing.Size(340, 28);
            this.cmbTipTranzactie.TabIndex = 9;
            this.toolTip1.SetToolTip(this.cmbTipTranzactie, "Selectati tipul tranzactiei (ex. Transfer, Incasare)");
            this.cmbTipTranzactie.Validating += new System.ComponentModel.CancelEventHandler(this.cmbTipTranzactie_Validating);
            // 
            // lblStatusTranzactie
            // 
            this.lblStatusTranzactie.AutoSize = true;
            this.lblStatusTranzactie.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatusTranzactie.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblStatusTranzactie.Location = new System.Drawing.Point(15, 200);
            this.lblStatusTranzactie.Name = "lblStatusTranzactie";
            this.lblStatusTranzactie.Size = new System.Drawing.Size(129, 20);
            this.lblStatusTranzactie.TabIndex = 10;
            this.lblStatusTranzactie.Text = "Status Tranzactie*:";
            this.toolTip1.SetToolTip(this.lblStatusTranzactie, "Selectati statusul tranzactiei");
            // 
            // cmbStatusTranzactie
            // 
            this.cmbStatusTranzactie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusTranzactie.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbStatusTranzactie.Location = new System.Drawing.Point(150, 200);
            this.cmbStatusTranzactie.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbStatusTranzactie.Name = "cmbStatusTranzactie";
            this.cmbStatusTranzactie.Size = new System.Drawing.Size(340, 28);
            this.cmbStatusTranzactie.TabIndex = 11;
            this.toolTip1.SetToolTip(this.cmbStatusTranzactie, "Selectati statusul (ex. Inregistrata, Confirmata)");
            this.cmbStatusTranzactie.Validating += new System.ComponentModel.CancelEventHandler(this.cmbStatusTranzactie_Validating);
            // 
            // lblNumarDocument
            // 
            this.lblNumarDocument.AutoSize = true;
            this.lblNumarDocument.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNumarDocument.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblNumarDocument.Location = new System.Drawing.Point(14, 239);
            this.lblNumarDocument.Name = "lblNumarDocument";
            this.lblNumarDocument.Size = new System.Drawing.Size(130, 20);
            this.lblNumarDocument.TabIndex = 12;
            this.lblNumarDocument.Text = "Numar Document:";
            this.toolTip1.SetToolTip(this.lblNumarDocument, "Optional: Introduceti numarul documentului (ex. FACT-001)");
            // 
            // txtNumarDocument
            // 
            this.txtNumarDocument.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNumarDocument.Location = new System.Drawing.Point(150, 239);
            this.txtNumarDocument.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNumarDocument.Name = "txtNumarDocument";
            this.txtNumarDocument.Size = new System.Drawing.Size(340, 27);
            this.txtNumarDocument.TabIndex = 13;
            this.toolTip1.SetToolTip(this.txtNumarDocument, "Optional: Numar document (ex. FACT-001)");
            this.txtNumarDocument.Validating += new System.ComponentModel.CancelEventHandler(this.txtNumarDocument_Validating);
            // 
            // lblObservatii
            // 
            this.lblObservatii.AutoSize = true;
            this.lblObservatii.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblObservatii.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblObservatii.Location = new System.Drawing.Point(15, 283);
            this.lblObservatii.Name = "lblObservatii";
            this.lblObservatii.Size = new System.Drawing.Size(79, 20);
            this.lblObservatii.TabIndex = 14;
            this.lblObservatii.Text = "Observatii:";
            this.toolTip1.SetToolTip(this.lblObservatii, "Optional: Adaugati observatii suplimentare");
            // 
            // txtObservatii
            // 
            this.txtObservatii.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtObservatii.Location = new System.Drawing.Point(150, 280);
            this.txtObservatii.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtObservatii.Multiline = true;
            this.txtObservatii.Name = "txtObservatii";
            this.txtObservatii.Size = new System.Drawing.Size(340, 49);
            this.txtObservatii.TabIndex = 15;
            this.toolTip1.SetToolTip(this.txtObservatii, "Optional: Observatii suplimentare");
            this.txtObservatii.Validating += new System.ComponentModel.CancelEventHandler(this.txtObservatii_Validating);
            // 
            // grpConturi
            // 
            this.grpConturi.BackColor = System.Drawing.Color.White;
            this.grpConturi.Controls.Add(this.lblContDebit);
            this.grpConturi.Controls.Add(this.cmbContDebit);
            this.grpConturi.Controls.Add(this.lblContCredit);
            this.grpConturi.Controls.Add(this.cmbContCredit);
            this.grpConturi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpConturi.Location = new System.Drawing.Point(20, 415);
            this.grpConturi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpConturi.Name = "grpConturi";
            this.grpConturi.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpConturi.Size = new System.Drawing.Size(680, 80);
            this.grpConturi.TabIndex = 2;
            this.grpConturi.TabStop = false;
            this.grpConturi.Text = "Conturi";
            // 
            // lblContDebit
            // 
            this.lblContDebit.AutoSize = true;
            this.lblContDebit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblContDebit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblContDebit.Location = new System.Drawing.Point(15, 24);
            this.lblContDebit.Name = "lblContDebit";
            this.lblContDebit.Size = new System.Drawing.Size(90, 20);
            this.lblContDebit.TabIndex = 16;
            this.lblContDebit.Text = "Cont Debit*:";
            this.toolTip1.SetToolTip(this.lblContDebit, "Selectati contul de debit (obligatoriu pentru Transfer/Incasare)");
            // 
            // cmbContDebit
            // 
            this.cmbContDebit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbContDebit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbContDebit.FormattingEnabled = true;
            this.cmbContDebit.Location = new System.Drawing.Point(150, 22);
            this.cmbContDebit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbContDebit.Name = "cmbContDebit";
            this.cmbContDebit.Size = new System.Drawing.Size(524, 28);
            this.cmbContDebit.TabIndex = 17;
            this.toolTip1.SetToolTip(this.cmbContDebit, "Cont debit (obligatoriu pentru Transfer/Incasare)");
            this.cmbContDebit.Validating += new System.ComponentModel.CancelEventHandler(this.cmbContDebit_Validating);
            // 
            // lblContCredit
            // 
            this.lblContCredit.AutoSize = true;
            this.lblContCredit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblContCredit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblContCredit.Location = new System.Drawing.Point(15, 51);
            this.lblContCredit.Name = "lblContCredit";
            this.lblContCredit.Size = new System.Drawing.Size(93, 20);
            this.lblContCredit.TabIndex = 18;
            this.lblContCredit.Text = "Cont Credit*:";
            this.toolTip1.SetToolTip(this.lblContCredit, "Selectati contul de credit (obligatoriu pentru Transfer/Plata)");
            // 
            // cmbContCredit
            // 
            this.cmbContCredit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbContCredit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbContCredit.FormattingEnabled = true;
            this.cmbContCredit.Location = new System.Drawing.Point(150, 48);
            this.cmbContCredit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbContCredit.Name = "cmbContCredit";
            this.cmbContCredit.Size = new System.Drawing.Size(524, 28);
            this.cmbContCredit.TabIndex = 19;
            this.toolTip1.SetToolTip(this.cmbContCredit, "Cont credit (obligatoriu pentru Transfer/Plata)");
            this.cmbContCredit.Validating += new System.ComponentModel.CancelEventHandler(this.cmbContCredit_Validating);
            // 
            // grpInformatiiSistem
            // 
            this.grpInformatiiSistem.BackColor = System.Drawing.Color.White;
            this.grpInformatiiSistem.Controls.Add(this.lblDataCreare);
            this.grpInformatiiSistem.Controls.Add(this.txtDataCreare);
            this.grpInformatiiSistem.Controls.Add(this.lblDataModificare);
            this.grpInformatiiSistem.Controls.Add(this.txtDataModificare);
            this.grpInformatiiSistem.Controls.Add(this.lblUtilizator);
            this.grpInformatiiSistem.Controls.Add(this.txtUtilizator);
            this.grpInformatiiSistem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpInformatiiSistem.Location = new System.Drawing.Point(20, 500);
            this.grpInformatiiSistem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpInformatiiSistem.Name = "grpInformatiiSistem";
            this.grpInformatiiSistem.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpInformatiiSistem.Size = new System.Drawing.Size(680, 128);
            this.grpInformatiiSistem.TabIndex = 3;
            this.grpInformatiiSistem.TabStop = false;
            this.grpInformatiiSistem.Text = "Informatii Sistem";
            // 
            // lblDataCreare
            // 
            this.lblDataCreare.AutoSize = true;
            this.lblDataCreare.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDataCreare.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDataCreare.Location = new System.Drawing.Point(15, 23);
            this.lblDataCreare.Name = "lblDataCreare";
            this.lblDataCreare.Size = new System.Drawing.Size(91, 20);
            this.lblDataCreare.TabIndex = 20;
            this.lblDataCreare.Text = "Data Creare:";
            this.toolTip1.SetToolTip(this.lblDataCreare, "Data si ora crearii tranzactiei");
            // 
            // txtDataCreare
            // 
            this.txtDataCreare.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtDataCreare.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDataCreare.Location = new System.Drawing.Point(150, 23);
            this.txtDataCreare.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDataCreare.Name = "txtDataCreare";
            this.txtDataCreare.ReadOnly = true;
            this.txtDataCreare.Size = new System.Drawing.Size(524, 27);
            this.txtDataCreare.TabIndex = 21;
            this.toolTip1.SetToolTip(this.txtDataCreare, "Data si ora crearii (generata automat)");
            // 
            // lblDataModificare
            // 
            this.lblDataModificare.AutoSize = true;
            this.lblDataModificare.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDataModificare.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDataModificare.Location = new System.Drawing.Point(15, 57);
            this.lblDataModificare.Name = "lblDataModificare";
            this.lblDataModificare.Size = new System.Drawing.Size(168, 20);
            this.lblDataModificare.TabIndex = 22;
            this.lblDataModificare.Text = "Data Ultimei Modificari:";
            this.toolTip1.SetToolTip(this.lblDataModificare, "Data si ora ultimei modificari");
            // 
            // txtDataModificare
            // 
            this.txtDataModificare.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtDataModificare.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDataModificare.Location = new System.Drawing.Point(189, 54);
            this.txtDataModificare.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDataModificare.Name = "txtDataModificare";
            this.txtDataModificare.ReadOnly = true;
            this.txtDataModificare.Size = new System.Drawing.Size(485, 27);
            this.txtDataModificare.TabIndex = 23;
            this.toolTip1.SetToolTip(this.txtDataModificare, "Data si ora ultimei modificari (generata automat)");
            // 
            // lblUtilizator
            // 
            this.lblUtilizator.AutoSize = true;
            this.lblUtilizator.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUtilizator.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblUtilizator.Location = new System.Drawing.Point(15, 97);
            this.lblUtilizator.Name = "lblUtilizator";
            this.lblUtilizator.Size = new System.Drawing.Size(120, 20);
            this.lblUtilizator.TabIndex = 24;
            this.lblUtilizator.Text = "Utilizator Creare:";
            this.toolTip1.SetToolTip(this.lblUtilizator, "Utilizatorul care a creat tranzactia");
            // 
            // txtUtilizator
            // 
            this.txtUtilizator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtUtilizator.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtUtilizator.Location = new System.Drawing.Point(150, 97);
            this.txtUtilizator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUtilizator.Name = "txtUtilizator";
            this.txtUtilizator.ReadOnly = true;
            this.txtUtilizator.Size = new System.Drawing.Size(524, 27);
            this.txtUtilizator.TabIndex = 25;
            this.toolTip1.SetToolTip(this.txtUtilizator, "Utilizator (generat automat)");
            // 
            // btnSalveaza
            // 
            this.btnSalveaza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(188)))), ((int)(((byte)(156)))));
            this.btnSalveaza.Enabled = false;
            this.btnSalveaza.FlatAppearance.BorderSize = 0;
            this.btnSalveaza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalveaza.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSalveaza.ForeColor = System.Drawing.Color.White;
            this.btnSalveaza.Location = new System.Drawing.Point(20, 635);
            this.btnSalveaza.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Size = new System.Drawing.Size(113, 38);
            this.btnSalveaza.TabIndex = 26;
            this.btnSalveaza.Text = "Salveaza";
            this.btnSalveaza.UseVisualStyleBackColor = false;
            this.btnSalveaza.Click += new System.EventHandler(this.btnSalveaza_Click);
            // 
            // btnAnuleaza
            // 
            this.btnAnuleaza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnAnuleaza.FlatAppearance.BorderSize = 0;
            this.btnAnuleaza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnuleaza.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAnuleaza.ForeColor = System.Drawing.Color.White;
            this.btnAnuleaza.Location = new System.Drawing.Point(567, 635);
            this.btnAnuleaza.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAnuleaza.Name = "btnAnuleaza";
            this.btnAnuleaza.Size = new System.Drawing.Size(113, 38);
            this.btnAnuleaza.TabIndex = 27;
            this.btnAnuleaza.Text = "Anuleaza";
            this.btnAnuleaza.UseVisualStyleBackColor = false;
            this.btnAnuleaza.Click += new System.EventHandler(this.btnAnuleaza_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fisierToolStripMenuItem,
            this.editareToolStripMenuItem,
            this.tranzactiiToolStripMenuItem,
            this.conturiToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(720, 28);
            this.menuStrip1.TabIndex = 28;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // fisierToolStripMenuItem
            // 
            this.fisierToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salvareBinarToolStripMenuItem,
            this.deschideBinarToolStripMenuItem,
            this.salvareXMLToolStripMenuItem,
            this.deschideXMLToolStripMenuItem,
            this.salvareCsvToolStripMenuItem,
            this.deschideCsvToolStripMenuItem,
            this.printToolStripMenuItem,
            this.previewToolStripMenuItem});
            this.fisierToolStripMenuItem.Name = "fisierToolStripMenuItem";
            this.fisierToolStripMenuItem.Size = new System.Drawing.Size(57, 24);
            this.fisierToolStripMenuItem.Text = "Fisier";
            // 
            // salvareBinarToolStripMenuItem
            // 
            this.salvareBinarToolStripMenuItem.Name = "salvareBinarToolStripMenuItem";
            this.salvareBinarToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.salvareBinarToolStripMenuItem.Text = "Salvare Binar";
            this.salvareBinarToolStripMenuItem.Click += new System.EventHandler(this.salvareBinarToolStripMenuItem_Click);
            // 
            // deschideBinarToolStripMenuItem
            // 
            this.deschideBinarToolStripMenuItem.Name = "deschideBinarToolStripMenuItem";
            this.deschideBinarToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.deschideBinarToolStripMenuItem.Text = "Deschide Binar";
            this.deschideBinarToolStripMenuItem.Click += new System.EventHandler(this.deschideBinarToolStripMenuItem_Click);
            // 
            // salvareXMLToolStripMenuItem
            // 
            this.salvareXMLToolStripMenuItem.Name = "salvareXMLToolStripMenuItem";
            this.salvareXMLToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.salvareXMLToolStripMenuItem.Text = "Salvare XML";
            this.salvareXMLToolStripMenuItem.Click += new System.EventHandler(this.salvareXMLToolStripMenuItem_Click);
            // 
            // deschideXMLToolStripMenuItem
            // 
            this.deschideXMLToolStripMenuItem.Name = "deschideXMLToolStripMenuItem";
            this.deschideXMLToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.deschideXMLToolStripMenuItem.Text = "Deschide XML";
            this.deschideXMLToolStripMenuItem.Click += new System.EventHandler(this.deschideXMLToolStripMenuItem_Click);
            // 
            // salvareCsvToolStripMenuItem
            // 
            this.salvareCsvToolStripMenuItem.Name = "salvareCsvToolStripMenuItem";
            this.salvareCsvToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.salvareCsvToolStripMenuItem.Text = "Salvare CSV";
            this.salvareCsvToolStripMenuItem.Click += new System.EventHandler(this.salvareCsvToolStripMenuItem_Click);
            // 
            // deschideCsvToolStripMenuItem
            // 
            this.deschideCsvToolStripMenuItem.Name = "deschideCsvToolStripMenuItem";
            this.deschideCsvToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.deschideCsvToolStripMenuItem.Text = "Deschide CSV";
            this.deschideCsvToolStripMenuItem.Click += new System.EventHandler(this.deschideCsvToolStripMenuItem_Click);
            // 
            // printToolStripMenuItem
            // 
            this.printToolStripMenuItem.Name = "printToolStripMenuItem";
            this.printToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.printToolStripMenuItem.Text = "Print";
            this.printToolStripMenuItem.Click += new System.EventHandler(this.printToolStripMenuItem_Click);
            // 
            // previewToolStripMenuItem
            // 
            this.previewToolStripMenuItem.Name = "previewToolStripMenuItem";
            this.previewToolStripMenuItem.Size = new System.Drawing.Size(191, 26);
            this.previewToolStripMenuItem.Text = "Preview";
            this.previewToolStripMenuItem.Click += new System.EventHandler(this.previewToolStripMenuItem_Click);
            // 
            // editareToolStripMenuItem
            // 
            this.editareToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.completareAutomataToolStripMenuItem});
            this.editareToolStripMenuItem.Name = "editareToolStripMenuItem";
            this.editareToolStripMenuItem.Size = new System.Drawing.Size(70, 24);
            this.editareToolStripMenuItem.Text = "Editare";
            // 
            // completareAutomataToolStripMenuItem
            // 
            this.completareAutomataToolStripMenuItem.Name = "completareAutomataToolStripMenuItem";
            this.completareAutomataToolStripMenuItem.Size = new System.Drawing.Size(240, 26);
            this.completareAutomataToolStripMenuItem.Text = "Completare Automata";
            this.completareAutomataToolStripMenuItem.Click += new System.EventHandler(this.completareAutomataToolStripMenuItem_Click);
            // 
            // tranzactiiToolStripMenuItem
            // 
            this.tranzactiiToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adaugaTranzactieToolStripMenuItem,
            this.anuleazaTranzactieToolStripMenuItem});
            this.tranzactiiToolStripMenuItem.Name = "tranzactiiToolStripMenuItem";
            this.tranzactiiToolStripMenuItem.Size = new System.Drawing.Size(86, 24);
            this.tranzactiiToolStripMenuItem.Text = "Tranzactii";
            // 
            // adaugaTranzactieToolStripMenuItem
            // 
            this.adaugaTranzactieToolStripMenuItem.Name = "adaugaTranzactieToolStripMenuItem";
            this.adaugaTranzactieToolStripMenuItem.Size = new System.Drawing.Size(215, 26);
            this.adaugaTranzactieToolStripMenuItem.Text = "Adauga Tranzactie";
            this.adaugaTranzactieToolStripMenuItem.Click += new System.EventHandler(this.adaugaToolStripMenuItem_Click);
            // 
            // anuleazaTranzactieToolStripMenuItem
            // 
            this.anuleazaTranzactieToolStripMenuItem.Name = "anuleazaTranzactieToolStripMenuItem";
            this.anuleazaTranzactieToolStripMenuItem.Size = new System.Drawing.Size(215, 26);
            this.anuleazaTranzactieToolStripMenuItem.Text = "Anuleaza";
            this.anuleazaTranzactieToolStripMenuItem.Click += new System.EventHandler(this.anuleazaTranzactieToolStripMenuItem_Click);
            // 
            // conturiToolStripMenuItem
            // 
            this.conturiToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adaugareContToolStripMenuItem,
            this.editareContToolStripMenuItem});
            this.conturiToolStripMenuItem.Name = "conturiToolStripMenuItem";
            this.conturiToolStripMenuItem.Size = new System.Drawing.Size(71, 24);
            this.conturiToolStripMenuItem.Text = "Conturi";
            // 
            // adaugareContToolStripMenuItem
            // 
            this.adaugareContToolStripMenuItem.Name = "adaugareContToolStripMenuItem";
            this.adaugareContToolStripMenuItem.Size = new System.Drawing.Size(192, 26);
            this.adaugareContToolStripMenuItem.Text = "Adaugare Cont";
            this.adaugareContToolStripMenuItem.Click += new System.EventHandler(this.adaugaContToolStripMenuItem_Click);
            // 
            // editareContToolStripMenuItem
            // 
            this.editareContToolStripMenuItem.Name = "editareContToolStripMenuItem";
            this.editareContToolStripMenuItem.Size = new System.Drawing.Size(192, 26);
            this.editareContToolStripMenuItem.Text = "Editare Cont";
            this.editareContToolStripMenuItem.Click += new System.EventHandler(this.editareContToolStripMenuItem_Click_1);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // TransactionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(720, 720);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.lblTitlu);
            this.Controls.Add(this.grpInformatiiTranzactie);
            this.Controls.Add(this.grpConturi);
            this.Controls.Add(this.grpInformatiiSistem);
            this.Controls.Add(this.btnSalveaza);
            this.Controls.Add(this.btnAnuleaza);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "TransactionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inregistrare Tranzactie Contabila";
            this.Load += new System.EventHandler(this.TransactionForm_Load);
            this.grpInformatiiTranzactie.ResumeLayout(false);
            this.grpInformatiiTranzactie.PerformLayout();
            this.grpConturi.ResumeLayout(false);
            this.grpConturi.PerformLayout();
            this.grpInformatiiSistem.ResumeLayout(false);
            this.grpInformatiiSistem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fisierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salvareBinarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deschideBinarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salvareXMLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deschideXMLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salvareCsvToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deschideCsvToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem printToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem previewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editareToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem completareAutomataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tranzactiiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adaugaTranzactieToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem anuleazaTranzactieToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem conturiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adaugareContToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editareContToolStripMenuItem;

        #region Fields
        private System.Windows.Forms.Label lblTitlu;
        private System.Windows.Forms.GroupBox grpInformatiiTranzactie;
        private System.Windows.Forms.GroupBox grpConturi;
        private System.Windows.Forms.GroupBox grpInformatiiSistem;
        private System.Windows.Forms.Label lblCodTranzactie;
        private System.Windows.Forms.TextBox txtCodTranzactie;
        private System.Windows.Forms.Label lblDataTranzactie;
        private System.Windows.Forms.DateTimePicker dtpDataTranzactie;
        private System.Windows.Forms.Label lblSuma;
        private System.Windows.Forms.TextBox txtSuma;
        private System.Windows.Forms.Label lblDescriere;
        private System.Windows.Forms.TextBox txtDescriere;
        private System.Windows.Forms.Label lblTipTranzactie;
        private System.Windows.Forms.ComboBox cmbTipTranzactie;
        private System.Windows.Forms.Label lblStatusTranzactie;
        private System.Windows.Forms.ComboBox cmbStatusTranzactie;
        private System.Windows.Forms.Label lblNumarDocument;
        private System.Windows.Forms.TextBox txtNumarDocument;
        private System.Windows.Forms.Label lblObservatii;
        private System.Windows.Forms.TextBox txtObservatii;
        private System.Windows.Forms.Label lblContDebit;
        private System.Windows.Forms.ComboBox cmbContDebit;
        private System.Windows.Forms.Label lblContCredit;
        private System.Windows.Forms.ComboBox cmbContCredit;
        private System.Windows.Forms.Button btnSalveaza;
        private System.Windows.Forms.Button btnAnuleaza;
        private System.Windows.Forms.Label lblDataCreare;
        private System.Windows.Forms.TextBox txtDataCreare;
        private System.Windows.Forms.Label lblDataModificare;
        private System.Windows.Forms.TextBox txtDataModificare;
        private System.Windows.Forms.Label lblUtilizator;
        private System.Windows.Forms.TextBox txtUtilizator;
        private System.Windows.Forms.ToolTip toolTip1;
        #endregion

        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
    }
}