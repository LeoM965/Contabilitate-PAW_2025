using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Serialization;

namespace Contabilitate
{
    public partial class Form1 : Form
    {
        private readonly IAccountingService _accountingService;

        public Form1(IAccountingService accountingService)
        {
            InitializeComponent();
            _accountingService = accountingService;
            InitializeConturiInitiale();
            this.Activated += Form1_Activated;
            InitializeMenuStrip();
            PopulateAccountBalanceChart();
        }

        private void InitializeConturiInitiale()
        {
            Cont[] conturiInitiale = new Cont[]
            {
                new Cont(5311, "Casa in lei", 0, TipCont.Activ),
                new Cont(5121, "Conturi la banci in lei", 0, TipCont.Activ),
                new Cont(4111, "Clienti", 0, TipCont.Activ),
                new Cont(401, "Furnizori", 0, TipCont.Pasiv),
                new Cont(371, "Marfuri", 0, TipCont.Activ),
                new Cont(421, "Personal salarii datorate", 0, TipCont.Pasiv),
                new Cont(4427, "TVA colectata", 0, TipCont.Pasiv),
                new Cont(4426, "TVA deductibila", 0, TipCont.Activ),
                new Cont(1012, "Capital subscris varsat", 0, TipCont.Pasiv),
                new Cont(121, "Profit si pierdere", 0, TipCont.Pasiv)
            };

            List<Cont> conturi = _accountingService.GetAccounts();
            foreach (Cont contInitial in conturiInitiale)
            {
                if (!conturi.Any(c => c.CodCont == contInitial.CodCont))
                {
                    _accountingService.AddAccount(contInitial);
                }
            }
        }

        private void InitializeMenuStrip()
        {
            MenuStrip menuStrip = new MenuStrip();
            ToolStripMenuItem vizualizareMenu = new ToolStripMenuItem("Vizualizare");
            ToolStripMenuItem conturiChartMenu = new ToolStripMenuItem("Sold Conturi", null, conturiChartMenu_Click);
            ToolStripMenuItem tranzactiiChartMenu = new ToolStripMenuItem("Sume Tranzactii", null, tranzactiiChartMenu_Click);
            vizualizareMenu.DropDownItems.AddRange(new ToolStripItem[] { conturiChartMenu, tranzactiiChartMenu });

            ToolStripMenuItem tranzactiiMenu = new ToolStripMenuItem("Tranzactii");
            ToolStripMenuItem adaugaTranzactieMenu = new ToolStripMenuItem("Adauga Tranzactie", null, adaugaTranzactieMenu_Click);
            ToolStripMenuItem salvareBinarMenu = new ToolStripMenuItem("Salveaza Binar", null, salvareBinarMenu_Click);
            ToolStripMenuItem deschideBinarMenu = new ToolStripMenuItem("Deschide Binar", null, deschideBinarMenu_Click);
            ToolStripMenuItem salvareXMLMenu = new ToolStripMenuItem("Salveaza XML", null, salvareXMLMenu_Click);
            ToolStripMenuItem deschideXMLMenu = new ToolStripMenuItem("Deschide XML", null, deschideXMLMenu_Click);
            ToolStripMenuItem salvareCsvMenu = new ToolStripMenuItem("Salveaza CSV", null, salvareCsvMenu_Click);
            ToolStripMenuItem deschideCsvMenu = new ToolStripMenuItem("Deschide CSV", null, deschideCsvMenu_Click);
            tranzactiiMenu.DropDownItems.AddRange(new ToolStripItem[] {
                adaugaTranzactieMenu, salvareBinarMenu, deschideBinarMenu, salvareXMLMenu, deschideXMLMenu, salvareCsvMenu, deschideCsvMenu });

            menuStrip.Items.AddRange(new ToolStripItem[] { vizualizareMenu, tranzactiiMenu });
            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;
        }

        private void PopulateAccountBalanceChart()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Titles.Clear();

            ChartArea chartArea = new ChartArea();
            chart1.ChartAreas.Add(chartArea);

            Series series = new Series
            {
                Name = "AccountBalances",
                ChartType = SeriesChartType.Bar,
                Color = Color.DodgerBlue
            };

            List<Cont> conturi = _accountingService.GetAccounts()
                .OrderBy(c => c.DenumireCont)
                .ToList();

            if (!conturi.Any())
            {
                chart1.Titles.Add("Nu sunt conturi disponibile");
                return;
            }

            foreach (var cont in conturi)
            {
                series.Points.AddXY(cont.DenumireCont, cont.SoldCurent);
            }

            series.Font = new Font("Arial", 10);
            chart1.Series.Add(series);

            chart1.Titles.Add("Solduri Conturi");
            chart1.Titles[0].Font = new Font("Arial", 12, FontStyle.Bold);

            chart1.ChartAreas[0].AxisX.Title = "Conturi";
            chart1.ChartAreas[0].AxisY.Title = "Sold (RON)";
            chart1.ChartAreas[0].AxisX.Interval = 1;
            chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            chart1.ChartAreas[0].AxisY.LabelStyle.Format = "C";
        }

        private void PopulateTransactionTypeChart()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Titles.Clear();

            ChartArea chartArea = new ChartArea();
            chart1.ChartAreas.Add(chartArea);

            Series series = new Series
            {
                Name = "TransactionTypes",
                ChartType = SeriesChartType.Pie
            };

            List<Tranzactie> tranzactii = _accountingService.GetTransactions();
            if (!tranzactii.Any())
            {
                chart1.Titles.Add("Nu sunt tranzactii disponibile");
                return;
            }

            Dictionary<TipTranzactie, decimal> sums = tranzactii
                .Where(t => t.StatusTranzactie != StatusTranzactie.Anulata)
                .GroupBy(t => t.TipTranzactie)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Suma));

            foreach (var pair in sums)
            {
                series.Points.AddXY(pair.Key.ToString(), pair.Value);
            }

            series.Font = new Font("Arial", 10);
            series.Label = "#VALX: #VAL{C}";
            chart1.Series.Add(series);

            chart1.Titles.Add("Sume Tranzactii pe Tip");
            chart1.Titles[0].Font = new Font("Arial", 12, FontStyle.Bold);
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            PopulateAccountBalanceChart();
        }

        private void conturiChartMenu_Click(object sender, EventArgs e)
        {
            PopulateAccountBalanceChart();
        }

        private void tranzactiiChartMenu_Click(object sender, EventArgs e)
        {
            PopulateTransactionTypeChart();
        }

        private void adaugaTranzactieMenu_Click(object sender, EventArgs e)
        {
            TransactionForm transactionForm = new TransactionForm(_accountingService);
            transactionForm.ShowDialog();
            PopulateAccountBalanceChart();
        }

        private void salvareBinarMenu_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog
            {
                Filter = "Fisiere binare (*.bin)|*.bin",
                CheckPathExists = true,
                Title = "Salveaza tranzactiile in format binar"
            };

            if (saveFile.ShowDialog() != DialogResult.OK)
                return;

            using (Stream fisier = File.Create(saveFile.FileName))
            {
                BinaryFormatter serializator = new BinaryFormatter();
                serializator.Serialize(fisier, _accountingService.GetTransactions());
                MessageBox.Show("Tranzactiile au fost salvate in format binar!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void deschideBinarMenu_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog
            {
                Filter = "Fisiere binare (*.bin)|*.bin",
                CheckFileExists = true,
                Title = "Deschide fisier binar tranzactii"
            };

            if (openFile.ShowDialog() != DialogResult.OK)
                return;

            TransactionListForm listForm = new TransactionListForm();
            listForm.LoadBinary(openFile.FileName);
            listForm.ShowDialog();
            PopulateAccountBalanceChart();
        }

        private void salvareXMLMenu_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog
            {
                Filter = "Fisiere XML (*.xml)|*.xml",
                CheckPathExists = true,
                Title = "Salveaza tranzactiile"
            };

            if (saveFile.ShowDialog() != DialogResult.OK)
                return;

            using (TextWriter fisier = new StreamWriter(saveFile.FileName))
            {
                XmlSerializer xmlSerializator = new XmlSerializer(typeof(List<Tranzactie>));
                xmlSerializator.Serialize(fisier, _accountingService.GetTransactions());
                MessageBox.Show("Tranzactiile au fost salvate in format XML!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void deschideXMLMenu_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog
            {
                Filter = "Fisiere XML (*.xml)|*.xml",
                CheckFileExists = true,
                Title = "Deschide fisier tranzactii"
            };

            if (openFile.ShowDialog() != DialogResult.OK)
                return;

            using (FileStream fisier = File.OpenRead(openFile.FileName))
            {
                XmlSerializer xmlSerializator = new XmlSerializer(typeof(List<Tranzactie>));
                List<Tranzactie> loadedTransactions = (List<Tranzactie>)xmlSerializator.Deserialize(fisier);
                TransactionListForm listForm = new TransactionListForm();
                listForm.LoadXmlData(loadedTransactions);
                listForm.ShowDialog();
                PopulateAccountBalanceChart();
            }
        }

        private void salvareCsvMenu_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Fisiere CSV (*.csv)|*.csv",
                Title = "Salveaza tranzactiile",
                CheckPathExists = true
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
                return;

            using (StreamWriter writer = new StreamWriter(saveDialog.FileName))
            {
                writer.WriteLine("Cod,Data,Suma,Descriere,Tip,Status,Cont Debit,Cont Credit,Numar Document,Observatii");
                List<Tranzactie> tranzactii = _accountingService.GetTransactions();
                for (int i = 0; i < tranzactii.Count; i++)
                {
                    writer.WriteLine($"{tranzactii[i].CodTranzactie}," +
                                    $"{tranzactii[i].DataTranzactie:dd/MM/yyyy}," +
                                    $"{tranzactii[i].Suma}," +
                                    $"{tranzactii[i].Descriere}," +
                                    $"{tranzactii[i].TipTranzactie}," +
                                    $"{tranzactii[i].StatusTranzactie}," +
                                    $"{tranzactii[i].ContDebit?.DenumireCont ?? "N/A"}," +
                                    $"{tranzactii[i].ContCredit?.DenumireCont ?? "N/A"}," +
                                    $"{tranzactii[i].NumarDocument ?? "N/A"}," +
                                    $"{tranzactii[i].Observatii ?? "N/A"}");
                }
                MessageBox.Show("Tranzactiile au fost salvate in format CSV!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void deschideCsvMenu_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "Fisiere CSV (*.csv)|*.csv",
                Title = "Deschide fisier tranzactii",
                CheckFileExists = true,
                CheckPathExists = true
            };

            if (openDialog.ShowDialog() != DialogResult.OK)
                return;

            TransactionListForm listForm = new TransactionListForm();
            listForm.LoadCsvData(openDialog.FileName);
            listForm.ShowDialog();
            PopulateAccountBalanceChart();
        }

    }
}