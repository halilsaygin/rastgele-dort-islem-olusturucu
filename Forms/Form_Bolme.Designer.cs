namespace RastgeleDortIslemOlusturucu
{
    partial class Form_Bolme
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Bolme));
            label_bolmeYaziBaslik = new Label();
            picbox_bolme = new PictureBox();
            lbl_bolunen = new Label();
            lbl_bolen = new Label();
            lbl_bolum = new Label();
            lbl_kalan = new Label();
            groupBox1 = new GroupBox();
            btn_olustur = new Button();
            grpbx_kalanSecimi = new GroupBox();
            rdbtn_kalansiz = new RadioButton();
            rdbtn_kalanli = new RadioButton();
            grpBox_basamakSayilari = new GroupBox();
            lbl_altCarpanBasamakSayisi = new Label();
            lbl_bolunenBasamakSayisi = new Label();
            numUD_bolenBasamakSayisi = new NumericUpDown();
            numUD_bolunenBasamakSayisi = new NumericUpDown();
            chbox_rastgeleOlustur = new CheckBox();
            grpbx_cevapGoster = new GroupBox();
            chbox_kalan_cevapGoster = new CheckBox();
            chbox_bolen_cevapGoster = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)picbox_bolme).BeginInit();
            groupBox1.SuspendLayout();
            grpbx_kalanSecimi.SuspendLayout();
            grpBox_basamakSayilari.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUD_bolenBasamakSayisi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numUD_bolunenBasamakSayisi).BeginInit();
            grpbx_cevapGoster.SuspendLayout();
            SuspendLayout();
            // 
            // label_bolmeYaziBaslik
            // 
            label_bolmeYaziBaslik.AutoSize = true;
            label_bolmeYaziBaslik.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_bolmeYaziBaslik.Location = new Point(222, 5);
            label_bolmeYaziBaslik.Margin = new Padding(5, 0, 5, 0);
            label_bolmeYaziBaslik.Name = "label_bolmeYaziBaslik";
            label_bolmeYaziBaslik.Size = new Size(173, 37);
            label_bolmeYaziBaslik.TabIndex = 1;
            label_bolmeYaziBaslik.Text = "Bölme İşlemi";
            // 
            // picbox_bolme
            // 
            picbox_bolme.Image = (Image)resources.GetObject("picbox_bolme.Image");
            picbox_bolme.InitialImage = (Image)resources.GetObject("picbox_bolme.InitialImage");
            picbox_bolme.Location = new Point(14, 62);
            picbox_bolme.Margin = new Padding(5, 6, 5, 6);
            picbox_bolme.Name = "picbox_bolme";
            picbox_bolme.Size = new Size(277, 193);
            picbox_bolme.SizeMode = PictureBoxSizeMode.StretchImage;
            picbox_bolme.TabIndex = 2;
            picbox_bolme.TabStop = false;
            // 
            // lbl_bolunen
            // 
            lbl_bolunen.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_bolunen.Location = new Point(53, 99);
            lbl_bolunen.Margin = new Padding(0);
            lbl_bolunen.Name = "lbl_bolunen";
            lbl_bolunen.Size = new Size(98, 47);
            lbl_bolunen.TabIndex = 3;
            lbl_bolunen.Text = "9999";
            lbl_bolunen.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lbl_bolen
            // 
            lbl_bolen.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_bolen.Location = new Point(163, 99);
            lbl_bolen.Margin = new Padding(0);
            lbl_bolen.Name = "lbl_bolen";
            lbl_bolen.Size = new Size(60, 47);
            lbl_bolen.TabIndex = 3;
            lbl_bolen.Text = "99";
            lbl_bolen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_bolum
            // 
            lbl_bolum.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_bolum.Location = new Point(162, 158);
            lbl_bolum.Margin = new Padding(0);
            lbl_bolum.Name = "lbl_bolum";
            lbl_bolum.Size = new Size(86, 48);
            lbl_bolum.TabIndex = 3;
            lbl_bolum.Text = "999";
            lbl_bolum.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_kalan
            // 
            lbl_kalan.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_kalan.Location = new Point(54, 221);
            lbl_kalan.Margin = new Padding(0);
            lbl_kalan.Name = "lbl_kalan";
            lbl_kalan.RightToLeft = RightToLeft.No;
            lbl_kalan.Size = new Size(97, 49);
            lbl_kalan.TabIndex = 3;
            lbl_kalan.Text = "9999";
            lbl_kalan.TextAlign = ContentAlignment.MiddleRight;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_olustur);
            groupBox1.Controls.Add(grpbx_kalanSecimi);
            groupBox1.Controls.Add(grpBox_basamakSayilari);
            groupBox1.Controls.Add(chbox_rastgeleOlustur);
            groupBox1.Controls.Add(grpbx_cevapGoster);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(294, 56);
            groupBox1.Margin = new Padding(5, 6, 5, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5, 6, 5, 6);
            groupBox1.Size = new Size(344, 272);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "Seçenekleri Ayarla";
            // 
            // btn_olustur
            // 
            btn_olustur.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_olustur.Location = new Point(208, 172);
            btn_olustur.Margin = new Padding(5, 6, 5, 6);
            btn_olustur.Name = "btn_olustur";
            btn_olustur.Size = new Size(107, 88);
            btn_olustur.TabIndex = 5;
            btn_olustur.Text = "Oluştur";
            btn_olustur.UseVisualStyleBackColor = true;
            // 
            // grpbx_kalanSecimi
            // 
            grpbx_kalanSecimi.Controls.Add(rdbtn_kalansiz);
            grpbx_kalanSecimi.Controls.Add(rdbtn_kalanli);
            grpbx_kalanSecimi.Location = new Point(201, 35);
            grpbx_kalanSecimi.Margin = new Padding(5, 6, 5, 6);
            grpbx_kalanSecimi.Name = "grpbx_kalanSecimi";
            grpbx_kalanSecimi.Padding = new Padding(5, 6, 5, 6);
            grpbx_kalanSecimi.Size = new Size(120, 130);
            grpbx_kalanSecimi.TabIndex = 4;
            grpbx_kalanSecimi.TabStop = false;
            grpbx_kalanSecimi.Text = "Kalan Seçimi";
            // 
            // rdbtn_kalansiz
            // 
            rdbtn_kalansiz.AutoSize = true;
            rdbtn_kalansiz.Checked = true;
            rdbtn_kalansiz.Location = new Point(12, 66);
            rdbtn_kalansiz.Margin = new Padding(5, 6, 5, 6);
            rdbtn_kalansiz.Name = "rdbtn_kalansiz";
            rdbtn_kalansiz.Size = new Size(85, 25);
            rdbtn_kalansiz.TabIndex = 0;
            rdbtn_kalansiz.TabStop = true;
            rdbtn_kalansiz.Text = "Kalansız";
            rdbtn_kalansiz.UseVisualStyleBackColor = true;
            // 
            // rdbtn_kalanli
            // 
            rdbtn_kalanli.AutoSize = true;
            rdbtn_kalanli.Location = new Point(12, 32);
            rdbtn_kalanli.Margin = new Padding(5, 6, 5, 6);
            rdbtn_kalanli.Name = "rdbtn_kalanli";
            rdbtn_kalanli.Size = new Size(75, 25);
            rdbtn_kalanli.TabIndex = 0;
            rdbtn_kalanli.Text = "Kalanlı";
            rdbtn_kalanli.UseVisualStyleBackColor = true;
            // 
            // grpBox_basamakSayilari
            // 
            grpBox_basamakSayilari.Controls.Add(lbl_altCarpanBasamakSayisi);
            grpBox_basamakSayilari.Controls.Add(lbl_bolunenBasamakSayisi);
            grpBox_basamakSayilari.Controls.Add(numUD_bolenBasamakSayisi);
            grpBox_basamakSayilari.Controls.Add(numUD_bolunenBasamakSayisi);
            grpBox_basamakSayilari.Location = new Point(16, 31);
            grpBox_basamakSayilari.Margin = new Padding(5, 6, 5, 6);
            grpBox_basamakSayilari.Name = "grpBox_basamakSayilari";
            grpBox_basamakSayilari.Padding = new Padding(5, 6, 5, 6);
            grpBox_basamakSayilari.Size = new Size(171, 131);
            grpBox_basamakSayilari.TabIndex = 4;
            grpBox_basamakSayilari.TabStop = false;
            grpBox_basamakSayilari.Text = "Basamak Sayıları";
            // 
            // lbl_altCarpanBasamakSayisi
            // 
            lbl_altCarpanBasamakSayisi.AutoSize = true;
            lbl_altCarpanBasamakSayisi.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lbl_altCarpanBasamakSayisi.Location = new Point(20, 88);
            lbl_altCarpanBasamakSayisi.Margin = new Padding(5, 0, 5, 0);
            lbl_altCarpanBasamakSayisi.Name = "lbl_altCarpanBasamakSayisi";
            lbl_altCarpanBasamakSayisi.Size = new Size(56, 21);
            lbl_altCarpanBasamakSayisi.TabIndex = 2;
            lbl_altCarpanBasamakSayisi.Text = "Bölen:";
            lbl_altCarpanBasamakSayisi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_bolunenBasamakSayisi
            // 
            lbl_bolunenBasamakSayisi.AutoSize = true;
            lbl_bolunenBasamakSayisi.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lbl_bolunenBasamakSayisi.Location = new Point(20, 39);
            lbl_bolunenBasamakSayisi.Margin = new Padding(5, 0, 5, 0);
            lbl_bolunenBasamakSayisi.Name = "lbl_bolunenBasamakSayisi";
            lbl_bolunenBasamakSayisi.Size = new Size(74, 21);
            lbl_bolunenBasamakSayisi.TabIndex = 2;
            lbl_bolunenBasamakSayisi.Text = "Bölünen:";
            lbl_bolunenBasamakSayisi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // numUD_bolenBasamakSayisi
            // 
            numUD_bolenBasamakSayisi.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            numUD_bolenBasamakSayisi.Location = new Point(103, 79);
            numUD_bolenBasamakSayisi.Margin = new Padding(0, 12, 0, 0);
            numUD_bolenBasamakSayisi.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            numUD_bolenBasamakSayisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numUD_bolenBasamakSayisi.Name = "numUD_bolenBasamakSayisi";
            numUD_bolenBasamakSayisi.Size = new Size(48, 35);
            numUD_bolenBasamakSayisi.TabIndex = 1;
            numUD_bolenBasamakSayisi.TextAlign = HorizontalAlignment.Center;
            numUD_bolenBasamakSayisi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numUD_bolunenBasamakSayisi
            // 
            numUD_bolunenBasamakSayisi.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            numUD_bolunenBasamakSayisi.Location = new Point(103, 32);
            numUD_bolunenBasamakSayisi.Margin = new Padding(0, 12, 0, 0);
            numUD_bolunenBasamakSayisi.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            numUD_bolunenBasamakSayisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numUD_bolunenBasamakSayisi.Name = "numUD_bolunenBasamakSayisi";
            numUD_bolunenBasamakSayisi.Size = new Size(48, 35);
            numUD_bolunenBasamakSayisi.TabIndex = 1;
            numUD_bolunenBasamakSayisi.TextAlign = HorizontalAlignment.Center;
            numUD_bolunenBasamakSayisi.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // chbox_rastgeleOlustur
            // 
            chbox_rastgeleOlustur.AutoSize = true;
            chbox_rastgeleOlustur.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            chbox_rastgeleOlustur.Location = new Point(16, 172);
            chbox_rastgeleOlustur.Margin = new Padding(5, 6, 5, 6);
            chbox_rastgeleOlustur.Name = "chbox_rastgeleOlustur";
            chbox_rastgeleOlustur.Size = new Size(149, 25);
            chbox_rastgeleOlustur.TabIndex = 6;
            chbox_rastgeleOlustur.Text = "Rastgele Oluştur";
            chbox_rastgeleOlustur.UseVisualStyleBackColor = true;
            // 
            // grpbx_cevapGoster
            // 
            grpbx_cevapGoster.Controls.Add(chbox_kalan_cevapGoster);
            grpbx_cevapGoster.Controls.Add(chbox_bolen_cevapGoster);
            grpbx_cevapGoster.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpbx_cevapGoster.Location = new Point(16, 201);
            grpbx_cevapGoster.Margin = new Padding(5, 6, 5, 6);
            grpbx_cevapGoster.Name = "grpbx_cevapGoster";
            grpbx_cevapGoster.Padding = new Padding(5, 6, 5, 6);
            grpbx_cevapGoster.Size = new Size(172, 59);
            grpbx_cevapGoster.TabIndex = 17;
            grpbx_cevapGoster.TabStop = false;
            grpbx_cevapGoster.Text = "Cevap Göster";
            // 
            // chbox_kalan_cevapGoster
            // 
            chbox_kalan_cevapGoster.AutoSize = true;
            chbox_kalan_cevapGoster.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            chbox_kalan_cevapGoster.Location = new Point(93, 27);
            chbox_kalan_cevapGoster.Margin = new Padding(5, 6, 5, 6);
            chbox_kalan_cevapGoster.Name = "chbox_kalan_cevapGoster";
            chbox_kalan_cevapGoster.Size = new Size(68, 25);
            chbox_kalan_cevapGoster.TabIndex = 17;
            chbox_kalan_cevapGoster.Text = "Kalan";
            chbox_kalan_cevapGoster.UseVisualStyleBackColor = true;
            // 
            // chbox_bolen_cevapGoster
            // 
            chbox_bolen_cevapGoster.AutoSize = true;
            chbox_bolen_cevapGoster.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            chbox_bolen_cevapGoster.Location = new Point(13, 27);
            chbox_bolen_cevapGoster.Margin = new Padding(5, 6, 5, 6);
            chbox_bolen_cevapGoster.Name = "chbox_bolen_cevapGoster";
            chbox_bolen_cevapGoster.Size = new Size(76, 25);
            chbox_bolen_cevapGoster.TabIndex = 17;
            chbox_bolen_cevapGoster.Text = "Bölüm";
            chbox_bolen_cevapGoster.UseVisualStyleBackColor = true;
            // 
            // Form_Bolme
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            ClientSize = new Size(652, 342);
            Controls.Add(lbl_bolen);
            Controls.Add(lbl_bolunen);
            Controls.Add(lbl_bolum);
            Controls.Add(lbl_kalan);
            Controls.Add(groupBox1);
            Controls.Add(label_bolmeYaziBaslik);
            Controls.Add(picbox_bolme);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            Name = "Form_Bolme";
            Text = "Bölme İşlemi";
            ((System.ComponentModel.ISupportInitialize)picbox_bolme).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            grpbx_kalanSecimi.ResumeLayout(false);
            grpbx_kalanSecimi.PerformLayout();
            grpBox_basamakSayilari.ResumeLayout(false);
            grpBox_basamakSayilari.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUD_bolenBasamakSayisi).EndInit();
            ((System.ComponentModel.ISupportInitialize)numUD_bolunenBasamakSayisi).EndInit();
            grpbx_cevapGoster.ResumeLayout(false);
            grpbx_cevapGoster.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_bolmeYaziBaslik;
        private System.Windows.Forms.PictureBox picbox_bolme;
        private System.Windows.Forms.Label lbl_bolunen;
        private System.Windows.Forms.Label lbl_bolen;
        private System.Windows.Forms.Label lbl_bolum;
        private System.Windows.Forms.Label lbl_kalan;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_olustur;
        private System.Windows.Forms.CheckBox chbox_rastgeleOlustur;
        private System.Windows.Forms.GroupBox grpbx_kalanSecimi;
        private System.Windows.Forms.RadioButton rdbtn_kalansiz;
        private System.Windows.Forms.RadioButton rdbtn_kalanli;
        private System.Windows.Forms.GroupBox grpBox_basamakSayilari;
        private System.Windows.Forms.Label lbl_altCarpanBasamakSayisi;
        private System.Windows.Forms.Label lbl_bolunenBasamakSayisi;
        private System.Windows.Forms.NumericUpDown numUD_bolenBasamakSayisi;
        private System.Windows.Forms.NumericUpDown numUD_bolunenBasamakSayisi;
        private System.Windows.Forms.GroupBox grpbx_cevapGoster;
        private System.Windows.Forms.CheckBox chbox_kalan_cevapGoster;
        private System.Windows.Forms.CheckBox chbox_bolen_cevapGoster;
    }
}