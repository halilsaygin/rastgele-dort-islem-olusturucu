using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RastgeleDortIslemOlusturucu.Operations;

namespace RastgeleDortIslemOlusturucu
{
    public partial class Form_Carpma : Form
    {
        private Carpma_Actions carpmaActions;
        private int mevcutUstCarpan;
        private int mevcutAltCarpan;
        private int mevcutSonuc;

        public Form_Carpma()
        {
            InitializeComponent();
            carpmaActions = new Carpma_Actions();
            
            // İkon ayarla
            try
            {
                this.Icon = new Icon("Resources/win_app.ico");
            }
            catch
            {
                // İkon yüklenemezse varsayılan ikon kullan
            }
            
            InitializeForm();
        }

        private void InitializeForm()
        {
            // NumericUpDown kontrollerinin maksimum değerini 3 olarak ayarla
            numUD_ustCarpanBasamakSayisi.Maximum = 3;
            numUD_altCarpanBasamakSayisi.Maximum = 3;
            numUD_ustCarpanBasamakSayisi.Minimum = 1;
            numUD_altCarpanBasamakSayisi.Minimum = 1;

            // Event handler'ları bağla
            btn_olustur.Click += Btn_olustur_Click;
            chbox_rastgeleOlustur.CheckedChanged += Chbox_rastgeleOlustur_CheckedChanged;
            chbox_sonucGoster.CheckedChanged += Chbox_sonucGoster_CheckedChanged;

            // Başlangıçta sonucu gizle
            lbl_sonuc.Visible = false;
            
            // Açılışta varsayılan değerlerle (2 basamak) işlem oluştur
            OtomatikIslemOlustur();
            
            // Focus'u button'a ver ve NumericUpDown kontrollerinin TabStop'unu kapat
            btn_olustur.Focus();
            numUD_ustCarpanBasamakSayisi.TabStop = false;
            numUD_altCarpanBasamakSayisi.TabStop = false;
        }

        private void OtomatikIslemOlustur()
        {
            // Mevcut NumericUpDown değerlerine göre işlem oluştur
            int ustCarpanBasamakSayisi = (int)numUD_ustCarpanBasamakSayisi.Value;
            int altCarpanBasamakSayisi = (int)numUD_altCarpanBasamakSayisi.Value;
            
            var sonuc = carpmaActions.BasamakSayisinaGoreSoruOlustur(ustCarpanBasamakSayisi, altCarpanBasamakSayisi);
            mevcutUstCarpan = sonuc.ustCarpan;
            mevcutAltCarpan = sonuc.altCarpan;
            mevcutSonuc = sonuc.sonuc;

            // Sonuçları göster
            lbl_ustCarpan.Text = mevcutUstCarpan.ToString();
            lbl_altCarpan.Text = mevcutAltCarpan.ToString();
            lbl_sonuc.Text = mevcutSonuc.ToString();

            // Sonuç görünürlüğünü kontrol et
            lbl_sonuc.Visible = chbox_sonucGoster.Checked;
        }

        private void Btn_olustur_Click(object sender, EventArgs e)
        {
            if (chbox_rastgeleOlustur.Checked)
            {
                // Rastgele oluştur
                var sonuc = carpmaActions.RastgeleSoruOlustur();
                mevcutUstCarpan = sonuc.ustCarpan;
                mevcutAltCarpan = sonuc.altCarpan;
                mevcutSonuc = sonuc.sonuc;
                
                // Rastgele belirlenen basamak sayılarını NumericUpDown kontrollerinde göster
                numUD_ustCarpanBasamakSayisi.Value = sonuc.ustCarpanBasamakSayisi;
                numUD_altCarpanBasamakSayisi.Value = sonuc.altCarpanBasamakSayisi;
            }
            else
            {
                // Basamak sayılarına göre oluştur
                int ustCarpanBasamakSayisi = (int)numUD_ustCarpanBasamakSayisi.Value;
                int altCarpanBasamakSayisi = (int)numUD_altCarpanBasamakSayisi.Value;
                
                var sonuc = carpmaActions.BasamakSayisinaGoreSoruOlustur(ustCarpanBasamakSayisi, altCarpanBasamakSayisi);
                mevcutUstCarpan = sonuc.ustCarpan;
                mevcutAltCarpan = sonuc.altCarpan;
                mevcutSonuc = sonuc.sonuc;
            }

            // Sonuçları göster
            lbl_ustCarpan.Text = mevcutUstCarpan.ToString();
            lbl_altCarpan.Text = mevcutAltCarpan.ToString();
            lbl_sonuc.Text = mevcutSonuc.ToString();

            // Sonuç görünürlüğünü kontrol et
            lbl_sonuc.Visible = chbox_sonucGoster.Checked;
        }

        private void Chbox_rastgeleOlustur_CheckedChanged(object sender, EventArgs e)
        {
            // Rastgele işaretli ise basamak sayısı kontrollerini devre dışı bırak
            grpBox_basamakSayilari.Enabled = !chbox_rastgeleOlustur.Checked;
            numUD_ustCarpanBasamakSayisi.Enabled = !chbox_rastgeleOlustur.Checked;
            numUD_altCarpanBasamakSayisi.Enabled = !chbox_rastgeleOlustur.Checked;
            lbl_ustCarpanBasamakSayisi.Enabled = !chbox_rastgeleOlustur.Checked;
            lbl_altCarpanBasamakSayisi.Enabled = !chbox_rastgeleOlustur.Checked;
        }

        private void Chbox_sonucGoster_CheckedChanged(object sender, EventArgs e)
        {
            // Sonuç görünürlüğünü kontrol et
            lbl_sonuc.Visible = chbox_sonucGoster.Checked;
        }
    }
}
