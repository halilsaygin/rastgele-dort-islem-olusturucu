using System;

namespace RastgeleDortIslemOlusturucu.Operations
{
    public class Cikarma_Actions
    {
        private Random random;

        public Cikarma_Actions()
        {
            random = new Random();
        }

        /// <summary>
        /// Belirtilen basamak sayılarına göre çıkarma işlemi oluşturur
        /// </summary>
        /// <param name="eksilenBasamakSayisi">Eksilen sayının basamak sayısı (1-6)</param>
        /// <param name="cikanBasamakSayisi">Çıkan sayının basamak sayısı (1-6)</param>
        /// <returns>Eksilen, çıkan ve sonuç değerleri</returns>
        public (int eksilen, int cikan, int sonuc) CikarmaIslemiOlustur(int eksilenBasamakSayisi, int cikanBasamakSayisi)
        {
            // Önce çıkan sayıyı oluştur
            int cikan = CikanOlustur(cikanBasamakSayisi);
            
            // Sonra eksilen sayıyı oluştur (çıkandan büyük olmalı)
            int eksilen = EksilenOlustur(eksilenBasamakSayisi, cikan);
            
            // Sonucu hesapla
            int sonuc = SonucHesapla(eksilen, cikan);
            
            return (eksilen, cikan, sonuc);
        }

        /// <summary>
        /// Rastgele basamak sayıları ile çıkarma işlemi oluşturur
        /// </summary>
        /// <returns>Eksilen, çıkan, sonuç ve kullanılan basamak sayıları</returns>
        public (int eksilen, int cikan, int sonuc, int eksilenBasamakSayisi, int cikanBasamakSayisi) RastgeleCikarmaIslemiOlustur()
        {
            // Çıkan için 1-6 arası rastgele basamak sayısı
            int cikanBasamakSayisi = random.Next(1, 7);
            
            // Eksilen için çıkan ile aynı veya daha büyük basamak sayısı
            int eksilenBasamakSayisi = random.Next(cikanBasamakSayisi, 7);
            
            // Çıkarma işlemini oluştur
            var sonuc = CikarmaIslemiOlustur(eksilenBasamakSayisi, cikanBasamakSayisi);
            
            return (sonuc.eksilen, sonuc.cikan, sonuc.sonuc, eksilenBasamakSayisi, cikanBasamakSayisi);
        }

        /// <summary>
        /// Belirtilen basamak sayısında çıkan sayı oluşturur
        /// </summary>
        /// <param name="basamakSayisi">Basamak sayısı (1-6)</param>
        /// <returns>Oluşturulan çıkan sayı</returns>
        public int CikanOlustur(int basamakSayisi)
        {
            if (basamakSayisi < 1 || basamakSayisi > 6)
                throw new ArgumentException("Basamak sayısı 1-6 arasında olmalıdır.");

            int minDeger = (int)Math.Pow(10, basamakSayisi - 1);
            int maxDeger = (int)Math.Pow(10, basamakSayisi) - 1;
            
            // 1 basamaklı sayılar için özel durum
            if (basamakSayisi == 1)
                minDeger = 1;
            
            return random.Next(minDeger, maxDeger + 1);
        }

        /// <summary>
        /// Çıkan sayıdan büyük, belirtilen basamak sayısında eksilen oluşturur
        /// </summary>
        /// <param name="basamakSayisi">Eksilen sayının basamak sayısı</param>
        /// <param name="cikan">Çıkan sayı</param>
        /// <returns>Oluşturulan eksilen sayı</returns>
        public int EksilenOlustur(int basamakSayisi, int cikan)
        {
            if (basamakSayisi < 1 || basamakSayisi > 6)
                throw new ArgumentException("Basamak sayısı 1-6 arasında olmalıdır.");

            int maxDeger = (int)Math.Pow(10, basamakSayisi) - 1;
            
            // Eksilen, çıkandan büyük olmalı
            int minDeger = Math.Max(cikan + 1, (int)Math.Pow(10, basamakSayisi - 1));
            
            // 1 basamaklı sayılar için özel durum
            if (basamakSayisi == 1)
                minDeger = Math.Max(cikan + 1, 1);
            
            // Eğer minimum değer maksimum değerden büyükse, maksimum değeri kullan
            if (minDeger > maxDeger)
                return maxDeger;
            
            return random.Next(minDeger, maxDeger + 1);
        }

        /// <summary>
        /// Çıkarma işleminin sonucunu hesaplar
        /// </summary>
        /// <param name="eksilen">Eksilen sayı</param>
        /// <param name="cikan">Çıkan sayı</param>
        /// <returns>Sonuç (fark)</returns>
        public int SonucHesapla(int eksilen, int cikan)
        {
            return eksilen - cikan;
        }

        /// <summary>
        /// Basamak sayısı kontrolü yapar
        /// </summary>
        /// <param name="eksilenBasamakSayisi">Eksilen basamak sayısı</param>
        /// <param name="cikanBasamakSayisi">Çıkan basamak sayısı</param>
        /// <returns>Kontrol sonucu ve hata mesajı</returns>
        public (bool gecerli, string hataMesaji) BasamakSayisiKontrol(int eksilenBasamakSayisi, int cikanBasamakSayisi)
        {
            if (eksilenBasamakSayisi < 1 || eksilenBasamakSayisi > 6)
                return (false, "Eksilen basamak sayısı 1-6 arasında olmalıdır.");
            
            if (cikanBasamakSayisi < 1 || cikanBasamakSayisi > 6)
                return (false, "Çıkan basamak sayısı 1-6 arasında olmalıdır.");
            
            if (eksilenBasamakSayisi < cikanBasamakSayisi)
                return (false, "Eksilen basamak sayısı çıkan basamak sayısından az olamaz.");
            
            return (true, string.Empty);
        }

        public bool CevabiKontrolEt(int eksilen, int cikan, int kullaniciCevabi)
        {
            return (eksilen - cikan) == kullaniciCevabi;
        }
    }
}
