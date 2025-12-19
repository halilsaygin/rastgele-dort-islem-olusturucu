using System;

namespace RastgeleDortIslemOlusturucu.Operations
{
    public class Carpma_Actions
    {
        private Random random;

        public Carpma_Actions()
        {
            random = new Random();
        }

        public (int ustCarpan, int altCarpan, int sonuc) BasamakSayisinaGoreSoruOlustur(int ustCarpanBasamakSayisi, int altCarpanBasamakSayisi)
        {
            int ustCarpan = BasamakSayisinaGoreRastgeleSayiOlustur(ustCarpanBasamakSayisi);
            int altCarpan = BasamakSayisinaGoreRastgeleSayiOlustur(altCarpanBasamakSayisi);
            int sonuc = ustCarpan * altCarpan;

            return (ustCarpan, altCarpan, sonuc);
        }

        public (int ustCarpan, int altCarpan, int sonuc, int ustCarpanBasamakSayisi, int altCarpanBasamakSayisi) RastgeleSoruOlustur()
        {
            // Önce alt çarpanın basamak sayısını belirle
            int altCarpanBasamakSayisi = random.Next(1, 4); // 1-3 basamak
            
            // Üst çarpanın basamak sayısı alt çarpana eşit veya daha fazla olsun
            int ustCarpanBasamakSayisi = random.Next(altCarpanBasamakSayisi, 4); // altCarpanBasamakSayisi-3 basamak
            
            var sonuc = BasamakSayisinaGoreSoruOlustur(ustCarpanBasamakSayisi, altCarpanBasamakSayisi);
            
            return (sonuc.ustCarpan, sonuc.altCarpan, sonuc.sonuc, ustCarpanBasamakSayisi, altCarpanBasamakSayisi);
        }

        private int BasamakSayisinaGoreRastgeleSayiOlustur(int basamakSayisi)
        {
            if (basamakSayisi == 1)
                return random.Next(1, 10); // 1-9
            
            int minDeger = (int)Math.Pow(10, basamakSayisi - 1); // 10, 100, 1000
            int maxDeger = (int)Math.Pow(10, basamakSayisi) - 1; // 99, 999, 9999
            
            return random.Next(minDeger, maxDeger + 1);
        }

        public bool CevabiKontrolEt(int ustCarpan, int altCarpan, int kullaniciCevabi)
        {
            return (ustCarpan * altCarpan) == kullaniciCevabi;
        }
    }
}
