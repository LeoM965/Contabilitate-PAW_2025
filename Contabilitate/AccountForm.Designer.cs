namespace Contabilitate
{
    partial class AccountForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpAccountDetails = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.cmbTipCont = new System.Windows.Forms.ComboBox();
            this.txtSoldInitial = new System.Windows.Forms.TextBox();
            this.txtDenumire = new System.Windows.Forms.TextBox();
            this.txtCod = new System.Windows.Forms.TextBox();
            this.lblTipCont = new System.Windows.Forms.Label();
            this.lblSoldInitial = new System.Windows.Forms.Label();
            this.lblDenumire = new System.Windows.Forms.Label();
            this.lblCod = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.listViewConturi = new System.Windows.Forms.ListView();
            this.accountBalanceControl1 = new Contabilitate.AccountBalanceControl();
            this.grpAccountDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // grpAccountDetails
            // 
            this.grpAccountDetails.BackColor = System.Drawing.Color.White;
            this.grpAccountDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grpAccountDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpAccountDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpAccountDetails.Controls.Add(this.btnSave);
            this.grpAccountDetails.Controls.Add(this.btnCancel);
            this.grpAccountDetails.Controls.Add(this.cmbTipCont);
            this.grpAccountDetails.Controls.Add(this.txtSoldInitial);
            this.grpAccountDetails.Controls.Add(this.txtDenumire);
            this.grpAccountDetails.Controls.Add(this.txtCod);
            this.grpAccountDetails.Controls.Add(this.lblTipCont);
            this.grpAccountDetails.Controls.Add(this.lblSoldInitial);
            this.grpAccountDetails.Controls.Add(this.lblDenumire);
            this.grpAccountDetails.Controls.Add(this.lblCod);
            this.grpAccountDetails.Location = new System.Drawing.Point(12, 12);
            this.grpAccountDetails.Name = "grpAccountDetails";
            this.grpAccountDetails.Size = new System.Drawing.Size(360, 230);
            this.grpAccountDetails.TabIndex = 0;
            this.grpAccountDetails.TabStop = false;
            this.grpAccountDetails.Text = "Detalii Cont";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(188)))), ((int)(((byte)(156)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(120, 170);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Salvează";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(230, 170);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Anulează";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // cmbTipCont
            // 
            this.cmbTipCont.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipCont.Location = new System.Drawing.Point(120, 120);
            this.cmbTipCont.Name = "cmbTipCont";
            this.cmbTipCont.Size = new System.Drawing.Size(200, 28);
            this.cmbTipCont.TabIndex = 3;
            // 
            // txtSoldInitial
            // 
            this.txtSoldInitial.Location = new System.Drawing.Point(120, 90);
            this.txtSoldInitial.Name = "txtSoldInitial";
            this.txtSoldInitial.Size = new System.Drawing.Size(200, 27);
            this.txtSoldInitial.TabIndex = 2;
            // 
            // txtDenumire
            // 
            this.txtDenumire.Location = new System.Drawing.Point(120, 60);
            this.txtDenumire.Name = "txtDenumire";
            this.txtDenumire.Size = new System.Drawing.Size(200, 27);
            this.txtDenumire.TabIndex = 1;
            // 
            // txtCod
            // 
            this.txtCod.Location = new System.Drawing.Point(120, 30);
            this.txtCod.Name = "txtCod";
            this.txtCod.Size = new System.Drawing.Size(200, 27);
            this.txtCod.TabIndex = 0;
            // 
            // lblTipCont
            // 
            this.lblTipCont.AutoSize = true;
            this.lblTipCont.Location = new System.Drawing.Point(20, 120);
            this.lblTipCont.Name = "lblTipCont";
            this.lblTipCont.Size = new System.Drawing.Size(68, 20);
            this.lblTipCont.TabIndex = 3;
            this.lblTipCont.Text = "Tip Cont:";
            // 
            // lblSoldInitial
            // 
            this.lblSoldInitial.AutoSize = true;
            this.lblSoldInitial.Location = new System.Drawing.Point(20, 90);
            this.lblSoldInitial.Name = "lblSoldInitial";
            this.lblSoldInitial.Size = new System.Drawing.Size(83, 20);
            this.lblSoldInitial.TabIndex = 2;
            this.lblSoldInitial.Text = "Sold Inițial:";
            // 
            // lblDenumire
            // 
            this.lblDenumire.AutoSize = true;
            this.lblDenumire.Location = new System.Drawing.Point(20, 60);
            this.lblDenumire.Name = "lblDenumire";
            this.lblDenumire.Size = new System.Drawing.Size(112, 20);
            this.lblDenumire.TabIndex = 1;
            this.lblDenumire.Text = "Denumire Cont:";
            // 
            // lblCod
            // 
            this.lblCod.AutoSize = true;
            this.lblCod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCod.Location = new System.Drawing.Point(20, 30);
            this.lblCod.Name = "lblCod";
            this.lblCod.Size = new System.Drawing.Size(60, 15);
            this.lblCod.TabIndex = 0;
            this.lblCod.Text = "Cod Cont:";
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // listViewConturi
            // 
            this.listViewConturi.Location = new System.Drawing.Point(12, 248);
            this.listViewConturi.Name = "listViewConturi";
            this.listViewConturi.Size = new System.Drawing.Size(460, 150);
            this.listViewConturi.TabIndex = 6;
            this.listViewConturi.UseCompatibleStateImageBehavior = false;
            // 
            // accountBalanceControl1
            // 
            this.accountBalanceControl1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.accountBalanceControl1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.accountBalanceControl1.Location = new System.Drawing.Point(380, 20);
            this.accountBalanceControl1.Name = "accountBalanceControl1";
            this.accountBalanceControl1.Padding = new System.Windows.Forms.Padding(10);
            this.accountBalanceControl1.Size = new System.Drawing.Size(300, 75);
            this.accountBalanceControl1.TabIndex = 7;
            // 
            // AccountForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(700, 420);
            this.Controls.Add(this.accountBalanceControl1);
            this.Controls.Add(this.listViewConturi);
            this.Controls.Add(this.grpAccountDetails);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AccountForm";
            this.Text = "Adăugare Cont";
            this.Load += new System.EventHandler(this.AccountForm_Load);
            this.grpAccountDetails.ResumeLayout(false);
            this.grpAccountDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpAccountDetails;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ComboBox cmbTipCont;
        private System.Windows.Forms.TextBox txtSoldInitial;
        private System.Windows.Forms.TextBox txtDenumire;
        private System.Windows.Forms.TextBox txtCod;
        private System.Windows.Forms.Label lblTipCont;
        private System.Windows.Forms.Label lblSoldInitial;
        private System.Windows.Forms.Label lblDenumire;
        private System.Windows.Forms.Label lblCod;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.ListView listViewConturi;
        private Contabilitate.AccountBalanceControl accountBalanceControl1;
    }
}