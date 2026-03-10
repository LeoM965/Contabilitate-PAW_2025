using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Contabilitate
{
    public partial class TransactionForm : Form
    {
        private readonly IAccountingService _accountingService;
        private readonly IDataService _xmlService = new XmlDataService();
        private readonly IDataService _csvService = new CsvDataService();
        private readonly IDataService _binaryService = new BinaryDataService();

        private PrintDocument pd;
        private PrintPreviewDialog printPreviewDialog;
        private string printText;
        private int printLineIndex;
        private Font printFont;
        private float leftMargin;
        private float topMargin;

        public TransactionForm(IAccountingService accountingService)
        {
            InitializeComponent();
            _accountingService = accountingService;
            this.KeyPreview = true;
            this.KeyDown += TransactionForm_KeyDown;
            printPreviewDialog = new PrintPreviewDialog();
            pd = new PrintDocument();
            pd.PrintPage += PrintPage;
            printFont = new Font("Arial", 12);
            leftMargin = 50.0f;
            topMargin = 50.0f;
        }

        private void TransactionForm_Load(object sender, EventArgs e)
        {
            PopulateComboBox(cmbTipTranzactie, Enum.GetValues(typeof(TipTranzactie)));
            PopulateComboBox(cmbStatusTranzactie, Enum.GetValues(typeof(StatusTranzactie)));
            PopulateAccountComboBoxes();
            UpdateFormStatus();
        }

        private void PopulateComboBox(ComboBox comboBox, Array items)
        {
            comboBox.Items.Clear();
            foreach (var item in items)
                comboBox.Items.Add(item);
        }

        private void PopulateAccountComboBoxes()
        {
            Cont selectedDebit = cmbContDebit.SelectedItem as Cont;
            Cont selectedCredit = cmbContCredit.SelectedItem as Cont;

            List<Cont> conturi = _accountingService.GetAccounts()
                .OrderBy(c => c.DenumireCont)
                .ToList();

            PopulateComboBox(cmbContDebit, conturi.ToArray());
            PopulateComboBox(cmbContCredit, conturi.ToArray());
            cmbContDebit.DisplayMember = "DenumireCont";
            cmbContCredit.DisplayMember = "DenumireCont";

            if (selectedDebit != null)
                cmbContDebit.SelectedItem = conturi.FirstOrDefault(c => c.CodCont == selectedDebit.CodCont);
            if (selectedCredit != null)
                cmbContCredit.SelectedItem = conturi.FirstOrDefault(c => c.CodCont == selectedCredit.CodCont);
        }

        private void TransactionForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (!e.Control) return;
            e.Handled = true;

            switch (e.KeyCode)
            {
                case Keys.S: btnSalveaza_Click(sender, e); break;
                case Keys.O: deschideBinarToolStripMenuItem_Click(sender, e); break;
                case Keys.K: SetField(txtCodTranzactie, _accountingService.GetNextTransactionCode()); break;
                case Keys.D: SetField(dtpDataTranzactie, DateTime.Today); break;
                case Keys.M: SetField(txtSuma, 1000.50m); break;
                case Keys.E: SetField(txtDescriere, $"Tranzactie automata - {DateTime.Now:dd/MM/yyyy HH:mm:ss}"); break;
                case Keys.T: SetField(cmbTipTranzactie, TipTranzactie.Transfer); break;
                case Keys.A: SetField(cmbStatusTranzactie, StatusTranzactie.Confirmata); break;
                case Keys.U: SetField(txtNumarDocument, $"DOC-{DateTime.Now:yyyyMMdd}"); break;
                case Keys.V: SetField(txtObservatii, $"Observatii automate - {DateTime.Now:dd/MM/yyyy}"); break;
                case Keys.F: txtCodTranzactie.Focus(); break;
            }
        }

        private void SetField(Control control, object value)
        {
            if (control is TextBox txt) txt.Text = value?.ToString() ?? "";
            else if (control is DateTimePicker dtp) dtp.Value = (DateTime)value;
            else if (control is ComboBox cb) cb.SelectedItem = value;

            // Trigger validation without reflection
            this.ValidateChildren();
        }

        private void txtCodTranzactie_Validating(object sender, CancelEventArgs e)
        {
            int cod;
            if (!int.TryParse(txtCodTranzactie.Text, out cod) || cod <= 0)
            {
                SetValidationError(txtCodTranzactie, "Codul tranzactiei trebuie sa fie un numar pozitiv.", e);
            }
            else
            {
                ClearValidationError(txtCodTranzactie);
            }
            UpdateFormStatus();
        }

        private void txtDescriere_Validating(object sender, CancelEventArgs e)
        {
            string descriere = txtDescriere.Text;
            if (descriere.Length < 5 || descriere.Length > 500)
            {
                SetValidationError(txtDescriere, "Descrierea trebuie sa aiba intre 5 si 500 de caractere.", e);
            }
            else
            {
                ClearValidationError(txtDescriere);
            }
            UpdateFormStatus();
        }

        private void txtSuma_Validating(object sender, CancelEventArgs e)
        {
            decimal suma;
            if (!decimal.TryParse(txtSuma.Text, out suma) || suma <= 0 || suma > 999999999.99m)
            {
                SetValidationError(txtSuma, "Suma trebuie sa fie pozitiva si maxim 999999999.99.", e);
            }
            else
            {
                ClearValidationError(txtSuma);
            }
            UpdateFormStatus();
        }

        private void dtpDataTranzactie_Validating(object sender, CancelEventArgs e)
        {
            DateTime data = dtpDataTranzactie.Value;
            if (data > DateTime.Now || data < new DateTime(2000, 1, 1))
            {
                SetValidationError(dtpDataTranzactie, "Data trebuie sa fie intre 01/01/2000 si azi.", e);
            }
            else
            {
                ClearValidationError(dtpDataTranzactie);
            }
            UpdateFormStatus();
        }

        private void cmbTipTranzactie_Validating(object sender, CancelEventArgs e)
        {
            if (cmbTipTranzactie.SelectedIndex == -1)
            {
                SetValidationError(cmbTipTranzactie, "Trebuie selectat un tip de tranzactie.", e);
            }
            else
            {
                ClearValidationError(cmbTipTranzactie);
            }
            UpdateFormStatus();
        }

        private void cmbStatusTranzactie_Validating(object sender, CancelEventArgs e)
        {
            if (cmbStatusTranzactie.SelectedIndex == -1)
            {
                SetValidationError(cmbStatusTranzactie, "Trebuie selectat un status de tranzactie.", e);
            }
            else
            {
                ClearValidationError(cmbStatusTranzactie);
            }
            UpdateFormStatus();
        }

        private void cmbContDebit_Validating(object sender, CancelEventArgs e)
        {
            if (cmbTipTranzactie.SelectedIndex != -1)
            {
                TipTranzactie tip = (TipTranzactie)cmbTipTranzactie.SelectedItem;
                if ((tip == TipTranzactie.Transfer || tip == TipTranzactie.Incasare || tip == TipTranzactie.Deschidere) &&
                    cmbContDebit.SelectedIndex == -1)
                {
                    SetValidationError(cmbContDebit, "Contul debit este obligatoriu pentru tipul " + tip + ".", e);
                }
                else
                {
                    ClearValidationError(cmbContDebit);
                }
            }
            else
            {
                ClearValidationError(cmbContDebit);
            }
            UpdateFormStatus();
        }

        private void cmbContCredit_Validating(object sender, CancelEventArgs e)
        {
            if (cmbTipTranzactie.SelectedIndex != -1)
            {
                TipTranzactie tip = (TipTranzactie)cmbTipTranzactie.SelectedItem;
                if ((tip == TipTranzactie.Transfer || tip == TipTranzactie.Plata || tip == TipTranzactie.Inchidere) &&
                    cmbContCredit.SelectedIndex == -1)
                {
                    SetValidationError(cmbContCredit, "Contul credit este obligatoriu pentru tipul " + tip + ".", e);
                }
                else
                {
                    ClearValidationError(cmbContCredit);
                }
            }
            else
            {
                ClearValidationError(cmbContCredit);
            }
            UpdateFormStatus();
        }

        private void txtNumarDocument_Validating(object sender, CancelEventArgs e)
        {
            ClearValidationError(txtNumarDocument);
            UpdateFormStatus();
        }

        private void txtObservatii_Validating(object sender, CancelEventArgs e)
        {
            ClearValidationError(txtObservatii);
            UpdateFormStatus();
        }

        private void SetValidationError(Control control, string message, CancelEventArgs e)
        {
            errorProvider1.SetError(control, message);
            e.Cancel = true;
        }

        private void ClearValidationError(Control control)
        {
            errorProvider1.SetError(control, "");
        }

        private void UpdateFormStatus()
        {
            int i;
            bool hasErrors = false;
            foreach (Control control in this.Controls)
            {
                if (errorProvider1.GetError(control).Length > 0)
                {
                    hasErrors = true;
                    break;
                }
            }
            btnSalveaza.Enabled = !hasErrors;
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            Tranzactie tranzactie = CreateTransaction();
            if (!ConfirmSave(tranzactie)) return;

            if (_accountingService.GetTransactions().Any(t => t.CodTranzactie == tranzactie.CodTranzactie))
            {
                ShowErrorMessage($"Tranzactia cu codul {tranzactie.CodTranzactie} exista deja.", "Eroare");
                return;
            }

            try
            {
                _accountingService.AddTransaction(tranzactie);
                ShowSuccessMessage("Tranzactie salvata cu succes!");
                this.Close();
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message, "Eroare Salvare");
            }
        }

        private void btnAnuleaza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Doriti sa anulati? Modificarile vor fi pierdute.", "Confirmare Anulare", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            this.Close();
        }

        private bool ValidateForm()
        {
            if (!this.ValidateChildren())
            {
                ShowErrorMessage("Corectati toate erorile din formular.", "Eroare");
                return false;
            }
            return true;
        }

        private Tranzactie CreateTransaction()
        {
            string numarDocument = txtNumarDocument.Text;
            if (numarDocument.Trim().Length == 0)
            {
                numarDocument = "";
            }
            string observatii = txtObservatii.Text;
            if (observatii.Trim().Length == 0)
            {
                observatii = "";
            }

            return new Tranzactie(
                codTranzactie: int.Parse(txtCodTranzactie.Text),
                dataTranzactie: dtpDataTranzactie.Value,
                suma: decimal.Parse(txtSuma.Text),
                descriere: txtDescriere.Text,
                contDebit: (Cont)cmbContDebit.SelectedItem,
                contCredit: (Cont)cmbContCredit.SelectedItem,
                tipTranzactie: (TipTranzactie)cmbTipTranzactie.SelectedItem,
                statusTranzactie: (StatusTranzactie)cmbStatusTranzactie.SelectedItem,
                numarDocument: numarDocument,
                observatii: observatii
            );
        }

        private bool ConfirmSave(Tranzactie tranzactie)
        {
            printText = FormatTransactionForPrint(tranzactie);
            return MessageBox.Show("Confirmati salvarea:\n\n" + printText, "Confirmare Salvare", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes;
        }

        private string FormatTransactionForPrint(Tranzactie tranzactie)
        {
            string contDebitText = tranzactie.ContDebit?.DenumireCont ?? "N/A";
            string contCreditText = tranzactie.ContCredit?.DenumireCont ?? "N/A";
            string numarDocumentText = string.IsNullOrWhiteSpace(tranzactie.NumarDocument) ? "N/A" : tranzactie.NumarDocument;
            string observatiiText = string.IsNullOrWhiteSpace(tranzactie.Observatii) ? "N/A" : tranzactie.Observatii;

            return $@"Detalii Tranzactie
----------------------------------------
Cod: {tranzactie.CodTranzactie}
Data: {tranzactie.DataTranzactie:dd/MM/yyyy}
Suma: {tranzactie.Suma:C}
Descriere: {tranzactie.Descriere}
Tip: {tranzactie.TipTranzactie}
Status: {tranzactie.StatusTranzactie}
Cont Debit: {contDebitText}
Cont Credit: {contCreditText}
Numar Document: {numarDocumentText}
Observatii: {observatiiText}
----------------------------------------";
        }

        private void adaugaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnSalveaza_Click(sender, e);
        }

        private void anuleazaTranzactieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAnuleaza_Click(sender, e);
        }

        private void completareAutomataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CompleteazaAutomat();
        }

        private void CompleteazaAutomat()
        {
            SetField(txtCodTranzactie, _accountingService.GetNextTransactionCode().ToString());
            SetField(dtpDataTranzactie, DateTime.Today);
            SetField(txtSuma, "1000.50");
            SetField(txtDescriere, "Tranzactie automata - " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            SetField(cmbTipTranzactie, TipTranzactie.Transfer);
            SetField(cmbStatusTranzactie, StatusTranzactie.Confirmata);
            SetField(txtNumarDocument, "DOC-" + DateTime.Now.ToString("yyyyMMdd"));
            SetField(txtObservatii, "Observatii automate - " + DateTime.Now.ToString("dd/MM/yyyy"));
            UpdateFormStatus();
            txtCodTranzactie.Focus();
        }

        private void PerformExport(string filter, string title, Action<string, Tranzactie> saveAction)
        {
            if (!ValidateForm()) return;
            Tranzactie tranzactie = CreateTransaction();
            if (!ConfirmSave(tranzactie)) return;

            using (SaveFileDialog sfd = new SaveFileDialog { Filter = filter, Title = title })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        saveAction(sfd.FileName, tranzactie);
                        ShowSuccessMessage("Tranzactie exportata cu succes!");
                    }
                    catch (Exception ex)
                    {
                        ShowErrorMessage($"Eroare la export: {ex.Message}", "Eroare");
                    }
                }
            }
        }

        private void salvareBinarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PerformExport("Fișiere binare (*.bin)|*.bin", "Salvează binar", (path, t) => _binaryService.Export(path, t));
        }

        private void deschideBinarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Fisiere binare (*.bin)|*.bin";
            openFile.Title = "Deschide fisier Binar tranzactii";
            if (openFile.ShowDialog() != DialogResult.OK) return;

            TransactionListForm listForm = new TransactionListForm();
            listForm.LoadBinary(openFile.FileName);
            listForm.ShowDialog();
        }

        private void salvareXMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PerformExport("Fisiere XML (*.xml)|*.xml", "Salveaza XML", (path, t) => _xmlService.Export(path, t));
        }

        private void deschideXMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Fisiere XML (*.xml)|*.xml";
            openFile.Title = "Deschide fisier tranzactie";
            if (openFile.ShowDialog() != DialogResult.OK) return;

            List<Tranzactie> transactions = _xmlService.Import(openFile.FileName);
            TransactionListForm listForm = new TransactionListForm();
            listForm.LoadXmlData(transactions);
            listForm.ShowDialog();
        }

        private void salvareCsvToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PerformExport("Fisiere CSV (*.csv)|*.csv", "Salveaza CSV", (path, t) => _csvService.Export(path, t));
        }

        private void deschideCsvToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Fisiere CSV (*.csv)|*.csv";
            openDialog.Title = "Deschide fisier tranzactii";
            if (openDialog.ShowDialog() != DialogResult.OK) return;

            TransactionListForm listForm = new TransactionListForm();
            listForm.LoadCsvData(openDialog.FileName);
            listForm.ShowDialog();
        }

        private void adaugaContToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountForm accountForm = new AccountForm(_accountingService, null);
            if (accountForm.ShowDialog() == DialogResult.OK)
            {
                if (accountForm.SavedAccount != null)
                {
                    PopulateAccountComboBoxes();
                    ShowSuccessMessage($"Contul {accountForm.SavedAccount.DenumireCont} a fost adaugat cu succes!");
                }
            }
        }

        private Cont GetSelectedAccount()
        {
            if (cmbContDebit.SelectedItem != null)
            {
                return (Cont)cmbContDebit.SelectedItem;
            }
            if (cmbContCredit.SelectedItem != null)
            {
                return (Cont)cmbContCredit.SelectedItem;
            }
            return null;
        }

        private void editareContToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Cont selectedCont = GetSelectedAccount();
            if (selectedCont == null)
            {
                ShowErrorMessage("Selectati un cont din Cont Debit sau Cont Credit pentru editare.", "Atentie");
                return;
            }
            AccountForm accountForm = new AccountForm(_accountingService, selectedCont);
            if (accountForm.ShowDialog() == DialogResult.OK)
            {
                if (accountForm.SavedAccount != null)
                {
                    _accountingService.UpdateAccount(accountForm.SavedAccount);
                    PopulateAccountComboBoxes(); 
                    ShowSuccessMessage($"Contul {accountForm.SavedAccount.DenumireCont} a fost actualizat cu succes!");
                }
            }
        }

        private void PrintPage(object sender, PrintPageEventArgs ev)
        {
            if (printText == null || printText.Length == 0)
            {
                ev.HasMorePages = false;
                return;
            }

            Font headerFont = new Font("Arial", 14, FontStyle.Bold);
            ev.Graphics.DrawString("Raport Tranzactie", headerFont, Brushes.Black, leftMargin, topMargin);
            float yPos = topMargin + headerFont.GetHeight(ev.Graphics) + 10;

            string[] lines = printText.Split('\n');
            float linesPerPage = (ev.MarginBounds.Height - yPos) / printFont.GetHeight(ev.Graphics);
            int count = printLineIndex;
            int i;

            for (i = count; i < lines.Length && i - printLineIndex < linesPerPage; i++)
            {
                ev.Graphics.DrawString(lines[i], printFont, Brushes.Black, leftMargin, yPos, new StringFormat());
                yPos += printFont.GetHeight(ev.Graphics);
            }

            printLineIndex = i;
            if (i < lines.Length)
            {
                ev.HasMorePages = true;
            }
            else
            {
                ev.HasMorePages = false;
                printLineIndex = 0;
                printText = null;
            }
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
            {
                ShowErrorMessage("Corectati toate erorile din formular.", "Eroare");
                return;
            }

            Tranzactie tranzactie = CreateTransaction();
            ConfirmSave(tranzactie);
            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = pd;
            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printLineIndex = 0;
                pd.Print();
            }
        }

        private void previewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
            {
                ShowErrorMessage("Corectati toate erorile din formular.", "Eroare");
                return;
            }

            Tranzactie tranzactie = CreateTransaction();
            ConfirmSave(tranzactie);
            printPreviewDialog.Document = pd;
            printPreviewDialog.PrintPreviewControl.Zoom = 1;
            printLineIndex = 0;
            printPreviewDialog.ShowDialog();
        }

        private void ShowErrorMessage(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}