using System;
using System.Collections.Generic;

namespace RastgeleDortIslemOlusturucu.Operations
{
    public class Toplama_Actions
    {
        private Random random;

        public Toplama_Actions()
        {
            random = new Random();
        }

        /// <summary>
        /// Belirtilen basamak sayılarına göre toplama işlemi oluşturur
        /// </summary>
        /// <param name="toplananSayisi">Toplanan sayı adedi (2-4)</param>
        /// <param name="basamakSayilari">Her toplanan için basamak sayıları</param>
        /// <returns>Toplanan sayılar ve toplam</returns>
        public (List<int> toplananlar, int toplam) ToplamaIslemiOlustur(int toplananSayisi, List<int> basamakSayilari)
        {
            var toplananlar = new List<int>();
            int toplam = 0;

            for (int i = 0; i < toplananSayisi; i++)
            {
                int basamakSayisi = basamakSayilari[i];
                int sayi = RastgeleSayiOlustur(basamakSayisi);
                toplananlar.Add(sayi);
                toplam += sayi;
            }

            return (toplananlar, toplam);
        }

        /// <summary>
        /// Rastgele toplama işlemi oluşturur
        /// </summary>
        /// <returns>Toplanan sayılar, toplam ve kullanılan ayarlar</returns>
        public (List<int> toplananlar, int toplam, int toplananSayisi, List<int> basamakSayilari) RastgeleToplamaIslemiOlustur()
        {
            // Rastgele toplanan sayısı (2-4)
            int toplananSayisi = random.Next(2, 5);
            
            // Her toplanan için rastgele basamak sayısı (1-5)
            var basamakSayilari = new List<int>();
            for (int i = 0; i < toplananSayisi; i++)
            {
                basamakSayilari.Add(random.Next(1, 6));
            }

            var sonuc = ToplamaIslemiOlustur(toplananSayisi, basamakSayilari);
            return (sonuc.toplananlar, sonuc.toplam, toplananSayisi, basamakSayilari);
        }

        /// <summary>
        /// Belirtilen basamak sayısında rastgele sayı oluşturur
        /// </summary>
        /// <param name="basamakSayisi">Basamak sayısı (1-5)</param>
        /// <returns>Oluşturulan sayı</returns>
        public int RastgeleSayiOlustur(int basamakSayisi)
        {
            if (basamakSayisi == 1)
                return random.Next(1, 10); // 1-9
            
            int min = (int)Math.Pow(10, basamakSayisi - 1);
            int max = (int)Math.Pow(10, basamakSayisi) - 1;
            return random.Next(min, max + 1);
        }

        public (int sayi1, int sayi2, int sonuc) YeniSoruOlustur(int minDeger, int maxDeger)
        {
            int sayi1 = random.Next(minDeger, maxDeger + 1);
            int sayi2 = random.Next(minDeger, maxDeger + 1);
            int sonuc = sayi1 + sayi2;

            return (sayi1, sayi2, sonuc);
        }

        public bool CevabiKontrolEt(int sayi1, int sayi2, int kullaniciCevabi)
        {
            return (sayi1 + sayi2) == kullaniciCevabi;
        }

        public bool CevabiKontrolEt(List<int> toplananlar, int kullaniciCevabi)
        {
            int toplam = 0;
            foreach (int sayi in toplananlar)
            {
                toplam += sayi;
            }
            return toplam == kullaniciCevabi;
        }
    }
}
