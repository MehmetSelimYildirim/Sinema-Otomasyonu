namespace sınema_otomosyonu
{
    partial class AnaMenuFormu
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
            this.filmIslemleriButton = new System.Windows.Forms.Button();
            this.salonIslemleriButton = new System.Windows.Forms.Button();
            this.cikisYapButton = new System.Windows.Forms.Button();
            this.seansIslemleriButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Georgia", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(170, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(364, 50);
            this.label1.TabIndex = 0;
            this.label1.Text = "🎬 SELİM SİNEMA   -ANA MENÜ\r\n\r\n";
            // 
            // filmIslemleriButton
            // 
            this.filmIslemleriButton.Location = new System.Drawing.Point(125, 100);
            this.filmIslemleriButton.Name = "filmIslemleriButton";
            this.filmIslemleriButton.Size = new System.Drawing.Size(162, 34);
            this.filmIslemleriButton.TabIndex = 1;
            this.filmIslemleriButton.Text = "🎬 Film İşlemleri";
            this.filmIslemleriButton.UseVisualStyleBackColor = true;
            this.filmIslemleriButton.Click += new System.EventHandler(this.filmIslemleriButton_Click);
            // 
            // salonIslemleriButton
            // 
            this.salonIslemleriButton.Location = new System.Drawing.Point(417, 100);
            this.salonIslemleriButton.Name = "salonIslemleriButton";
            this.salonIslemleriButton.Size = new System.Drawing.Size(162, 34);
            this.salonIslemleriButton.TabIndex = 2;
            this.salonIslemleriButton.Text = "🏢 Salon İşlemleri";
            this.salonIslemleriButton.UseVisualStyleBackColor = true;
            this.salonIslemleriButton.Click += new System.EventHandler(this.salonIslemleriButton_Click);
            // 
            // cikisYapButton
            // 
            this.cikisYapButton.Image = global::sınema_otomosyonu.Properties.Resources.çarpı;
            this.cikisYapButton.Location = new System.Drawing.Point(271, 263);
            this.cikisYapButton.Name = "cikisYapButton";
            this.cikisYapButton.Size = new System.Drawing.Size(162, 69);
            this.cikisYapButton.TabIndex = 7;
            this.cikisYapButton.Text = "🚪 Çıkış Yap";
            this.cikisYapButton.UseVisualStyleBackColor = true;
            this.cikisYapButton.Click += new System.EventHandler(this.cikisYapButton_Click);
            // 
            // seansIslemleriButton
            // 
            this.seansIslemleriButton.Location = new System.Drawing.Point(271, 159);
            this.seansIslemleriButton.Name = "seansIslemleriButton";
            this.seansIslemleriButton.Size = new System.Drawing.Size(162, 34);
            this.seansIslemleriButton.TabIndex = 3;
            this.seansIslemleriButton.Text = "🕐 Seans İşlemleri";
            this.seansIslemleriButton.UseVisualStyleBackColor = true;
            this.seansIslemleriButton.Click += new System.EventHandler(this.seansIslemleriButton_Click);
            // 
            // AnaMenuFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(738, 387);
            this.Controls.Add(this.cikisYapButton);
            this.Controls.Add(this.seansIslemleriButton);
            this.Controls.Add(this.salonIslemleriButton);
            this.Controls.Add(this.filmIslemleriButton);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Georgia", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AnaMenuFormu";
            this.Text = "AnaMenuFormu";
            this.Load += new System.EventHandler(this.AnaMenuFormu_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button filmIslemleriButton;
        private System.Windows.Forms.Button salonIslemleriButton;
        private System.Windows.Forms.Button cikisYapButton;
        private System.Windows.Forms.Button seansIslemleriButton;
    }
}