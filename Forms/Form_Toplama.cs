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
    public partial class Form_Toplama : Form
    {
        private Toplama_Actions toplamaActions;
        private Random random;

        public Form_Toplama()
        {
            InitializeComponent();
            toplamaActions = new Toplama_Actions();
            random = new Random();

            // İkon ayarla
            try
            {
                this.Icon = new Icon("Resources/win_app.ico");
            }
            catch
            {
                // İkon yüklenemezse varsayılan ikon kullan
            }

            // FlowLayoutPanel içindeki label'ların yerlerini korumak için
            // TextAlign ayarını yapalım
            var toplananLbls = new[] { lbl_toplanan_1, lbl_toplanan_2, lbl_toplanan_3, lbl_toplanan_4 };
            foreach (var l in toplananLbls)
            {
                if (l == null) continue;
                l.TextAlign = ContentAlignment.MiddleRight;
                l.Visible = true;
            }

            // Event handler'ları bağla
            chbox_rastgeleOlustur.CheckedChanged += ChboxRastgeleOlustur_CheckedChanged;
            btn_olustur.Click += BtnOlustur_Click;
            chbox_sonucGoster.CheckedChanged += ChboxSonucGoster_CheckedChanged;
            numUD_toplananSayisi.ValueChanged += NumUDToplananSayisi_ValueChanged;

            // Başlangıç durumu
            lbl_sonuc.Visible = false;
            ToplananSayisiniGuncelle();
            SayilariOlustur();
            
            // Focus'u button'a ver ve NumericUpDown kontrollerinin TabStop'unu kapat
            btn_olustur.Focus();
            numUD_toplananSayisi.TabStop = false;
            numUD_toplanan_1.TabStop = false;
            numUD_toplanan_2.TabStop = false;
            numUD_toplanan_3.TabStop = false;
            numUD_toplanan_4.TabStop = false;
        }

        private void ChboxRastgeleOlustur_CheckedChanged(object sender, EventArgs e)
        {
            bool rastgele = chbox_rastgeleOlustur.Checked;

            // Manuel alanları devre dışı bırak (görünürlük değil, sadece enable/disable)
            numUD_toplananSayisi.Enabled = !rastgele;
            numUD_toplanan_1.Enabled = !rastgele;
            numUD_toplanan_2.Enabled = !rastgele;
            numUD_toplanan_3.Enabled = !rastgele;
            numUD_toplanan_4.Enabled = !rastgele;

            if (rastgele)
            {
                // Rastgele değerler ata
                numUD_toplananSayisi.Value = random.Next(2, 5); // 2-4 arası
                ToplananSayisiniGuncelle();
            }
        }

        private void BtnOlustur_Click(object sender, EventArgs e)
        {
            if (chbox_rastgeleOlustur.Checked)
            {
                // Rastgele toplanan sayısı ve basamak sayıları oluştur
                int toplananSayisi = random.Next(2, 5);
                numUD_toplananSayisi.Value = toplananSayisi;

                // Her toplanan için rastgele basamak sayısı (1-5 arası)
                numUD_toplanan_1.Value = random.Next(1, 6);
                numUD_toplanan_2.Value = random.Next(1, 6);
                numUD_toplanan_3.Value = random.Next(1, 6);
                numUD_toplanan_4.Value = random.Next(1, 6);

                ToplananSayisiniGuncelle();
            }

            // Sayıları oluştur
            SayilariOlustur();
        }

        private void SayilariOlustur()
        {
            if (chbox_rastgeleOlustur.Checked)
            {
                // Rastgele toplama işlemi oluştur
                var sonuc = toplamaActions.RastgeleToplamaIslemiOlustur();

                // UI değerlerini güncelle
                numUD_toplananSayisi.Value = sonuc.toplananSayisi;
                for (int i = 0; i < sonuc.basamakSayilari.Count; i++)
                {
                    switch (i)
                    {
                        case 0: numUD_toplanan_1.Value = sonuc.basamakSayilari[i]; break;
                        case 1: numUD_toplanan_2.Value = sonuc.basamakSayilari[i]; break;
                        case 2: numUD_toplanan_3.Value = sonuc.basamakSayilari[i]; break;
                        case 3: numUD_toplanan_4.Value = sonuc.basamakSayilari[i]; break;
                    }
                }

                ToplananSayisiniGuncelle();
                SayilariEkrandaGoster(sonuc.toplananlar, sonuc.toplam);
            }
            else
            {
                // Manuel mod - mevcut ayarlara göre işlem oluştur
                int toplananSayisi = (int)numUD_toplananSayisi.Value;
                var basamakSayilari = new List<int>();

                // Basamak sayılarını topla
                for (int i = 0; i < toplananSayisi; i++)
                {
                    switch (i)
                    {
                        case 0: basamakSayilari.Add((int)numUD_toplanan_1.Value); break;
                        case 1: basamakSayilari.Add((int)numUD_toplanan_2.Value); break;
                        case 2: basamakSayilari.Add((int)numUD_toplanan_3.Value); break;
                        case 3: basamakSayilari.Add((int)numUD_toplanan_4.Value); break;
                    }
                }

                var sonuc = toplamaActions.ToplamaIslemiOlustur(toplananSayisi, basamakSayilari);
                SayilariEkrandaGoster(sonuc.toplananlar, sonuc.toplam);
            }
        }

        private void SayilariEkrandaGoster(List<int> toplananlar, int toplam)
        {
            // Tüm label'ları temizle
            lbl_toplanan_1.Text = "";
            lbl_toplanan_2.Text = "";
            lbl_toplanan_3.Text = "";
            lbl_toplanan_4.Text = "";

            // FlowLayoutPanel sırası: 4,3,2,1 (yukarıdan aşağıya)
            // Sayıları ters sırada göster
            for (int i = 0; i < toplananlar.Count; i++)
            {
                switch (toplananlar.Count - 1 - i)
                {
                    case 0: lbl_toplanan_1.Text = toplananlar[i].ToString(); break;
                    case 1: lbl_toplanan_2.Text = toplananlar[i].ToString(); break;
                    case 2: lbl_toplanan_3.Text = toplananlar[i].ToString(); break;
                    case 3: lbl_toplanan_4.Text = toplananlar[i].ToString(); break;
                }
            }

            lbl_sonuc.Text = toplam.ToString();
            lbl_sonuc.Visible = chbox_sonucGoster.Checked;
        }

        private void ChboxSonucGoster_CheckedChanged(object sender, EventArgs e)
        {
            lbl_sonuc.Visible = chbox_sonucGoster.Checked;
        }

        private void NumUDToplananSayisi_ValueChanged(object sender, EventArgs e)
        {
            ToplananSayisiniGuncelle();
        }

        private void ToplananSayisiniGuncelle()
        {
            int toplananSayisi = (int)numUD_toplananSayisi.Value;

            // Basamak sayısı kontrollerini her zaman görünür tut, sadece enable/disable
            numUD_toplanan_1.Visible = true;
            numUD_toplanan_2.Visible = true;
            numUD_toplanan_3.Visible = true;
            numUD_toplanan_4.Visible = true;

            // FlowLayoutPanel içinde kontrolün yerini korumak istediğimiz için
            // Visible değiştirmiyoruz. Kullanılmayan label'ların Text'ini temizliyoruz
            // böylece görünmez olacaklardır fakat layout'ta yerleri korunur.

            if (toplananSayisi < 4) // 1,2,3 label etkin 4 devre dışı
            {
                lbl_toplanan_4.Text = string.Empty;
                numUD_toplanan_4.Visible = false;
            }

            if (toplananSayisi < 3) // 1,2 label etkin 3,4 devre dışı
            {
                lbl_toplanan_3.Text = string.Empty;
                numUD_toplanan_3.Visible = false;
            }
            if (toplananSayisi < 2) // sadece 1 etkin 2,3,4 devre dışı
            {
                lbl_toplanan_2.Text = string.Empty;
                numUD_toplanan_2.Visible = false;
            }

            // Zorunlu olarak layout'u güncelle
            flowLayoutPanel1?.PerformLayout();
        }
    }
}
