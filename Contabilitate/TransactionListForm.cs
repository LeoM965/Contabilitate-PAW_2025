using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace Contabilitate
{
    public partial class TransactionListForm : Form
    {
        public TransactionListForm()
        {
            InitializeComponent();
            InitializeListView();
        }

        private void InitializeListView()
        {
            listViewTransactions.View = View.Details;
            listViewTransactions.FullRowSelect = true;
            listViewTransactions.GridLines = true;
            listViewTransactions.Columns.Clear();
            listViewTransactions.Columns.Add("Cod", 60);
            listViewTransactions.Columns.Add("Data", 80);
            listViewTransactions.Columns.Add("Suma", 80);
            listViewTransactions.Columns.Add("Descriere", 150);
            listViewTransactions.Columns.Add("Tip", 80);
            listViewTransactions.Columns.Add("Status", 80);
            listViewTransactions.Columns.Add("Cont Debit", 100);
            listViewTransactions.Columns.Add("Cont Credit", 100);
            listViewTransactions.Columns.Add("Numar Document", 100);
            listViewTransactions.Columns.Add("Observatii", 150);
        }

        private void LoadData(IDataService dataService, string filePath = null, List<Tranzactie> transactions = null)
        {
            try
            {
                List<Tranzactie> list = transactions ?? dataService.Import(filePath);
                listViewTransactions.Items.Clear();

                foreach (Tranzactie t in list)
                {
                    ListViewItem item = new ListViewItem(t.CodTranzactie.ToString());
                    item.SubItems.Add(t.DataTranzactie.ToString("dd/MM/yyyy"));
                    item.SubItems.Add(t.Suma.ToString("C"));
                    item.SubItems.Add(t.Descriere);
                    item.SubItems.Add(t.TipTranzactie.ToString());
                    item.SubItems.Add(t.StatusTranzactie.ToString());
                    item.SubItems.Add(t.ContDebit?.DenumireCont ?? "N/A");
                    item.SubItems.Add(t.ContCredit?.DenumireCont ?? "N/A");
                    item.SubItems.Add(t.NumarDocument ?? "N/A");
                    item.SubItems.Add(t.Observatii ?? "N/A");
                    item.Tag = t;
                    listViewTransactions.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la incarcare: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadCsvData(string filePath) => LoadData(new CsvDataService(), filePath);

        public void LoadXmlData(List<Tranzactie> transactions) => LoadData(new XmlDataService(), transactions: transactions);

        public void LoadBinary(string filePath) => LoadData(new BinaryDataService(), filePath);

        private void TransactionListForm_Load(object sender, EventArgs e)
        {
            InitializeListView();
        }
    }
}