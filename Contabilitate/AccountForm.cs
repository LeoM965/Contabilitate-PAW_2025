using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Globalization;
using System.Linq;

namespace Contabilitate
{
    public partial class AccountForm : Form
    {
        private readonly IAccountingService _accountingService;
        private Cont currentAccount;
        private bool isEditMode;
        public Cont SavedAccount;
        private ContextMenuStrip textBoxContextMenu;

        public AccountForm(IAccountingService accountingService, Cont account)
        {
            InitializeComponent();
            _accountingService = accountingService;
            this.currentAccount = account;
            this.isEditMode = account != null;
            InitializeContextMenu();
            SetContextMenuForTextBoxes();
            InitializeDragDrop();
            InitializeListView();
            InitializeForm();
            PopulateListView();

            listViewConturi.SelectedIndexChanged += ListViewConturi_SelectedIndexChanged;
            if (account != null) accountBalanceControl1.SetAccount(account);
        }

        private void ListViewConturi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewConturi.SelectedItems.Count > 0)
            {
                Cont selected = listViewConturi.SelectedItems[0].Tag as Cont;
                accountBalanceControl1.SetAccount(selected);
            }
        }

        private void InitializeListView()
        {
            listViewConturi.View = View.Details;
            listViewConturi.Columns.Add("Cod", 100);
            listViewConturi.Columns.Add("Denumire", 150);
            listViewConturi.Columns.Add("Sold Initial", 100);
            listViewConturi.Columns.Add("Tip", 100);
            listViewConturi.FullRowSelect = true;
            listViewConturi.MouseDown += listViewConturi_MouseDown;
        }

        private void PopulateListView()
        {
            listViewConturi.Items.Clear();
            List<Cont> conturi = _accountingService.GetAccounts();
            foreach (Cont cont in conturi)
            {
                ListViewItem item = new ListViewItem(cont.CodCont.ToString());
                item.SubItems.Add(cont.DenumireCont);
                item.SubItems.Add(cont.SoldInitial.ToString("F2"));
                item.SubItems.Add(cont.TipCont.ToString());
                item.Tag = cont; 
                listViewConturi.Items.Add(item);
            }
        }

        private void listViewConturi_MouseDown(object sender, MouseEventArgs e)
        {
            ListViewItem item = listViewConturi.GetItemAt(e.X, e.Y);
            if (item != null && e.Button == MouseButtons.Left)
            {
                Cont cont = item.Tag as Cont;
                if (cont != null)
                {
                    DoDragDrop(item, DragDropEffects.Copy | DragDropEffects.Move);
                }
            }
        }

        private void InitializeDragDrop()
        {
            txtCod.AllowDrop = true;
            txtDenumire.AllowDrop = true;
            txtSoldInitial.AllowDrop = true;
            cmbTipCont.AllowDrop = true;

            txtCod.DragEnter += Control_DragEnter;
            txtCod.DragDrop += Control_DragDrop;
            txtDenumire.DragEnter += Control_DragEnter;
            txtDenumire.DragDrop += Control_DragDrop;
            txtSoldInitial.DragEnter += Control_DragEnter;
            txtSoldInitial.DragDrop += Control_DragDrop;
            cmbTipCont.DragEnter += Control_DragEnter;
            cmbTipCont.DragDrop += Control_DragDrop;
        }

        private void Control_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.None;
            Control target = sender as Control;
            if (target == null)
            {
                return;
            }

            if (e.Data.GetDataPresent(typeof(ListViewItem)))
            {
                ListViewItem item = (ListViewItem)e.Data.GetData(typeof(ListViewItem));
                Cont cont = item.Tag as Cont;
                if (cont != null)
                {
                    if ((e.KeyState & 8) == 8 && (e.AllowedEffect & DragDropEffects.Copy) == DragDropEffects.Copy)
                    {
                        e.Effect = DragDropEffects.Copy;
                    }
                    else if ((e.AllowedEffect & DragDropEffects.Move) == DragDropEffects.Move)
                    {
                        e.Effect = DragDropEffects.Move;
                    }
                }
            }
            else if (e.Data.GetDataPresent(DataFormats.Text))
            {
                string text = (string)e.Data.GetData(DataFormats.Text);
                string[] parts = text.Split(',');
                if (parts.Length >= 4)
                {
                    int cod;
                    decimal sold;
                    if (int.TryParse(parts[0], out cod) && decimal.TryParse(parts[2], NumberStyles.Any, CultureInfo.InvariantCulture, out sold))
                    {
                        if ((e.KeyState & 8) == 8 && (e.AllowedEffect & DragDropEffects.Copy) == DragDropEffects.Copy)
                        {
                            e.Effect = DragDropEffects.Copy;
                        }
                        else if ((e.AllowedEffect & DragDropEffects.Move) == DragDropEffects.Move)
                        {
                            e.Effect = DragDropEffects.Move;
                        }
                    }
                }
            }
        }

        private void Control_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(ListViewItem)))
            {
                ListViewItem item = (ListViewItem)e.Data.GetData(typeof(ListViewItem));
                Cont cont = item.Tag as Cont;
                if (cont == null)
                {
                    return;
                }

                txtCod.Text = cont.CodCont.ToString();
                txtCod.Enabled = false;
                txtDenumire.Text = cont.DenumireCont;
                txtSoldInitial.Text = cont.SoldInitial.ToString(CultureInfo.InvariantCulture);
                cmbTipCont.SelectedItem = cont.TipCont;
                isEditMode = true;
                this.Text = "Editare Cont";
                currentAccount = cont;
            }
            else if (e.Data.GetDataPresent(DataFormats.Text))
            {
                string text = (string)e.Data.GetData(DataFormats.Text);
                string[] parts = text.Split(',');
                if (parts.Length >= 4)
                {
                    int cod;
                    decimal sold;
                    if (int.TryParse(parts[0], out cod) && decimal.TryParse(parts[2], NumberStyles.Any, CultureInfo.InvariantCulture, out sold))
                    {
                        txtCod.Text = cod.ToString();
                        txtCod.Enabled = false;
                        txtDenumire.Text = parts[1];
                        txtSoldInitial.Text = sold.ToString(CultureInfo.InvariantCulture);
                        TipCont tip;
                        if (Enum.TryParse(parts[3], out tip))
                        {
                            cmbTipCont.SelectedItem = tip;
                        }
                        isEditMode = true;
                        this.Text = "Editare Cont";
                        currentAccount = new Cont(cod, parts[1], sold, tip);
                    }
                    else
                    {
                        MessageBox.Show("Invalid text format. Expected: cod,denumire,sold,tip", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Invalid text format. Expected: cod,denumire,sold,tip", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void InitializeContextMenu()
        {
            textBoxContextMenu = new ContextMenuStrip();
            ToolStripMenuItem copyItem = new ToolStripMenuItem("Copy");
            ToolStripMenuItem pasteItem = new ToolStripMenuItem("Paste");
            ToolStripMenuItem clearItem = new ToolStripMenuItem("Clear");
            ToolStripMenuItem generateItem = new ToolStripMenuItem("Generate Values");
            ToolStripMenuItem dragSimulateItem = new ToolStripMenuItem("Simulate Drag Account");

            copyItem.Click += ContextMenu_Copy_Click;
            pasteItem.Click += ContextMenu_Paste_Click;
            clearItem.Click += ContextMenu_Clear_Click;
            generateItem.Click += ContextMenu_Generate_Click;
            dragSimulateItem.Click += ContextMenu_DragSimulate_Click;

            textBoxContextMenu.Items.AddRange(new ToolStripItem[] { copyItem, pasteItem, clearItem, generateItem, dragSimulateItem });
        }

        private void SetContextMenuForTextBoxes()
        {
            Control[] controls = new Control[] { txtCod, txtDenumire, txtSoldInitial };
            for (int i = 0; i < controls.Length; i++)
            {
                if (controls[i] != null)
                {
                    controls[i].ContextMenuStrip = textBoxContextMenu;
                    textBoxContextMenu.Opening += (s, args) =>
                    {
                        if (isEditMode && controls[i] == txtCod)
                        {
                            textBoxContextMenu.Items[0].Enabled = false;
                            textBoxContextMenu.Items[1].Enabled = false;
                        }
                        else
                        {
                            textBoxContextMenu.Items[0].Enabled = true;
                            textBoxContextMenu.Items[1].Enabled = true;
                        }
                    };
                }
            }
        }

        private void ContextMenu_Copy_Click(object sender, EventArgs e)
        {
            if (ActiveControl is TextBox activeTextBox && activeTextBox.SelectionLength > 0)
            {
                Clipboard.SetText(activeTextBox.SelectedText);
            }
        }

        private void ContextMenu_Paste_Click(object sender, EventArgs e)
        {
            if (ActiveControl is TextBox activeTextBox && Clipboard.ContainsText())
            {
                activeTextBox.SelectedText = Clipboard.GetText();
            }
        }

        private void ContextMenu_Clear_Click(object sender, EventArgs e)
        {
            if (ActiveControl is TextBox activeTextBox)
            {
                activeTextBox.Text = "";
            }
        }

        private void ContextMenu_Generate_Click(object sender, EventArgs e)
        {
            GenerateValues();
        }

        private void ContextMenu_DragSimulate_Click(object sender, EventArgs e)
        {
            Cont sampleCont = new Cont(GetNextAccountCode(), "Cont Simulat", 1500.00m, TipCont.Activ);
            ListViewItem item = new ListViewItem(sampleCont.CodCont.ToString());
            item.Tag = sampleCont;
            DoDragDrop(item, DragDropEffects.Copy | DragDropEffects.Move);
        }

        private void GenerateValues()
        {
            Random rand = new Random();
            txtDenumire.Text = "Cont Nou " + DateTime.Now.ToString("yyyyMMddHHmmss");
            txtSoldInitial.Text = rand.Next(100, 5000).ToString("F2", CultureInfo.InvariantCulture);
            Array values = Enum.GetValues(typeof(TipCont));
            cmbTipCont.SelectedItem = values.GetValue(rand.Next(values.Length));
        }

        private void InitializeForm()
        {
            PopulateComboBox(cmbTipCont, Enum.GetValues(typeof(TipCont)));

            if (isEditMode && currentAccount != null)
            {
                txtCod.Text = currentAccount.CodCont.ToString();
                txtCod.Enabled = false;
                txtDenumire.Text = currentAccount.DenumireCont;
                txtSoldInitial.Text = currentAccount.SoldInitial.ToString(CultureInfo.InvariantCulture);
                cmbTipCont.SelectedItem = currentAccount.TipCont;
                this.Text = "Editare Cont";
            }
            else
            {
                txtCod.Text = GetNextAccountCode().ToString();
                txtCod.Enabled = true;
                this.Text = "Adăugare Cont";
            }
        }

        private int GetNextAccountCode()
        {
            List<Cont> conturi = _accountingService.GetAccounts();
            if (!conturi.Any()) return 1001;
            return conturi.Max(c => c.CodCont) + 1;
        }

        private void PopulateComboBox(ComboBox comboBox, Array items)
        {
            comboBox.Items.Clear();
            for (int i = 0; i < items.Length; i++)
            {
                comboBox.Items.Add(items.GetValue(i));
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            int cod = int.Parse(txtCod.Text);
            string denumire = txtDenumire.Text.Trim();
            decimal sold = decimal.Parse(txtSoldInitial.Text, NumberStyles.Any, CultureInfo.InvariantCulture);
            TipCont tip = (TipCont)cmbTipCont.SelectedItem;

            SavedAccount = new Cont(cod, denumire, sold, tip);

            if (isEditMode)
            {
                _accountingService.UpdateAccount(SavedAccount);
            }
            else
            {
                if (_accountingService.GetAccounts().Any(c => c.CodCont == cod))
                {
                    MessageBox.Show($"Contul cu codul {cod} exista deja.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                _accountingService.AddAccount(SavedAccount);
            }

            PopulateListView();
            txtCod.Text = GetNextAccountCode().ToString();
            txtCod.Enabled = true;
            txtDenumire.Text = "";
            txtSoldInitial.Text = "";
            cmbTipCont.SelectedIndex = -1;
            isEditMode = false;
            this.Text = "Adăugare Cont";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateForm()
        {
            errorProvider.Clear();
            bool isValid = true;

            int cod;
            if (!int.TryParse(txtCod.Text, out cod) || cod <= 0)
            {
                errorProvider.SetError(txtCod, "Codul contului trebuie să fie un număr pozitiv.");
                isValid = false;
            }
            else if (txtCod.Text.Length < 3 || txtCod.Text.Length > 8)
            {
                errorProvider.SetError(txtCod, "Codul contului trebuie să aibă între 3 și 8 cifre.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtDenumire.Text))
            {
                errorProvider.SetError(txtDenumire, "Denumirea contului nu poate fi goală.");
                isValid = false;
            }
            else if (txtDenumire.Text.Length < 3 || txtDenumire.Text.Length > 100)
            {
                errorProvider.SetError(txtDenumire, "Denumirea contului trebuie să aibă între 3 și 100 de caractere.");
                isValid = false;
            }

            decimal sold;
            if (!decimal.TryParse(txtSoldInitial.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out sold) || sold < 0)
            {
                errorProvider.SetError(txtSoldInitial, "Soldul inițial trebuie să fie un număr pozitiv sau zero.");
                isValid = false;
            }

            if (cmbTipCont.SelectedIndex == -1)
            {
                errorProvider.SetError(cmbTipCont, "Trebuie selectat un tip de cont.");
                isValid = false;
            }

            if (!isValid)
            {
                MessageBox.Show("Vă rugăm să" +
                    " corectați erorile din formular.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isValid;
        }

        private void AccountForm_Load(object sender, EventArgs e)
        {
            PopulateListView();
        }
    }
}