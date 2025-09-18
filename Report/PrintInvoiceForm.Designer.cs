namespace Project_Ruay_Ruay_Ruay.Report
{
    partial class PrintInvoiceForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Print_Slip = new System.Windows.Forms.Button();
            this.txt_Invoice_ID = new System.Windows.Forms.TextBox();
            this.reportViewer2 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // Print_Slip
            // 
            this.Print_Slip.Location = new System.Drawing.Point(397, 15);
            this.Print_Slip.Margin = new System.Windows.Forms.Padding(4);
            this.Print_Slip.Name = "Print_Slip";
            this.Print_Slip.Size = new System.Drawing.Size(100, 28);
            this.Print_Slip.TabIndex = 1;
            this.Print_Slip.Text = "Print";
            this.Print_Slip.UseVisualStyleBackColor = true;
            this.Print_Slip.Click += new System.EventHandler(this.Print_Slip_Click);
            // 
            // txt_Invoice_ID
            // 
            this.txt_Invoice_ID.Location = new System.Drawing.Point(139, 17);
            this.txt_Invoice_ID.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Invoice_ID.Name = "txt_Invoice_ID";
            this.txt_Invoice_ID.Size = new System.Drawing.Size(132, 22);
            this.txt_Invoice_ID.TabIndex = 2;
            // 
            // reportViewer2
            // 
            this.reportViewer2.LocalReport.ReportEmbeddedResource = "Project_Ruay_Ruay_Ruay.Report.Report1.rdlc";
            this.reportViewer2.Location = new System.Drawing.Point(21, 50);
            this.reportViewer2.Name = "reportViewer2";
            this.reportViewer2.ServerReport.BearerToken = null;
            this.reportViewer2.Size = new System.Drawing.Size(571, 742);
            this.reportViewer2.TabIndex = 3;
            // 
            // PrintInvoiceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(595, 804);
            this.Controls.Add(this.reportViewer2);
            this.Controls.Add(this.txt_Invoice_ID);
            this.Controls.Add(this.Print_Slip);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "PrintInvoiceForm";
            this.Text = "PrintInvoiceForm";
            this.Load += new System.EventHandler(this.PrintInvoiceForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.Button Print_Slip;
        private System.Windows.Forms.TextBox txt_Invoice_ID;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer2;
    }
}