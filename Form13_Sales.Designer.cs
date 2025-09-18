namespace Project_Ruay_Ruay_Ruay
{
    partial class Form13_Sales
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.CategoryPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.All_Products = new System.Windows.Forms.Button();
            this.GoodsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.Delete = new System.Windows.Forms.Button();
            this.dataGridViewTempSales = new System.Windows.Forms.DataGridView();
            this.Enter = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.CategoryPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTempSales)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1127, 43);
            this.panel1.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label1.Location = new System.Drawing.Point(3, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(197, 37);
            this.label1.TabIndex = 14;
            this.label1.Text = "Tripple Ruay";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 558);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1127, 30);
            this.panel2.TabIndex = 12;
            // 
            // CategoryPanel
            // 
            this.CategoryPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.CategoryPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.CategoryPanel.Controls.Add(this.All_Products);
            this.CategoryPanel.Location = new System.Drawing.Point(10, 49);
            this.CategoryPanel.Name = "CategoryPanel";
            this.CategoryPanel.Size = new System.Drawing.Size(152, 503);
            this.CategoryPanel.TabIndex = 13;
            // 
            // All_Products
            // 
            this.All_Products.Location = new System.Drawing.Point(3, 3);
            this.All_Products.Name = "All_Products";
            this.All_Products.Size = new System.Drawing.Size(139, 33);
            this.All_Products.TabIndex = 0;
            this.All_Products.Text = "All Products";
            this.All_Products.UseVisualStyleBackColor = true;
            this.All_Products.Click += new System.EventHandler(this.All_Products_Click);
            // 
            // GoodsPanel
            // 
            this.GoodsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.GoodsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.GoodsPanel.Location = new System.Drawing.Point(168, 99);
            this.GoodsPanel.Name = "GoodsPanel";
            this.GoodsPanel.Size = new System.Drawing.Size(490, 419);
            this.GoodsPanel.TabIndex = 16;
            this.GoodsPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.GoodsPanel_Paint);
            // 
            // Delete
            // 
            this.Delete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Delete.Location = new System.Drawing.Point(1018, 99);
            this.Delete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(52, 57);
            this.Delete.TabIndex = 18;
            this.Delete.Text = "Delete";
            this.Delete.UseVisualStyleBackColor = true;
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // dataGridViewTempSales
            // 
            this.dataGridViewTempSales.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewTempSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTempSales.Location = new System.Drawing.Point(679, 99);
            this.dataGridViewTempSales.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridViewTempSales.Name = "dataGridViewTempSales";
            this.dataGridViewTempSales.RowHeadersWidth = 51;
            this.dataGridViewTempSales.RowTemplate.Height = 24;
            this.dataGridViewTempSales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewTempSales.Size = new System.Drawing.Size(334, 418);
            this.dataGridViewTempSales.TabIndex = 19;
            this.dataGridViewTempSales.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewTempSales_CellContentClick);
            // 
            // Enter
            // 
            this.Enter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Enter.Location = new System.Drawing.Point(1018, 160);
            this.Enter.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Enter.Name = "Enter";
            this.Enter.Size = new System.Drawing.Size(52, 57);
            this.Enter.TabIndex = 20;
            this.Enter.Text = "confirm";
            this.Enter.UseVisualStyleBackColor = true;
            this.Enter.Click += new System.EventHandler(this.Enter_Click);
            // 
            // Form13_Sales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1127, 588);
            this.Controls.Add(this.Enter);
            this.Controls.Add(this.dataGridViewTempSales);
            this.Controls.Add(this.Delete);
            this.Controls.Add(this.GoodsPanel);
            this.Controls.Add(this.CategoryPanel);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form13_Sales";
            this.Load += new System.EventHandler(this.Form13_Sales_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.CategoryPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTempSales)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel CategoryPanel;
        private System.Windows.Forms.FlowLayoutPanel GoodsPanel;
        private System.Windows.Forms.Button All_Products;
        private System.Windows.Forms.Button buttonGoods;
        private System.Windows.Forms.Button Delete;
        private System.Windows.Forms.DataGridView dataGridViewTempSales;
        private System.Windows.Forms.Button Enter;
    }
}