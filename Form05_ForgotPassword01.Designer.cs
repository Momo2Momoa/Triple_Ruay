namespace Project_Ruay_Ruay_Ruay
{
    partial class Form05_ForgotPassword01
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
            this.label3 = new System.Windows.Forms.Label();
            this.btBack = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btSentOTPConfirm = new System.Windows.Forms.Button();
            this.txtTelphone = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(276, 202);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(264, 20);
            this.label3.TabIndex = 27;
            this.label3.Text = "กรอกเบอร์โทรศัพท์เพื่อตั้งรหัสผ่านใหม่";
            // 
            // btBack
            // 
            this.btBack.Location = new System.Drawing.Point(13, 13);
            this.btBack.Margin = new System.Windows.Forms.Padding(4);
            this.btBack.Name = "btBack";
            this.btBack.Size = new System.Drawing.Size(131, 28);
            this.btBack.TabIndex = 26;
            this.btBack.Text = "กลับไปที่เดิม";
            this.btBack.UseVisualStyleBackColor = true;
            this.btBack.Click += new System.EventHandler(this.btBack_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(177, 238);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 20);
            this.label2.TabIndex = 25;
            this.label2.Text = "เบอร์โทรศัพท์ :";
            // 
            // btSentOTPConfirm
            // 
            this.btSentOTPConfirm.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btSentOTPConfirm.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btSentOTPConfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSentOTPConfirm.Location = new System.Drawing.Point(311, 287);
            this.btSentOTPConfirm.Margin = new System.Windows.Forms.Padding(4);
            this.btSentOTPConfirm.Name = "btSentOTPConfirm";
            this.btSentOTPConfirm.Size = new System.Drawing.Size(185, 28);
            this.btSentOTPConfirm.TabIndex = 24;
            this.btSentOTPConfirm.Text = "ส่งรหัสยืนยันตัวตน";
            this.btSentOTPConfirm.UseVisualStyleBackColor = false;
            this.btSentOTPConfirm.Click += new System.EventHandler(this.btSentOTPConfirm_Click);
            // 
            // txtTelphone
            // 
            this.txtTelphone.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtTelphone.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.RecentlyUsedList;
            this.txtTelphone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txtTelphone.Location = new System.Drawing.Point(295, 236);
            this.txtTelphone.Margin = new System.Windows.Forms.Padding(4);
            this.txtTelphone.Name = "txtTelphone";
            this.txtTelphone.Size = new System.Drawing.Size(215, 22);
            this.txtTelphone.TabIndex = 23;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(315, 154);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(169, 31);
            this.label1.TabIndex = 22;
            this.label1.Text = "ตั้งรหัสผ่านใหม่";
            // 
            // Form05_ForgotPassword01
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btBack);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btSentOTPConfirm);
            this.Controls.Add(this.txtTelphone);
            this.Controls.Add(this.label1);
            this.Name = "Form05_ForgotPassword01";
            this.Text = "Form05_ForgotPassword01";
            this.Load += new System.EventHandler(this.Form05_ForgotPassword01_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btBack;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btSentOTPConfirm;
        private System.Windows.Forms.TextBox txtTelphone;
        private System.Windows.Forms.Label label1;
    }
}