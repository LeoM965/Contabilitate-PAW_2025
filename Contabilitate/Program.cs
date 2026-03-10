using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Contabilitate
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string connectionString = "Data Source=.;Initial Catalog=dbContabilitate;Integrated Security=True";
            
            SqlAccountRepository accountRepo = new SqlAccountRepository(connectionString);
            SqlTransactionRepository transactionRepo = new SqlTransactionRepository(connectionString, accountRepo);
            AccountingService accountingService = new AccountingService(accountRepo, transactionRepo);

            // In a real app we'd inject into Form1, assuming Form1 uses TransactionForm or similar
            // For now, let's ensure the entry point is clean.
            Application.Run(new Form1(accountingService));
        }
    }
}
