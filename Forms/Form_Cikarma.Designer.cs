namespace RastgeleDortIslemOlusturucu
{
    partial class Form_Cikarma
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Cikarma));
            label_cikarmaYaziBaslik = new Label();
            lbl_isaret = new Label();
            lbl_cizgi = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            lbl_eksilen = new Label();
            lbl_cikan = new Label();
            lbl_sonuc = new Label();
            chbox_sonucGoster = new CheckBox();
            groupBox1 = new GroupBox();
            btn_olustur = new Button();
            grpBox_basamakSayilari = new GroupBox();
            lbl_cikanBasamakSayisi = new Label();
            lbl_eksilenBasamakSayisi = new Label();
            numUD_cikanBasamakSayisi = new NumericUpDown();
            numUD_eksilenBasamakSayisi = new NumericUpDown();
            chbox_rastgeleOlustur = new CheckBox();
            flowLayoutPanel1.SuspendLayout();
            groupBox1.SuspendLayout();
            grpBox_basamakSayilari.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUD_cikanBasamakSayisi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numUD_eksilenBasamakSayisi).BeginInit();
            SuspendLayout();
            // 
            // label_cikarmaYaziBaslik
            // 
            label_cikarmaYaziBaslik.AutoSize = true;
            label_cikarmaYaziBaslik.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_cikarmaYaziBaslik.Location = new Point(132, 6);
            label_cikarmaYaziBaslik.Margin = new Padding(5, 0, 5, 0);
            label_cikarmaYaziBaslik.Name = "label_cikarmaYaziBaslik";
            label_cikarmaYaziBaslik.Size = new Size(196, 37);
            label_cikarmaYaziBaslik.TabIndex = 1;
            label_cikarmaYaziBaslik.Text = "Çıkarma İşlemi";
            // 
            // lbl_isaret
            // 
            lbl_isaret.Font = new Font("Arial Black", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_isaret.Location = new Point(38, 180);
            lbl_isaret.Margin = new Padding(0);
            lbl_isaret.Name = "lbl_isaret";
            lbl_isaret.Size = new Size(35, 40);
            lbl_isaret.TabIndex = 8;
            lbl_isaret.Text = "—";
            // 
            // lbl_cizgi
            // 
            lbl_cizgi.Image = (Image)resources.GetObject("lbl_cizgi.Image");
            lbl_cizgi.Location = new Point(20, 212);
            lbl_cizgi.Margin = new Padding(5, 0, 5, 0);
            lbl_cizgi.Name = "lbl_cizgi";
            lbl_cizgi.Size = new Size(223, 30);
            lbl_cizgi.TabIndex = 7;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.Controls.Add(lbl_eksilen);
            flowLayoutPanel1.Controls.Add(lbl_cikan);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(88, 111);
            flowLayoutPanel1.Margin = new Padding(0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(155, 109);
            flowLayoutPanel1.TabIndex = 6;
            // 
            // lbl_eksilen
            // 
            lbl_eksilen.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_eksilen.Location = new Point(8, 8);
            lbl_eksilen.Margin = new Padding(8, 8, 8, 0);
            lbl_eksilen.Name = "lbl_eksilen";
            lbl_eksilen.Size = new Size(139, 45);
            lbl_eksilen.TabIndex = 0;
            lbl_eksilen.Text = "999999";
            lbl_eksilen.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lbl_cikan
            // 
            lbl_cikan.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_cikan.Location = new Point(8, 53);
            lbl_cikan.Margin = new Padding(8, 0, 8, 0);
            lbl_cikan.Name = "lbl_cikan";
            lbl_cikan.Size = new Size(136, 44);
            lbl_cikan.TabIndex = 1;
            lbl_cikan.Text = "999999";
            lbl_cikan.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lbl_sonuc
            // 
            lbl_sonuc.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_sonuc.Location = new Point(80, 230);
            lbl_sonuc.Margin = new Padding(8, 10, 8, 10);
            lbl_sonuc.Name = "lbl_sonuc";
            lbl_sonuc.Size = new Size(155, 46);
            lbl_sonuc.TabIndex = 5;
            lbl_sonuc.Text = "999999";
            lbl_sonuc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // chbox_sonucGoster
            // 
            chbox_sonucGoster.AutoSize = true;
            chbox_sonucGoster.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 162);
            chbox_sonucGoster.Location = new Point(144, 318);
            chbox_sonucGoster.Margin = new Padding(5, 6, 5, 6);
            chbox_sonucGoster.Name = "chbox_sonucGoster";
            chbox_sonucGoster.Size = new Size(122, 24);
            chbox_sonucGoster.TabIndex = 10;
            chbox_sonucGoster.Text = "Cevabı Göster";
            chbox_sonucGoster.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_olustur);
            groupBox1.Controls.Add(grpBox_basamakSayilari);
            groupBox1.Controls.Add(chbox_rastgeleOlustur);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(271, 62);
            groupBox1.Margin = new Padding(5, 6, 5, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5, 6, 5, 6);
            groupBox1.Size = new Size(190, 284);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Seçenekleri Ayarla";
            // 
            // btn_olustur
            // 
            btn_olustur.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_olustur.Location = new Point(47, 226);
            btn_olustur.Margin = new Padding(5, 6, 5, 6);
            btn_olustur.Name = "btn_olustur";
            btn_olustur.Size = new Size(94, 42);
            btn_olustur.TabIndex = 5;
            btn_olustur.Text = "Oluştur";
            btn_olustur.UseVisualStyleBackColor = true;
            // 
            // grpBox_basamakSayilari
            // 
            grpBox_basamakSayilari.Controls.Add(lbl_cikanBasamakSayisi);
            grpBox_basamakSayilari.Controls.Add(lbl_eksilenBasamakSayisi);
            grpBox_basamakSayilari.Controls.Add(numUD_cikanBasamakSayisi);
            grpBox_basamakSayilari.Controls.Add(numUD_eksilenBasamakSayisi);
            grpBox_basamakSayilari.Location = new Point(10, 29);
            grpBox_basamakSayilari.Margin = new Padding(5, 6, 5, 6);
            grpBox_basamakSayilari.Name = "grpBox_basamakSayilari";
            grpBox_basamakSayilari.Padding = new Padding(5, 6, 5, 6);
            grpBox_basamakSayilari.Size = new Size(159, 146);
            grpBox_basamakSayilari.TabIndex = 4;
            grpBox_basamakSayilari.TabStop = false;
            grpBox_basamakSayilari.Text = "Basamak Sayıları";
            // 
            // lbl_cikanBasamakSayisi
            // 
            lbl_cikanBasamakSayisi.AutoSize = true;
            lbl_cikanBasamakSayisi.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_cikanBasamakSayisi.Location = new Point(16, 97);
            lbl_cikanBasamakSayisi.Margin = new Padding(5, 0, 5, 0);
            lbl_cikanBasamakSayisi.Name = "lbl_cikanBasamakSayisi";
            lbl_cikanBasamakSayisi.Size = new Size(53, 21);
            lbl_cikanBasamakSayisi.TabIndex = 2;
            lbl_cikanBasamakSayisi.Text = "Çıkan:";
            lbl_cikanBasamakSayisi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_eksilenBasamakSayisi
            // 
            lbl_eksilenBasamakSayisi.AutoSize = true;
            lbl_eksilenBasamakSayisi.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_eksilenBasamakSayisi.Location = new Point(10, 44);
            lbl_eksilenBasamakSayisi.Margin = new Padding(5, 0, 5, 0);
            lbl_eksilenBasamakSayisi.Name = "lbl_eksilenBasamakSayisi";
            lbl_eksilenBasamakSayisi.Size = new Size(63, 21);
            lbl_eksilenBasamakSayisi.TabIndex = 2;
            lbl_eksilenBasamakSayisi.Text = "Eksilen:";
            lbl_eksilenBasamakSayisi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numUD_cikanBasamakSayisi
            // 
            numUD_cikanBasamakSayisi.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            numUD_cikanBasamakSayisi.Location = new Point(78, 92);
            numUD_cikanBasamakSayisi.Margin = new Padding(0, 12, 0, 0);
            numUD_cikanBasamakSayisi.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            numUD_cikanBasamakSayisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numUD_cikanBasamakSayisi.Name = "numUD_cikanBasamakSayisi";
            numUD_cikanBasamakSayisi.Size = new Size(53, 35);
            numUD_cikanBasamakSayisi.TabIndex = 1;
            numUD_cikanBasamakSayisi.TextAlign = HorizontalAlignment.Center;
            numUD_cikanBasamakSayisi.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // numUD_eksilenBasamakSayisi
            // 
            numUD_eksilenBasamakSayisi.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            numUD_eksilenBasamakSayisi.Location = new Point(78, 40);
            numUD_eksilenBasamakSayisi.Margin = new Padding(0, 12, 0, 0);
            numUD_eksilenBasamakSayisi.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            numUD_eksilenBasamakSayisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numUD_eksilenBasamakSayisi.Name = "numUD_eksilenBasamakSayisi";
            numUD_eksilenBasamakSayisi.Size = new Size(53, 35);
            numUD_eksilenBasamakSayisi.TabIndex = 1;
            numUD_eksilenBasamakSayisi.TextAlign = HorizontalAlignment.Center;
            numUD_eksilenBasamakSayisi.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // chbox_rastgeleOlustur
            // 
            chbox_rastgeleOlustur.AutoSize = true;
            chbox_rastgeleOlustur.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            chbox_rastgeleOlustur.Location = new Point(20, 187);
            chbox_rastgeleOlustur.Margin = new Padding(5, 6, 5, 6);
            chbox_rastgeleOlustur.Name = "chbox_rastgeleOlustur";
            chbox_rastgeleOlustur.Size = new Size(149, 25);
            chbox_rastgeleOlustur.TabIndex = 6;
            chbox_rastgeleOlustur.Text = "Rastgele Oluştur";
            chbox_rastgeleOlustur.UseVisualStyleBackColor = true;
            // 
            // Form_Cikarma
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            ClientSize = new Size(478, 362);
            Controls.Add(chbox_sonucGoster);
            Controls.Add(groupBox1);
            Controls.Add(lbl_isaret);
            Controls.Add(lbl_cizgi);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(lbl_sonuc);
            Controls.Add(label_cikarmaYaziBaslik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            Name = "Form_Cikarma";
            Text = "Çıkarma İşlemi";
            flowLayoutPanel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            grpBox_basamakSayilari.ResumeLayout(false);
            grpBox_basamakSayilari.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUD_cikanBasamakSayisi).EndInit();
            ((System.ComponentModel.ISupportInitialize)numUD_eksilenBasamakSayisi).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_cikarmaYaziBaslik;
        private System.Windows.Forms.Label lbl_isaret;
        private System.Windows.Forms.Label lbl_cizgi;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label lbl_cikan;
        private System.Windows.Forms.Label lbl_sonuc;
        private System.Windows.Forms.Label lbl_eksilen;
        private System.Windows.Forms.CheckBox chbox_sonucGoster;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chbox_rastgeleOlustur;
        private System.Windows.Forms.Button btn_olustur;
        private System.Windows.Forms.GroupBox grpBox_basamakSayilari;
        private System.Windows.Forms.NumericUpDown numUD_cikanBasamakSayisi;
        private System.Windows.Forms.NumericUpDown numUD_eksilenBasamakSayisi;
        private System.Windows.Forms.Label lbl_cikanBasamakSayisi;
        private System.Windows.Forms.Label lbl_eksilenBasamakSayisi;
    }
}