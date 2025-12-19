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
    public partial class Form_Cikarma : Form
    {
        private Cikarma_Actions cikarmaActions;
        private int mevcutEksilen;
        private int mevcutCikan;
        private int mevcutSonuc;

        public Form_Cikarma()
        {
            InitializeComponent();
            cikarmaActions = new Cikarma_Actions();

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
            // Event handler'ları bağla
            btn_olustur.Click += Btn_olustur_Click;
            chbox_sonucGoster.CheckedChanged += Chbox_sonucGoster_CheckedChanged;
            chbox_rastgeleOlustur.CheckedChanged += Chbox_rastgeleOlustur_CheckedChanged;

            // Başlangıç değerleri
            numUD_eksilenBasamakSayisi.Maximum = 6;
            numUD_cikanBasamakSayisi.Maximum = 6;

            // Sonucu başlangıçta gizle
            lbl_sonuc.Visible = false;

            // Başlangıç sayılarını temizle
            lbl_eksilen.Text = "";
            lbl_cikan.Text = "";
            lbl_sonuc.Text = "";

            cikarmaIslemiGoster();
            
            // Focus'u button'a ver ve NumericUpDown kontrollerinin TabStop'unu kapat
            btn_olustur.Focus();
            numUD_eksilenBasamakSayisi.TabStop = false;
            numUD_cikanBasamakSayisi.TabStop = false;
        }

        private void Btn_olustur_Click(object sender, EventArgs e)
        {
            cikarmaIslemiGoster();
        }

        private void cikarmaIslemiGoster()
        {
            try
            {
                if (chbox_rastgeleOlustur.Checked)
                {
                    // Rastgele çıkarma işlemi oluştur
                    var rastgeleSonuc = cikarmaActions.RastgeleCikarmaIslemiOlustur();

                    mevcutEksilen = rastgeleSonuc.eksilen;
                    mevcutCikan = rastgeleSonuc.cikan;
                    mevcutSonuc = rastgeleSonuc.sonuc;

                    // NumericUpDown değerlerini güncelle (bilgi amaçlı)
                    numUD_eksilenBasamakSayisi.Value = rastgeleSonuc.eksilenBasamakSayisi;
                    numUD_cikanBasamakSayisi.Value = rastgeleSonuc.cikanBasamakSayisi;
                }
                else
                {
                    // Manuel basamak sayıları ile çıkarma işlemi oluştur
                    int eksilenBasamakSayisi = (int)numUD_eksilenBasamakSayisi.Value;
                    int cikanBasamakSayisi = (int)numUD_cikanBasamakSayisi.Value;

                    // Basamak sayısı kontrolü
                    var kontrol = cikarmaActions.BasamakSayisiKontrol(eksilenBasamakSayisi, cikanBasamakSayisi);
                    if (!kontrol.gecerli)
                    {
                        MessageBox.Show(kontrol.hataMesaji, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Çıkarma işlemi oluştur
                    var sonuc = cikarmaActions.CikarmaIslemiOlustur(eksilenBasamakSayisi, cikanBasamakSayisi);

                    mevcutEksilen = sonuc.eksilen;
                    mevcutCikan = sonuc.cikan;
                    mevcutSonuc = sonuc.sonuc;
                }

                // Sayıları ekranda göster
                lbl_eksilen.Text = mevcutEksilen.ToString();
                lbl_cikan.Text = mevcutCikan.ToString();
                lbl_sonuc.Text = mevcutSonuc.ToString();

                // Sonuç görünürlüğünü checkbox durumuna göre ayarla
                lbl_sonuc.Visible = chbox_sonucGoster.Checked;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Chbox_sonucGoster_CheckedChanged(object sender, EventArgs e)
        {
            // Sonuç label'ının görünürlüğünü checkbox durumuna göre ayarla
            lbl_sonuc.Visible = chbox_sonucGoster.Checked;
        }

        private void Chbox_rastgeleOlustur_CheckedChanged(object sender, EventArgs e)
        {
            // Rastgele seçili ise manuel kontrolleri devre dışı bırak
            bool rastgeleSecili = chbox_rastgeleOlustur.Checked;

            grpBox_basamakSayilari.Enabled = !rastgeleSecili;
            numUD_eksilenBasamakSayisi.Enabled = !rastgeleSecili;
            numUD_cikanBasamakSayisi.Enabled = !rastgeleSecili;
        }
    }
}
