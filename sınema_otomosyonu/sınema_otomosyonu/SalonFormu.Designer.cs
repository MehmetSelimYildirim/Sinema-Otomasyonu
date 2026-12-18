namespace sınema_otomosyonu
{
    partial class SalonFormu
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.salonAdiTextBox = new System.Windows.Forms.TextBox();
            this.koltukSayisiTextBox = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.salonlarDataGridView = new System.Windows.Forms.DataGridView();
            this.salonlistele = new System.Windows.Forms.Button();
            this.biletSatButton_Clickk = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.salonlarDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Georgia", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(216, 32);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(291, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "SALON İŞLEMLERİ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(139, 123);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Salon Adı:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(122, 210);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(148, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "Koltuk Sayısı:";
            // 
            // salonAdiTextBox
            // 
            this.salonAdiTextBox.Location = new System.Drawing.Point(291, 118);
            this.salonAdiTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.salonAdiTextBox.Name = "salonAdiTextBox";
            this.salonAdiTextBox.Size = new System.Drawing.Size(174, 29);
            this.salonAdiTextBox.TabIndex = 3;
            // 
            // koltukSayisiTextBox
            // 
            this.koltukSayisiTextBox.Location = new System.Drawing.Point(291, 206);
            this.koltukSayisiTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.koltukSayisiTextBox.Name = "koltukSayisiTextBox";
            this.koltukSayisiTextBox.Size = new System.Drawing.Size(174, 29);
            this.koltukSayisiTextBox.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(97, 308);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(143, 63);
            this.button1.TabIndex = 5;
            this.button1.Text = "SALON EKLE";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(282, 308);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(143, 63);
            this.button2.TabIndex = 6;
            this.button2.Text = "SALON SİL";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // salonlarDataGridView
            // 
            this.salonlarDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.salonlarDataGridView.Location = new System.Drawing.Point(97, 430);
            this.salonlarDataGridView.Name = "salonlarDataGridView";
            this.salonlarDataGridView.Size = new System.Drawing.Size(449, 193);
            this.salonlarDataGridView.TabIndex = 7;
            this.salonlarDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.salonlarDataGridView_CellContentClick);
            // 
            // salonlistele
            // 
            this.salonlistele.Location = new System.Drawing.Point(454, 308);
            this.salonlistele.Name = "salonlistele";
            this.salonlistele.Size = new System.Drawing.Size(143, 63);
            this.salonlistele.TabIndex = 8;
            this.salonlistele.Text = "SALONLARI LİSTELE";
            this.salonlistele.UseVisualStyleBackColor = true;
            this.salonlistele.Click += new System.EventHandler(this.salonlistele_Click);
            // 
            // biletSatButton_Clickk
            // 
            this.biletSatButton_Clickk.Location = new System.Drawing.Point(521, 154);
            this.biletSatButton_Clickk.Name = "biletSatButton_Clickk";
            this.biletSatButton_Clickk.Size = new System.Drawing.Size(125, 63);
            this.biletSatButton_Clickk.TabIndex = 9;
            this.biletSatButton_Clickk.Text = "button3";
            this.biletSatButton_Clickk.UseVisualStyleBackColor = true;
            this.biletSatButton_Clickk.Click += new System.EventHandler(this.button3_Click);
            // 
            // SalonFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(823, 703);
            this.Controls.Add(this.biletSatButton_Clickk);
            this.Controls.Add(this.salonlistele);
            this.Controls.Add(this.salonlarDataGridView);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.koltukSayisiTextBox);
            this.Controls.Add(this.salonAdiTextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Georgia", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.Name = "SalonFormu";
            this.Text = "Salon";
            ((System.ComponentModel.ISupportInitialize)(this.salonlarDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox salonAdiTextBox;
        private System.Windows.Forms.TextBox koltukSayisiTextBox;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView salonlarDataGridView;
        private System.Windows.Forms.Button salonlistele;
        private System.Windows.Forms.Button biletSatButton_Clickk;
    }
}