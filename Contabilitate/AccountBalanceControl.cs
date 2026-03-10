using System;
using System.Drawing;
using System.Windows.Forms;

namespace Contabilitate
{
    public partial class AccountBalanceControl : UserControl
    {
        private Cont _account;

        public AccountBalanceControl()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Padding = new Padding(10);
        }

        public void SetAccount(Cont account)
        {
            _account = account;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (_account == null)
            {
                lblTitle.Text = "Selectare Cont";
                lblType.Text = "-";
                lblBalance.Text = "0.00 RON";
                return;
            }

            lblTitle.Text = _account.DenumireCont;
            lblType.Text = "Tip: " + _account.TipCont.ToString();
            lblBalance.Text = _account.SoldCurent.ToString("C");
            
            // Premium look: toggle color based on account type
            lblBalance.ForeColor = _account.SoldCurent >= 0 ? Color.DarkGreen : Color.DarkRed;
        }
    }
}
