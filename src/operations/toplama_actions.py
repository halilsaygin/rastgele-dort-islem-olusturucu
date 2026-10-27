import random
from typing import List, Tuple


class ToplamaActions:
    """Toplama işlemi oluşturma ve kontrol iş mantığı sınıfı."""

    def __init__(self) -> None:
        self._random = random.Random()

    def toplama_islemi_olustur(
        self, toplanan_sayisi: int, basamak_sayilari: List[int]
    ) -> Tuple[List[int], int]:
        """Belirtilen basamak sayılarına göre toplama işlemi oluşturur.

        Args:
            toplanan_sayisi: Toplanan sayı adedi (2-4)
            basamak_sayilari: Her toplanan için basamak sayıları

        Returns:
            (toplananlar, toplam)
        """
        toplananlar: List[int] = []
        toplam = 0

        for i in range(toplanan_sayisi):
            basamak_sayisi = basamak_sayilari[i]
            sayi = self.rastgele_sayi_olustur(basamak_sayisi)
            toplananlar.append(sayi)
            toplam += sayi

        return toplananlar, toplam

    def rastgele_toplama_islemi_olustur(
        self,
    ) -> Tuple[List[int], int, int, List[int]]:
        """Rastgele toplama işlemi oluşturur.

        Returns:
            (toplananlar, toplam, toplanan_sayisi, basamak_sayilari)
        """
        # Rastgele toplanan sayısı (2-4)
        toplanan_sayisi = self._random.randint(2, 4)

        # Her toplanan için rastgele basamak sayısı (1-5)
        basamak_sayilari = [
            self._random.randint(1, 5) for _ in range(toplanan_sayisi)
        ]

        toplananlar, toplam = self.toplama_islemi_olustur(
            toplanan_sayisi, basamak_sayilari
        )
        return toplananlar, toplam, toplanan_sayisi, basamak_sayilari

    def rastgele_sayi_olustur(self, basamak_sayisi: int) -> int:
        """Belirtilen basamak sayısında rastgele sayı oluşturur (1-5 basamak)."""
        if basamak_sayisi == 1:
            return self._random.randint(1, 9)

        min_deger = 10 ** (basamak_sayisi - 1)
        max_deger = (10**basamak_sayisi) - 1
        return self._random.randint(min_deger, max_deger)

    def yeni_soru_olustur(
        self, min_deger: int, max_deger: int
    ) -> Tuple[int, int, int]:
        sayi1 = self._random.randint(min_deger, max_deger)
        sayi2 = self._random.randint(min_deger, max_deger)
        sonuc = sayi1 + sayi2
        return sayi1, sayi2, sonuc

    def cevabi_kontrol_et(self, toplananlar: List[int], kullanici_cevabi: int) -> bool:
        return sum(toplananlar) == kullanici_cevabi
