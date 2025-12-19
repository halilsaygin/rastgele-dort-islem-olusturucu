namespace RastgeleDortIslemOlusturucu
{
    partial class Form_Carpma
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Carpma));
            label_carpmaYaziBaslik = new Label();
            chbox_sonucGoster = new CheckBox();
            groupBox1 = new GroupBox();
            btn_olustur = new Button();
            grpBox_basamakSayilari = new GroupBox();
            lbl_altCarpanBasamakSayisi = new Label();
            lbl_ustCarpanBasamakSayisi = new Label();
            numUD_altCarpanBasamakSayisi = new NumericUpDown();
            numUD_ustCarpanBasamakSayisi = new NumericUpDown();
            chbox_rastgeleOlustur = new CheckBox();
            lbl_isaret = new Label();
            lbl_cizgi = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            lbl_ustCarpan = new Label();
            lbl_altCarpan = new Label();
            lbl_sonuc = new Label();
            groupBox1.SuspendLayout();
            grpBox_basamakSayilari.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUD_altCarpanBasamakSayisi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numUD_ustCarpanBasamakSayisi).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label_carpmaYaziBaslik
            // 
            label_carpmaYaziBaslik.AutoSize = true;
            label_carpmaYaziBaslik.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_carpmaYaziBaslik.Location = new Point(117, 4);
            label_carpmaYaziBaslik.Margin = new Padding(5, 0, 5, 0);
            label_carpmaYaziBaslik.Name = "label_carpmaYaziBaslik";
            label_carpmaYaziBaslik.Size = new Size(191, 37);
            label_carpmaYaziBaslik.TabIndex = 1;
            label_carpmaYaziBaslik.Text = "Çarpma İşlemi";
            // 
            // chbox_sonucGoster
            // 
            chbox_sonucGoster.AutoSize = true;
            chbox_sonucGoster.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            chbox_sonucGoster.Location = new Point(64, 298);
            chbox_sonucGoster.Margin = new Padding(5, 6, 5, 6);
            chbox_sonucGoster.Name = "chbox_sonucGoster";
            chbox_sonucGoster.Size = new Size(131, 25);
            chbox_sonucGoster.TabIndex = 16;
            chbox_sonucGoster.Text = "Cevabı Göster";
            chbox_sonucGoster.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_olustur);
            groupBox1.Controls.Add(grpBox_basamakSayilari);
            groupBox1.Controls.Add(chbox_rastgeleOlustur);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(198, 56);
            groupBox1.Margin = new Padding(5, 6, 5, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5, 6, 5, 6);
            groupBox1.Size = new Size(219, 271);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "Seçenekleri Ayarla";
            // 
            // btn_olustur
            // 
            btn_olustur.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_olustur.Location = new Point(56, 211);
            btn_olustur.Margin = new Padding(5, 6, 5, 6);
            btn_olustur.Name = "btn_olustur";
            btn_olustur.Size = new Size(109, 42);
            btn_olustur.TabIndex = 5;
            btn_olustur.Text = "Oluştur";
            btn_olustur.UseVisualStyleBackColor = true;
            // 
            // grpBox_basamakSayilari
            // 
            grpBox_basamakSayilari.Controls.Add(lbl_altCarpanBasamakSayisi);
            grpBox_basamakSayilari.Controls.Add(lbl_ustCarpanBasamakSayisi);
            grpBox_basamakSayilari.Controls.Add(numUD_altCarpanBasamakSayisi);
            grpBox_basamakSayilari.Controls.Add(numUD_ustCarpanBasamakSayisi);
            grpBox_basamakSayilari.Location = new Point(16, 33);
            grpBox_basamakSayilari.Margin = new Padding(5, 6, 5, 6);
            grpBox_basamakSayilari.Name = "grpBox_basamakSayilari";
            grpBox_basamakSayilari.Padding = new Padding(5, 3, 5, 3);
            grpBox_basamakSayilari.Size = new Size(188, 130);
            grpBox_basamakSayilari.TabIndex = 4;
            grpBox_basamakSayilari.TabStop = false;
            grpBox_basamakSayilari.Text = "Basamak Sayıları";
            // 
            // lbl_altCarpanBasamakSayisi
            // 
            lbl_altCarpanBasamakSayisi.AutoSize = true;
            lbl_altCarpanBasamakSayisi.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lbl_altCarpanBasamakSayisi.Location = new Point(17, 82);
            lbl_altCarpanBasamakSayisi.Margin = new Padding(5, 0, 5, 0);
            lbl_altCarpanBasamakSayisi.Name = "lbl_altCarpanBasamakSayisi";
            lbl_altCarpanBasamakSayisi.Size = new Size(90, 21);
            lbl_altCarpanBasamakSayisi.TabIndex = 2;
            lbl_altCarpanBasamakSayisi.Text = "Alt Çarpan:";
            lbl_altCarpanBasamakSayisi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_ustCarpanBasamakSayisi
            // 
            lbl_ustCarpanBasamakSayisi.AutoSize = true;
            lbl_ustCarpanBasamakSayisi.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lbl_ustCarpanBasamakSayisi.Location = new Point(15, 37);
            lbl_ustCarpanBasamakSayisi.Margin = new Padding(5, 0, 5, 0);
            lbl_ustCarpanBasamakSayisi.Name = "lbl_ustCarpanBasamakSayisi";
            lbl_ustCarpanBasamakSayisi.Size = new Size(93, 21);
            lbl_ustCarpanBasamakSayisi.TabIndex = 2;
            lbl_ustCarpanBasamakSayisi.Text = "Üst Çarpan:";
            lbl_ustCarpanBasamakSayisi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numUD_altCarpanBasamakSayisi
            // 
            numUD_altCarpanBasamakSayisi.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            numUD_altCarpanBasamakSayisi.Location = new Point(120, 78);
            numUD_altCarpanBasamakSayisi.Margin = new Padding(0, 12, 0, 0);
            numUD_altCarpanBasamakSayisi.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            numUD_altCarpanBasamakSayisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numUD_altCarpanBasamakSayisi.Name = "numUD_altCarpanBasamakSayisi";
            numUD_altCarpanBasamakSayisi.Size = new Size(48, 35);
            numUD_altCarpanBasamakSayisi.TabIndex = 1;
            numUD_altCarpanBasamakSayisi.TextAlign = HorizontalAlignment.Center;
            numUD_altCarpanBasamakSayisi.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // numUD_ustCarpanBasamakSayisi
            // 
            numUD_ustCarpanBasamakSayisi.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            numUD_ustCarpanBasamakSayisi.Location = new Point(120, 33);
            numUD_ustCarpanBasamakSayisi.Margin = new Padding(0, 12, 0, 0);
            numUD_ustCarpanBasamakSayisi.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            numUD_ustCarpanBasamakSayisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numUD_ustCarpanBasamakSayisi.Name = "numUD_ustCarpanBasamakSayisi";
            numUD_ustCarpanBasamakSayisi.Size = new Size(48, 35);
            numUD_ustCarpanBasamakSayisi.TabIndex = 1;
            numUD_ustCarpanBasamakSayisi.TextAlign = HorizontalAlignment.Center;
            numUD_ustCarpanBasamakSayisi.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // chbox_rastgeleOlustur
            // 
            chbox_rastgeleOlustur.AutoSize = true;
            chbox_rastgeleOlustur.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            chbox_rastgeleOlustur.Location = new Point(36, 174);
            chbox_rastgeleOlustur.Margin = new Padding(5, 6, 5, 6);
            chbox_rastgeleOlustur.Name = "chbox_rastgeleOlustur";
            chbox_rastgeleOlustur.Size = new Size(149, 25);
            chbox_rastgeleOlustur.TabIndex = 6;
            chbox_rastgeleOlustur.Text = "Rastgele Oluştur";
            chbox_rastgeleOlustur.UseVisualStyleBackColor = true;
            // 
            // lbl_isaret
            // 
            lbl_isaret.Font = new Font("Arial Black", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_isaret.Location = new Point(25, 133);
            lbl_isaret.Margin = new Padding(5, 0, 5, 0);
            lbl_isaret.Name = "lbl_isaret";
            lbl_isaret.Size = new Size(35, 41);
            lbl_isaret.TabIndex = 14;
            lbl_isaret.Text = "x";
            // 
            // lbl_cizgi
            // 
            lbl_cizgi.Image = (Image)resources.GetObject("lbl_cizgi.Image");
            lbl_cizgi.Location = new Point(25, 168);
            lbl_cizgi.Margin = new Padding(5, 0, 5, 0);
            lbl_cizgi.Name = "lbl_cizgi";
            lbl_cizgi.Size = new Size(146, 25);
            lbl_cizgi.TabIndex = 13;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(lbl_ustCarpan);
            flowLayoutPanel1.Controls.Add(lbl_altCarpan);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(81, 79);
            flowLayoutPanel1.Margin = new Padding(5, 6, 5, 6);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(90, 95);
            flowLayoutPanel1.TabIndex = 12;
            // 
            // lbl_ustCarpan
            // 
            lbl_ustCarpan.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_ustCarpan.Location = new Point(5, 0);
            lbl_ustCarpan.Margin = new Padding(5, 0, 5, 0);
            lbl_ustCarpan.Name = "lbl_ustCarpan";
            lbl_ustCarpan.Size = new Size(78, 45);
            lbl_ustCarpan.TabIndex = 0;
            lbl_ustCarpan.Text = "999";
            lbl_ustCarpan.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lbl_altCarpan
            // 
            lbl_altCarpan.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_altCarpan.Location = new Point(5, 45);
            lbl_altCarpan.Margin = new Padding(5, 0, 5, 0);
            lbl_altCarpan.Name = "lbl_altCarpan";
            lbl_altCarpan.Size = new Size(78, 45);
            lbl_altCarpan.TabIndex = 0;
            lbl_altCarpan.Text = "999";
            lbl_altCarpan.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lbl_sonuc
            // 
            lbl_sonuc.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_sonuc.Location = new Point(25, 184);
            lbl_sonuc.Margin = new Padding(8, 10, 8, 10);
            lbl_sonuc.Name = "lbl_sonuc";
            lbl_sonuc.Size = new Size(142, 46);
            lbl_sonuc.TabIndex = 11;
            lbl_sonuc.Text = "999999";
            lbl_sonuc.TextAlign = ContentAlignment.MiddleRight;
            lbl_sonuc.Visible = false;
            // 
            // Form_Carpma
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            ClientSize = new Size(431, 340);
            Controls.Add(chbox_sonucGoster);
            Controls.Add(groupBox1);
            Controls.Add(lbl_isaret);
            Controls.Add(lbl_cizgi);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(lbl_sonuc);
            Controls.Add(label_carpmaYaziBaslik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            Name = "Form_Carpma";
            Text = "Çarpma İşlemi";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            grpBox_basamakSayilari.ResumeLayout(false);
            grpBox_basamakSayilari.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUD_altCarpanBasamakSayisi).EndInit();
            ((System.ComponentModel.ISupportInitialize)numUD_ustCarpanBasamakSayisi).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_carpmaYaziBaslik;
        private System.Windows.Forms.CheckBox chbox_sonucGoster;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_olustur;
        private System.Windows.Forms.GroupBox grpBox_basamakSayilari;
        private System.Windows.Forms.Label lbl_altCarpanBasamakSayisi;
        private System.Windows.Forms.Label lbl_ustCarpanBasamakSayisi;
        private System.Windows.Forms.NumericUpDown numUD_altCarpanBasamakSayisi;
        private System.Windows.Forms.NumericUpDown numUD_ustCarpanBasamakSayisi;
        private System.Windows.Forms.CheckBox chbox_rastgeleOlustur;
        private System.Windows.Forms.Label lbl_isaret;
        private System.Windows.Forms.Label lbl_cizgi;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label lbl_ustCarpan;
        private System.Windows.Forms.Label lbl_altCarpan;
        private System.Windows.Forms.Label lbl_sonuc;
    }
}