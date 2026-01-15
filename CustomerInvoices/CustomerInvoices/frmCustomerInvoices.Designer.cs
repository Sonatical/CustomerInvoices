namespace CustomerInvoices
{
    partial class frmCustomerInvoices
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lvInvoices = new ListView();
            colCustomer = new ColumnHeader();
            colInvoiceId = new ColumnHeader();
            colInvoiceDate = new ColumnHeader();
            columnHeader1 = new ColumnHeader();
            SuspendLayout();
            // 
            // lvInvoices
            // 
            lvInvoices.Columns.AddRange(new ColumnHeader[] { colCustomer, colInvoiceId, colInvoiceDate, columnHeader1 });
            lvInvoices.Location = new Point(12, 12);
            lvInvoices.Name = "lvInvoices";
            lvInvoices.Size = new Size(536, 320);
            lvInvoices.TabIndex = 0;
            lvInvoices.Tag = "";
            lvInvoices.UseCompatibleStateImageBehavior = false;
            lvInvoices.View = View.Details;
            // 
            // colCustomer
            // 
            colCustomer.Text = "Customer";
            colCustomer.Width = 180;
            // 
            // colInvoiceId
            // 
            colInvoiceId.Text = "Invoice ID";
            colInvoiceId.Width = 90;
            // 
            // colInvoiceDate
            // 
            colInvoiceDate.Text = "Invoice Date";
            colInvoiceDate.Width = 120;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Invoice Total";
            columnHeader1.Width = 142;
            // 
            // frmCustomerInvoices
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 344);
            Controls.Add(lvInvoices);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            Name = "frmCustomerInvoices";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer Invoices By Invoice Total";
            Load += frmCustomerInvoices_Load;
            ResumeLayout(false);

        }

        #endregion

        private ListView lvInvoices;
        private ColumnHeader colCustomer;
        private ColumnHeader colInvoiceId;
        private ColumnHeader colInvoiceDate;
        private ColumnHeader columnHeader1;
    }
}

