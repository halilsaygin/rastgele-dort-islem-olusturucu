import random
from typing import Tuple


class CikarmaActions:
    """Çıkarma işlemi oluşturma ve kontrol iş mantığı sınıfı."""

    def __init__(self) -> None:
        self._random = random.Random()

    def cikarma_islemi_olustur(
        self, eksilen_basamak_sayisi: int, cikan_basamak_sayisi: int
    ) -> Tuple[int, int, int]:
        """Belirtilen basamak sayılarına göre çıkarma işlemi oluşturur.

        Args:
            eksilen_basamak_sayisi: Eksilen sayının basamak sayısı (1-6)
            cikan_basamak_sayisi: Çıkan sayının basamak sayısı (1-6)

        Returns:
            (eksilen, cikan, sonuc)
        """
        # Önce çıkan sayıyı oluştur
        cikan = self.cikan_olustur(cikan_basamak_sayisi)

        # Sonra eksilen sayıyı oluştur (çıkandan büyük olmalı)
        eksilen = self.eksilen_olustur(eksilen_basamak_sayisi, cikan)

        # Sonucu hesapla
        sonuc = self.sonuc_hesapla(eksilen, cikan)

        return eksilen, cikan, sonuc

    def rastgele_cikarma_islemi_olustur(
        self,
    ) -> Tuple[int, int, int, int, int]:
        """Rastgele basamak sayıları ile çıkarma işlemi oluşturur.

        Returns:
            (eksilen, cikan, sonuc, eksilen_basamak_sayisi, cikan_basamak_sayisi)
        """
        # Çıkan için 1-6 arası rastgele basamak sayısı
        cikan_basamak_sayisi = self._random.randint(1, 6)

        # Eksilen için çıkan ile aynı veya daha büyük basamak sayısı
        eksilen_basamak_sayisi = self._random.randint(cikan_basamak_sayisi, 6)

        eksilen, cikan, sonuc = self.cikarma_islemi_olustur(
            eksilen_basamak_sayisi, cikan_basamak_sayisi
        )
        return (
            eksilen,
            cikan,
            sonuc,
            eksilen_basamak_sayisi,
            cikan_basamak_sayisi,
        )

    def cikan_olustur(self, basamak_sayisi: int) -> int:
        """Belirtilen basamak sayısında çıkan sayı oluşturur (1-6)."""
        if basamak_sayisi < 1 or basamak_sayisi > 6:
            raise ValueError("Basamak sayısı 1-6 arasında olmalıdır.")

        min_deger = 10 ** (basamak_sayisi - 1)
        max_deger = (10**basamak_sayisi) - 1

        if basamak_sayisi == 1:
            min_deger = 1

        return self._random.randint(min_deger, max_deger)

    def eksilen_olustur(self, basamak_sayisi: int, cikan: int) -> int:
        """Çıkan sayıdan büyük, belirtilen basamak sayısında eksilen oluşturur."""
        if basamak_sayisi < 1 or basamak_sayisi > 6:
            raise ValueError("Basamak sayısı 1-6 arasında olmalıdır.")

        max_deger = (10**basamak_sayisi) - 1

        # Eksilen, çıkandan büyük olmalı
        min_deger = max(cikan + 1, 10 ** (basamak_sayisi - 1))

        if basamak_sayisi == 1:
            min_deger = max(cikan + 1, 1)

        # Eğer minimum değer maksimum değerden büyükse, maksimum değeri kullan
        if min_deger > max_deger:
            return max_deger

        return self._random.randint(min_deger, max_deger)

    def sonuc_hesapla(self, eksilen: int, cikan: int) -> int:
        """Çıkarma işleminin sonucunu hesaplar."""
        return eksilen - cikan

    def basamak_sayisi_kontrol(
        self, eksilen_basamak_sayisi: int, cikan_basamak_sayisi: int
    ) -> Tuple[bool, str]:
        """Basamak sayısı kontrolü yapar."""
        if eksilen_basamak_sayisi < 1 or eksilen_basamak_sayisi > 6:
            return False, "Eksilen basamak sayısı 1-6 arasında olmalıdır."

        if cikan_basamak_sayisi < 1 or cikan_basamak_sayisi > 6:
            return False, "Çıkan basamak sayısı 1-6 arasında olmalıdır."

        if eksilen_basamak_sayisi < cikan_basamak_sayisi:
            return False, "Eksilen basamak sayısı çıkan basamak sayısından az olamaz."

        return True, ""

    def cevabi_kontrol_et(
        self, eksilen: int, cikan: int, kullanici_cevabi: int
    ) -> bool:
        return (eksilen - cikan) == kullanici_cevabi
