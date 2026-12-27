namespace CurrencyConverterApp.Forms
{
    partial class HomePage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblAbout = new System.Windows.Forms.Label();
            this.lblFeatures = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWelcome.Location = new System.Drawing.Point(176, 90);
            this.lblWelcome.Size = new System.Drawing.Size(600, 40);
            this.lblWelcome.Text = "مرحباً بك في نظام تحويل العملات";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWelcome.Font = new System.Drawing.Font("Tahoma", 14F);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.TabIndex = 0;
            // 
            // lblAbout
            // 
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAbout.Location = new System.Drawing.Point(176, 140);
            this.lblAbout.Size = new System.Drawing.Size(600, 30);
            this.lblAbout.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";
            this.lblAbout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAbout.Name = "lblAbout";
            this.lblAbout.TabIndex = 1;
            // 
            // lblFeatures
            // 
            this.lblFeatures.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFeatures.Location = new System.Drawing.Point(176, 185);
            this.lblFeatures.Size = new System.Drawing.Size(600, 120);
            this.lblFeatures.Text = "أسعار العملات: استعراض الأسعار حسب التاريخ واستيراد ملفات JSON\r\nتحويل العملات: التحويل بين أي عملتين بأحدث الأسعار\r\nالمفضلة: أزواج العملات المحفوظة مؤقتاً\r\nالتحليل التاريخي: رسم بياني وإحصاءات مقابل الدولار";
            this.lblFeatures.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFeatures.Name = "lblFeatures";
            this.lblFeatures.TabIndex = 2;
            // 
            // lblHint
            // 
            this.lblHint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHint.Location = new System.Drawing.Point(176, 320);
            this.lblHint.Size = new System.Drawing.Size(600, 30);
            this.lblHint.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 3;
            // 
            // HomePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblAbout);
            this.Controls.Add(this.lblFeatures);
            this.Controls.Add(this.lblHint);
            this.Name = "HomePage";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.Label lblFeatures;
        private System.Windows.Forms.Label lblHint;
    }
}
