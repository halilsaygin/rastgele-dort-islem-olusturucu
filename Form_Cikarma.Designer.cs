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
            this.label_cikarmaYaziBaslik = new System.Windows.Forms.Label();
            this.lbl_isaret = new System.Windows.Forms.Label();
            this.lbl_cizgi = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.lbl_cikan = new System.Windows.Forms.Label();
            this.lbl_sonuc = new System.Windows.Forms.Label();
            this.lbl_eksilen = new System.Windows.Forms.Label();
            this.chbox_sonucGoster = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chbox_rastgeleOlustur = new System.Windows.Forms.CheckBox();
            this.btn_olustur = new System.Windows.Forms.Button();
            this.numUD_eksilenBasamakSayisi = new System.Windows.Forms.NumericUpDown();
            this.numUD_cikanBasamakSayisi = new System.Windows.Forms.NumericUpDown();
            this.grpBox_basamakSayilari = new System.Windows.Forms.GroupBox();
            this.lbl_eksilenBasamakSayisi = new System.Windows.Forms.Label();
            this.lbl_cikanBasamakSayisi = new System.Windows.Forms.Label();
            this.flowLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUD_eksilenBasamakSayisi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUD_cikanBasamakSayisi)).BeginInit();
            this.grpBox_basamakSayilari.SuspendLayout();
            this.SuspendLayout();
            // 
            // label_cikarmaYaziBaslik
            // 
            this.label_cikarmaYaziBaslik.AutoSize = true;
            this.label_cikarmaYaziBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_cikarmaYaziBaslik.Location = new System.Drawing.Point(182, 17);
            this.label_cikarmaYaziBaslik.Name = "label_cikarmaYaziBaslik";
            this.label_cikarmaYaziBaslik.Size = new System.Drawing.Size(196, 37);
            this.label_cikarmaYaziBaslik.TabIndex = 1;
            this.label_cikarmaYaziBaslik.Text = "Çıkarma İşlemi";
            // 
            // lbl_isaret
            // 
            this.lbl_isaret.AutoSize = true;
            this.lbl_isaret.Font = new System.Drawing.Font("Arial Black", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_isaret.Location = new System.Drawing.Point(19, 151);
            this.lbl_isaret.Name = "lbl_isaret";
            this.lbl_isaret.Size = new System.Drawing.Size(44, 38);
            this.lbl_isaret.TabIndex = 8;
            this.lbl_isaret.Text = "—";
            // 
            // lbl_cizgi
            // 
            this.lbl_cizgi.Image = ((System.Drawing.Image)(resources.GetObject("lbl_cizgi.Image")));
            this.lbl_cizgi.Location = new System.Drawing.Point(15, 186);
            this.lbl_cizgi.Name = "lbl_cizgi";
            this.lbl_cizgi.Size = new System.Drawing.Size(246, 23);
            this.lbl_cizgi.TabIndex = 7;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.lbl_eksilen);
            this.flowLayoutPanel1.Controls.Add(this.lbl_cikan);
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(81, 86);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(180, 100);
            this.flowLayoutPanel1.TabIndex = 6;
            // 
            // lbl_cikan
            // 
            this.lbl_cikan.Font = new System.Drawing.Font("Segoe UI Semibold", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_cikan.Location = new System.Drawing.Point(5, 50);
            this.lbl_cikan.Margin = new System.Windows.Forms.Padding(5, 0, 5, 5);
            this.lbl_cikan.Name = "lbl_cikan";
            this.lbl_cikan.Size = new System.Drawing.Size(172, 45);
            this.lbl_cikan.TabIndex = 0;
            this.lbl_cikan.Text = "99999";
            this.lbl_cikan.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbl_sonuc
            // 
            this.lbl_sonuc.Font = new System.Drawing.Font("Segoe UI Semibold", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sonuc.Location = new System.Drawing.Point(17, 208);
            this.lbl_sonuc.Margin = new System.Windows.Forms.Padding(5);
            this.lbl_sonuc.Name = "lbl_sonuc";
            this.lbl_sonuc.Size = new System.Drawing.Size(238, 45);
            this.lbl_sonuc.TabIndex = 5;
            this.lbl_sonuc.Text = "99999";
            this.lbl_sonuc.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_eksilen
            // 
            this.lbl_eksilen.Font = new System.Drawing.Font("Segoe UI Semibold", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_eksilen.Location = new System.Drawing.Point(5, 5);
            this.lbl_eksilen.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_eksilen.Name = "lbl_eksilen";
            this.lbl_eksilen.Size = new System.Drawing.Size(172, 45);
            this.lbl_eksilen.TabIndex = 0;
            this.lbl_eksilen.Text = "99999";
            this.lbl_eksilen.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // chbox_sonucGoster
            // 
            this.chbox_sonucGoster.AutoSize = true;
            this.chbox_sonucGoster.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chbox_sonucGoster.Location = new System.Drawing.Point(305, 344);
            this.chbox_sonucGoster.Name = "chbox_sonucGoster";
            this.chbox_sonucGoster.Size = new System.Drawing.Size(150, 29);
            this.chbox_sonucGoster.TabIndex = 10;
            this.chbox_sonucGoster.Text = "Cevabı Göster";
            this.chbox_sonucGoster.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_olustur);
            this.groupBox1.Controls.Add(this.grpBox_basamakSayilari);
            this.groupBox1.Controls.Add(this.chbox_rastgeleOlustur);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(305, 73);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(203, 253);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Seçenekleri Ayarla";
            // 
            // chbox_rastgeleOlustur
            // 
            this.chbox_rastgeleOlustur.AutoSize = true;
            this.chbox_rastgeleOlustur.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chbox_rastgeleOlustur.Location = new System.Drawing.Point(12, 167);
            this.chbox_rastgeleOlustur.Name = "chbox_rastgeleOlustur";
            this.chbox_rastgeleOlustur.Size = new System.Drawing.Size(172, 29);
            this.chbox_rastgeleOlustur.TabIndex = 6;
            this.chbox_rastgeleOlustur.Text = "Rastgele Oluştur";
            this.chbox_rastgeleOlustur.UseVisualStyleBackColor = true;
            // 
            // btn_olustur
            // 
            this.btn_olustur.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_olustur.Location = new System.Drawing.Point(51, 205);
            this.btn_olustur.Name = "btn_olustur";
            this.btn_olustur.Size = new System.Drawing.Size(94, 37);
            this.btn_olustur.TabIndex = 5;
            this.btn_olustur.Text = "Oluştur";
            this.btn_olustur.UseVisualStyleBackColor = true;
            // 
            // numUD_eksilenBasamakSayisi
            // 
            this.numUD_eksilenBasamakSayisi.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numUD_eksilenBasamakSayisi.Location = new System.Drawing.Point(93, 31);
            this.numUD_eksilenBasamakSayisi.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.numUD_eksilenBasamakSayisi.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numUD_eksilenBasamakSayisi.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numUD_eksilenBasamakSayisi.Name = "numUD_eksilenBasamakSayisi";
            this.numUD_eksilenBasamakSayisi.Size = new System.Drawing.Size(42, 35);
            this.numUD_eksilenBasamakSayisi.TabIndex = 1;
            this.numUD_eksilenBasamakSayisi.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numUD_eksilenBasamakSayisi.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // numUD_cikanBasamakSayisi
            // 
            this.numUD_cikanBasamakSayisi.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numUD_cikanBasamakSayisi.Location = new System.Drawing.Point(93, 72);
            this.numUD_cikanBasamakSayisi.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.numUD_cikanBasamakSayisi.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numUD_cikanBasamakSayisi.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numUD_cikanBasamakSayisi.Name = "numUD_cikanBasamakSayisi";
            this.numUD_cikanBasamakSayisi.Size = new System.Drawing.Size(42, 35);
            this.numUD_cikanBasamakSayisi.TabIndex = 1;
            this.numUD_cikanBasamakSayisi.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numUD_cikanBasamakSayisi.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // grpBox_basamakSayilari
            // 
            this.grpBox_basamakSayilari.Controls.Add(this.lbl_cikanBasamakSayisi);
            this.grpBox_basamakSayilari.Controls.Add(this.lbl_eksilenBasamakSayisi);
            this.grpBox_basamakSayilari.Controls.Add(this.numUD_cikanBasamakSayisi);
            this.grpBox_basamakSayilari.Controls.Add(this.numUD_eksilenBasamakSayisi);
            this.grpBox_basamakSayilari.Location = new System.Drawing.Point(17, 40);
            this.grpBox_basamakSayilari.Name = "grpBox_basamakSayilari";
            this.grpBox_basamakSayilari.Size = new System.Drawing.Size(163, 118);
            this.grpBox_basamakSayilari.TabIndex = 4;
            this.grpBox_basamakSayilari.TabStop = false;
            this.grpBox_basamakSayilari.Text = "Basamak Sayıları";
            // 
            // lbl_eksilenBasamakSayisi
            // 
            this.lbl_eksilenBasamakSayisi.AutoSize = true;
            this.lbl_eksilenBasamakSayisi.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_eksilenBasamakSayisi.Location = new System.Drawing.Point(12, 34);
            this.lbl_eksilenBasamakSayisi.Name = "lbl_eksilenBasamakSayisi";
            this.lbl_eksilenBasamakSayisi.Size = new System.Drawing.Size(76, 25);
            this.lbl_eksilenBasamakSayisi.TabIndex = 2;
            this.lbl_eksilenBasamakSayisi.Text = "Eksilen:";
            this.lbl_eksilenBasamakSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_cikanBasamakSayisi
            // 
            this.lbl_cikanBasamakSayisi.AutoSize = true;
            this.lbl_cikanBasamakSayisi.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_cikanBasamakSayisi.Location = new System.Drawing.Point(12, 78);
            this.lbl_cikanBasamakSayisi.Name = "lbl_cikanBasamakSayisi";
            this.lbl_cikanBasamakSayisi.Size = new System.Drawing.Size(65, 25);
            this.lbl_cikanBasamakSayisi.TabIndex = 2;
            this.lbl_cikanBasamakSayisi.Text = "Çıkan:";
            this.lbl_cikanBasamakSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form_Cikarma
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(539, 396);
            this.Controls.Add(this.chbox_sonucGoster);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lbl_isaret);
            this.Controls.Add(this.lbl_cizgi);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.lbl_sonuc);
            this.Controls.Add(this.label_cikarmaYaziBaslik);
            this.Name = "Form_Cikarma";
            this.Text = "Form_Cikarma";
            this.flowLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUD_eksilenBasamakSayisi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUD_cikanBasamakSayisi)).EndInit();
            this.grpBox_basamakSayilari.ResumeLayout(false);
            this.grpBox_basamakSayilari.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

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