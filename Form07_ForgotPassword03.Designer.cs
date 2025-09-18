namespace Project_Ruay_Ruay_Ruay
{
    partial class Form07_ForgotPassword03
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
            this.btBack = new System.Windows.Forms.Button();
            this.btConfirm = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSetPasswd2 = new System.Windows.Forms.TextBox();
            this.txtSetPasswd1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btBack
            // 
            this.btBack.Location = new System.Drawing.Point(13, 13);
            this.btBack.Margin = new System.Windows.Forms.Padding(4);
            this.btBack.Name = "btBack";
            this.btBack.Size = new System.Drawing.Size(131, 28);
            this.btBack.TabIndex = 29;
            this.btBack.Text = "กลับไปที่เดิม";
            this.btBack.UseVisualStyleBackColor = true;
            this.btBack.Click += new System.EventHandler(this.btBack_Click);
            // 
            // btConfirm
            // 
            this.btConfirm.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btConfirm.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btConfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btConfirm.Location = new System.Drawing.Point(337, 264);
            this.btConfirm.Margin = new System.Windows.Forms.Padding(4);
            this.btConfirm.Name = "btConfirm";
            this.btConfirm.Size = new System.Drawing.Size(107, 28);
            this.btConfirm.TabIndex = 28;
            this.btConfirm.Text = "ยืนยัน";
            this.btConfirm.UseVisualStyleBackColor = false;
            this.btConfirm.Click += new System.EventHandler(this.btConfirm_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(134, 208);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 18);
            this.label2.TabIndex = 27;
            this.label2.Text = "ยืนยันรหัสผ่านอีกครั้ง :";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(191, 158);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 18);
            this.label1.TabIndex = 26;
            this.label1.Text = "ตั้งรหัสผ่าน :";
            // 
            // txtSetPasswd2
            // 
            this.txtSetPasswd2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtSetPasswd2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txtSetPasswd2.Location = new System.Drawing.Point(281, 208);
            this.txtSetPasswd2.Margin = new System.Windows.Forms.Padding(4);
            this.txtSetPasswd2.Name = "txtSetPasswd2";
            this.txtSetPasswd2.Size = new System.Drawing.Size(220, 22);
            this.txtSetPasswd2.TabIndex = 25;
            // 
            // txtSetPasswd1
            // 
            this.txtSetPasswd1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtSetPasswd1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txtSetPasswd1.Location = new System.Drawing.Point(281, 155);
            this.txtSetPasswd1.Margin = new System.Windows.Forms.Padding(4);
            this.txtSetPasswd1.Name = "txtSetPasswd1";
            this.txtSetPasswd1.Size = new System.Drawing.Size(220, 22);
            this.txtSetPasswd1.TabIndex = 24;
            // 
            // Form07_ForgotPassword03
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btBack);
            this.Controls.Add(this.btConfirm);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSetPasswd2);
            this.Controls.Add(this.txtSetPasswd1);
            this.Name = "Form07_ForgotPassword03";
            this.Text = "Form07_ForgotPassword03";
            this.Load += new System.EventHandler(this.Form07_ForgotPassword03_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btBack;
        private System.Windows.Forms.Button btConfirm;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSetPasswd2;
        private System.Windows.Forms.TextBox txtSetPasswd1;
    }
}