using System;

namespace RastgeleDortIslemOlusturucu.Operations
{
    public class Bolme_Actions
    {
        private Random random;

        public Bolme_Actions()
        {
            random = new Random();
        }

        public (int bolunen, int bolen, int bolum, int kalan) BolmeIslemiOlustur(int bolunenBasamakSayisi, int bolenBasamakSayisi, bool kalansizMi)
        {
            // Basamak sayısına göre min-max değerleri hesapla
            int bolunenMin = (int)Math.Pow(10, bolunenBasamakSayisi - 1);
            int bolunenMax = (int)Math.Pow(10, bolunenBasamakSayisi) - 1;
            
            int bolenMin = (int)Math.Pow(10, bolenBasamakSayisi - 1);
            int bolenMax = (int)Math.Pow(10, bolenBasamakSayisi) - 1;

            int bolunen, bolen, bolum, kalan;

            // Önce böleni oluştur
            bolen = random.Next(bolenMin, bolenMax + 1);

            if (kalansizMi)
            {
                // Kalansız bölme için bölümü hesapla ve bölüneni oluştur
                var bolumAraligi = BolumAraliginiHesapla(bolen, bolunenMin, bolunenMax);
                
                // Eğer geçerli bölüm aralığı yoksa böleni yeniden oluştur
                while (bolumAraligi.minBolum > bolumAraligi.maxBolum)
                {
                    bolen = random.Next(bolenMin, bolenMax + 1);
                    bolumAraligi = BolumAraliginiHesapla(bolen, bolunenMin, bolunenMax);
                }
                
                bolum = random.Next(bolumAraligi.minBolum, bolumAraligi.maxBolum + 1);
                bolunen = bolum * bolen;
                kalan = 0;
            }
            else
            {
                // Kalanlı bölme için matematiksel yaklaşım kullan
                var bolumAraligi = BolumAraliginiHesapla(bolen, bolunenMin, bolunenMax);
                
                // Eğer geçerli bölüm aralığı yoksa böleni yeniden oluştur
                while (bolumAraligi.minBolum > bolumAraligi.maxBolum || bolumAraligi.minBolum == -1)
                {
                    bolen = random.Next(bolenMin, bolenMax + 1);
                    bolumAraligi = BolumAraliginiHesapla(bolen, bolunenMin, bolunenMax);
                }
                
                // Rastgele bölüm seç (en az 1 olmalı)
                bolum = random.Next(bolumAraligi.minBolum, bolumAraligi.maxBolum + 1);
                
                // Kalan için 1 ile (bolen-1) arası rastgele değer seç (kalan 0 olamaz)
                kalan = random.Next(1, bolen);
                
                // Bölüneni hesapla: bolunen = (bolum * bolen) + kalan
                bolunen = (bolum * bolen) + kalan;
                
                // Eğer hesaplanan bolunen basamak sınırını aşıyorsa, bölümü bir azalt
                if (bolunen > bolunenMax)
                {
                    // Bölümü azaltmak yerine, uygun kalan hesapla
                    int maxMumkunBolum = (bolunenMax - 1) / bolen; // -1 çünkü kalan en az 1 olmalı
                    if (maxMumkunBolum >= 1)
                    {
                        bolum = maxMumkunBolum;
                        int maxKalan = bolunenMax - (bolum * bolen);
                        kalan = random.Next(1, Math.Min(maxKalan + 1, bolen));
                        bolunen = (bolum * bolen) + kalan;
                    }
                }
                
                // Son kontrol: eğer bolunen hala minimum değerin altındaysa
                if (bolunen < bolunenMin)
                {
                    // Minimum bölüneni sağlayacak şekilde ayarla
                    int minKalan = bolunenMin - (bolum * bolen);
                    if (minKalan > 0 && minKalan < bolen)
                    {
                        kalan = minKalan;
                        bolunen = (bolum * bolen) + kalan;
                    }
                }
            }

            return (bolunen, bolen, bolum, kalan);
        }

        private (int minBolum, int maxBolum) BolumAraliginiHesapla(int bolen, int bolunenMin, int bolunenMax)
        {
            // Eğer bölen minimum bölünenden büyükse, bölüm 0 olur - bu geçersiz
            if (bolen > bolunenMax)
            {
                return (-1, -1); // Geçersiz aralık işareti
            }
            
            // Minimum bölüm: bolunenMin / bolen (yukarı yuvarla)
            int minBolum = (int)Math.Ceiling((double)bolunenMin / bolen);
            
            // Maksimum bölüm: bolunenMax / bolen (aşağı yuvarla)
            int maxBolum = bolunenMax / bolen;
            
            // Kalanlı bölmede bölüm en az 1 olmalı
            minBolum = Math.Max(minBolum, 1);
            
            return (minBolum, maxBolum);
        }

        public (int bolunen, int bolen, int bolum, int kalan) VarsayilanIslemOlustur()
        {
            // Varsayılan: bölünen 2 basamak, bölen 1 basamak, kalansız
            return BolmeIslemiOlustur(2, 1, true);
        }

        public bool CevabiKontrolEt(int bolunen, int bolen, int kullaniciBolum, int kullaniciKalan)
        {
            if (bolen == 0) return false;
            
            int dogruBolum = bolunen / bolen;
            int dogruKalan = bolunen % bolen;
            
            return (dogruBolum == kullaniciBolum && dogruKalan == kullaniciKalan);
        }
    }
}
