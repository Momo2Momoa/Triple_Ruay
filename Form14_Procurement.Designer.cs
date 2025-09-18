namespace Project_Ruay_Ruay_Ruay
{
    partial class Form14_Procurement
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
            this.label1 = new System.Windows.Forms.Label();
            this.comboSupplier = new System.Windows.Forms.ComboBox();
            this.comboGoods = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.btAllEnter = new System.Windows.Forms.Button();
            this.btContinueOrder = new System.Windows.Forms.Button();
            this.btCancel = new System.Windows.Forms.Button();
            this.Quantity = new System.Windows.Forms.NumericUpDown();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btEditOrder = new System.Windows.Forms.Button();
            this.InvoiceID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Quantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(372, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(249, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "การจัดหาสินค้า (Procurement)";
            // 
            // comboSupplier
            // 
            this.comboSupplier.FormattingEnabled = true;
            this.comboSupplier.Location = new System.Drawing.Point(308, 153);
            this.comboSupplier.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboSupplier.Name = "comboSupplier";
            this.comboSupplier.Size = new System.Drawing.Size(129, 24);
            this.comboSupplier.TabIndex = 6;
            this.comboSupplier.SelectedIndexChanged += new System.EventHandler(this.comboSupplier_SelectedIndexChanged);
            // 
            // comboGoods
            // 
            this.comboGoods.FormattingEnabled = true;
            this.comboGoods.Location = new System.Drawing.Point(547, 149);
            this.comboGoods.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboGoods.Name = "comboGoods";
            this.comboGoods.Size = new System.Drawing.Size(129, 24);
            this.comboGoods.TabIndex = 9;
            this.comboGoods.SelectedIndexChanged += new System.EventHandler(this.comboGoods_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(232, 153);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "ชื่อผู้ขาย :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(483, 153);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(56, 20);
            this.label8.TabIndex = 12;
            this.label8.Text = "สินค้า :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(736, 149);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(64, 20);
            this.label9.TabIndex = 13;
            this.label9.Text = "จำนวน :";
            // 
            // btAllEnter
            // 
            this.btAllEnter.BackColor = System.Drawing.Color.RoyalBlue;
            this.btAllEnter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAllEnter.ForeColor = System.Drawing.SystemColors.Control;
            this.btAllEnter.Location = new System.Drawing.Point(880, 462);
            this.btAllEnter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btAllEnter.Name = "btAllEnter";
            this.btAllEnter.Size = new System.Drawing.Size(91, 39);
            this.btAllEnter.TabIndex = 14;
            this.btAllEnter.Text = "ทำรายการ";
            this.btAllEnter.UseVisualStyleBackColor = false;
            this.btAllEnter.Click += new System.EventHandler(this.btAllEnter_Click);
            // 
            // btContinueOrder
            // 
            this.btContinueOrder.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.btContinueOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btContinueOrder.Location = new System.Drawing.Point(784, 464);
            this.btContinueOrder.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btContinueOrder.Name = "btContinueOrder";
            this.btContinueOrder.Size = new System.Drawing.Size(91, 39);
            this.btContinueOrder.TabIndex = 15;
            this.btContinueOrder.Text = "เลือกต่อ";
            this.btContinueOrder.UseVisualStyleBackColor = false;
            this.btContinueOrder.Click += new System.EventHandler(this.btContinueOrder_Click);
            // 
            // btCancel
            // 
            this.btCancel.BackColor = System.Drawing.Color.Firebrick;
            this.btCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCancel.ForeColor = System.Drawing.SystemColors.Control;
            this.btCancel.Location = new System.Drawing.Point(12, 465);
            this.btCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btCancel.Name = "btCancel";
            this.btCancel.Size = new System.Drawing.Size(112, 39);
            this.btCancel.TabIndex = 16;
            this.btCancel.Text = "ยกเลิกรายการนี้";
            this.btCancel.UseVisualStyleBackColor = false;
            this.btCancel.Click += new System.EventHandler(this.btCancel_Click);
            // 
            // Quantity
            // 
            this.Quantity.Location = new System.Drawing.Point(796, 148);
            this.Quantity.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Quantity.Name = "Quantity";
            this.Quantity.Size = new System.Drawing.Size(131, 22);
            this.Quantity.TabIndex = 27;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(105, 183);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(733, 263);
            this.dataGridView1.TabIndex = 28;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btEditOrder
            // 
            this.btEditOrder.BackColor = System.Drawing.Color.DarkKhaki;
            this.btEditOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btEditOrder.Location = new System.Drawing.Point(688, 463);
            this.btEditOrder.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btEditOrder.Name = "btEditOrder";
            this.btEditOrder.Size = new System.Drawing.Size(91, 39);
            this.btEditOrder.TabIndex = 29;
            this.btEditOrder.Text = "แก้ไขรายการ";
            this.btEditOrder.UseVisualStyleBackColor = false;
            this.btEditOrder.Click += new System.EventHandler(this.btEditOrder_Click);
            // 
            // InvoiceID
            // 
            this.InvoiceID.Enabled = false;
            this.InvoiceID.Location = new System.Drawing.Point(123, 154);
            this.InvoiceID.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.InvoiceID.Name = "InvoiceID";
            this.InvoiceID.Size = new System.Drawing.Size(76, 22);
            this.InvoiceID.TabIndex = 30;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(15, 154);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 20);
            this.label3.TabIndex = 31;
            this.label3.Text = "Invoice ID :";
            // 
            // Form14_Procurement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(981, 553);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.InvoiceID);
            this.Controls.Add(this.btEditOrder);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.Quantity);
            this.Controls.Add(this.btCancel);
            this.Controls.Add(this.btContinueOrder);
            this.Controls.Add(this.btAllEnter);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.comboGoods);
            this.Controls.Add(this.comboSupplier);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form14_Procurement";
            this.Text = "Form14_Procurement";
            this.Load += new System.EventHandler(this.Form14_Procurement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Quantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboSupplier;
        private System.Windows.Forms.ComboBox comboGoods;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btAllEnter;
        private System.Windows.Forms.Button btContinueOrder;
        private System.Windows.Forms.Button btCancel;
        private System.Windows.Forms.NumericUpDown Quantity;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btEditOrder;
        private System.Windows.Forms.TextBox InvoiceID;
        private System.Windows.Forms.Label label3;
    }
}