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
    public partial class Form_Bolme : Form
    {
        private Bolme_Actions bolmeActions;
        private int mevcutBolunen, mevcutBolen, mevcutBolum, mevcutKalan;

        public Form_Bolme()
        {
            InitializeComponent();
            bolmeActions = new Bolme_Actions();

            // İkon ayarla
            try
            {
                this.Icon = new Icon("Resources/win_app.ico");
            }
            catch
            {
                // İkon yüklenemezse varsayılan ikon kullan
            }

            // Event handler'ları bağla
            btn_olustur.Click += Btn_olustur_Click;
            chbox_bolen_cevapGoster.CheckedChanged += CevapGoster_CheckedChanged;
            chbox_kalan_cevapGoster.CheckedChanged += CevapGoster_CheckedChanged;
            chbox_rastgeleOlustur.CheckedChanged += ChboxRastgeleOlustur_CheckedChanged;

            // Varsayılan değerleri ayarla
            VarsayilanDegerleriAyarla();

            // İlk işlemi oluştur
            YeniIslemOlustur();
        }

        private void VarsayilanDegerleriAyarla()
        {
            // Manuel mod için varsayılan değerler
            numUD_bolunenBasamakSayisi.Value = 2;
            numUD_bolenBasamakSayisi.Value = 1;
            rdbtn_kalansiz.Checked = true;
            rdbtn_kalanli.Checked = false;

            // Rastgele oluştur varsayılan olarak kapalı
            chbox_rastgeleOlustur.Checked = false;

            // Kontrollerin aktif/pasif durumunu ayarla
            KontrolleriAktifPasifYap();
        }

        private void Btn_olustur_Click(object sender, EventArgs e)
        {
            YeniIslemOlustur();
        }

        private void YeniIslemOlustur()
        {
            int bolunenBasamakSayisi, bolenBasamakSayisi;
            bool kalansizMi;

            if (chbox_rastgeleOlustur.Checked)
            {
                // Rastgele mod
                Random random = new Random();

                // Bölen basamak sayısını 1-2 arası rastgele seç
                bolenBasamakSayisi = random.Next(1, 3);

                // Bölünen basamak sayısını bölen basamak sayısından büyük veya eşit olacak şekilde seç
                bolunenBasamakSayisi = random.Next(bolenBasamakSayisi, 5);

                // Kalan durumunu rastgele seç
                kalansizMi = random.Next(0, 2) == 0;

                // UI'daki değerleri güncelle (görsel olarak)
                numUD_bolunenBasamakSayisi.Value = bolunenBasamakSayisi;
                numUD_bolenBasamakSayisi.Value = bolenBasamakSayisi;
                rdbtn_kalansiz.Checked = kalansizMi;
                rdbtn_kalanli.Checked = !kalansizMi;
            }
            else
            {
                // Manuel mod
                bolunenBasamakSayisi = (int)numUD_bolunenBasamakSayisi.Value;
                bolenBasamakSayisi = (int)numUD_bolenBasamakSayisi.Value;
                kalansizMi = rdbtn_kalansiz.Checked;

                // Bölünen basamak sayısı bölen basamak sayısından küçük olamaz
                if (bolunenBasamakSayisi < bolenBasamakSayisi)
                {
                    MessageBox.Show("Bölünen basamak sayısı bölen basamak sayısından küçük olamaz!\n\n" +
                                   "Lütfen bölünen basamak sayısını artırın veya bölen basamak sayısını azaltın.",
                                   "Geçersiz Basamak Sayısı",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Warning);
                    return;
                }
            }

            // Yeni işlem oluştur
            var sonuc = bolmeActions.BolmeIslemiOlustur(bolunenBasamakSayisi, bolenBasamakSayisi, kalansizMi);
            mevcutBolunen = sonuc.bolunen;
            mevcutBolen = sonuc.bolen;
            mevcutBolum = sonuc.bolum;
            mevcutKalan = sonuc.kalan;

            // Ekranda göster
            lbl_bolunen.Text = mevcutBolunen.ToString();

            // Cevap göster checkbox'larına göre değerleri göster/gizle
            CevaplariGuncelle();
        }

        private void CevaplariGuncelle()
        {
            // Bölen her zaman gösterilir
            lbl_bolen.Text = mevcutBolen.ToString();

            // Bölüm - checkbox tikli ise göster, değilse boş
            lbl_bolum.Text = chbox_bolen_cevapGoster.Checked ? mevcutBolum.ToString() : "";

            // Kalan - checkbox tikli ise göster, değilse boş
            if (chbox_kalan_cevapGoster.Checked)
            {
                if (rdbtn_kalansiz.Checked)
                {
                    // Kalansız bölmede kalan 0
                    lbl_kalan.Text = "0";
                }
                else
                {
                    // Kalanlı bölmede gerçek kalan değeri
                    lbl_kalan.Text = mevcutKalan.ToString();
                }
            }
            else
            {
                // Kalan checkbox tikli değilse boş
                lbl_kalan.Text = "";
            }
        }

        private void CevapGoster_CheckedChanged(object sender, EventArgs e)
        {
            CevaplariGuncelle();
        }

        private void ChboxRastgeleOlustur_CheckedChanged(object sender, EventArgs e)
        {
            KontrolleriAktifPasifYap();
        }

        private void KontrolleriAktifPasifYap()
        {
            bool rastgeleMi = chbox_rastgeleOlustur.Checked;

            // Manuel kontrolleri rastgele modda devre dışı bırak
            grpBox_basamakSayilari.Enabled = !rastgeleMi;
            grpbx_kalanSecimi.Enabled = !rastgeleMi;

            // Cevap göster kontrolleri her zaman aktif
            grpbx_cevapGoster.Enabled = true;
        }
    }
}
