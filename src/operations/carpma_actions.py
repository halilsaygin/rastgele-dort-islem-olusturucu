import random
from typing import Tuple


class CarpmaActions:
    """Çarpma işlemi oluşturma ve kontrol iş mantığı sınıfı."""

    def __init__(self) -> None:
        self._random = random.Random()

    def basamak_sayisina_gore_soru_olustur(
        self, ust_carpan_basamak_sayisi: int, alt_carpan_basamak_sayisi: int
    ) -> Tuple[int, int, int]:
        ust_carpan = self._basamak_sayisina_gore_rastgele_sayi_olustur(
            ust_carpan_basamak_sayisi
        )
        alt_carpan = self._basamak_sayisina_gore_rastgele_sayi_olustur(
            alt_carpan_basamak_sayisi
        )
        sonuc = ust_carpan * alt_carpan
        return ust_carpan, alt_carpan, sonuc

    def rastgele_soru_olustur(self) -> Tuple[int, int, int, int, int]:
        """Rastgele çarpma işlemi oluşturur.

        Returns:
            (ust_carpan, alt_carpan, sonuc, ust_carpan_basamak_sayisi, alt_carpan_basamak_sayisi)
        """
        # Önce alt çarpanın basamak sayısını belirle (1-3 basamak)
        alt_carpan_basamak_sayisi = self._random.randint(1, 3)

        # Üst çarpanın basamak sayısı alt çarpana eşit veya daha fazla olsun
        ust_carpan_basamak_sayisi = self._random.randint(
            alt_carpan_basamak_sayisi, 3
        )

        ust_carpan, alt_carpan, sonuc = self.basamak_sayisina_gore_soru_olustur(
            ust_carpan_basamak_sayisi, alt_carpan_basamak_sayisi
        )
        return (
            ust_carpan,
            alt_carpan,
            sonuc,
            ust_carpan_basamak_sayisi,
            alt_carpan_basamak_sayisi,
        )

    def _basamak_sayisina_gore_rastgele_sayi_olustur(
        self, basamak_sayisi: int
    ) -> int:
        if basamak_sayisi == 1:
            return self._random.randint(1, 9)

        min_deger = 10 ** (basamak_sayisi - 1)
        max_deger = (10**basamak_sayisi) - 1
        return self._random.randint(min_deger, max_deger)

    def cevabi_kontrol_et(
        self, ust_carpan: int, alt_carpan: int, kullanici_cevabi: int
    ) -> bool:
        return (ust_carpan * alt_carpan) == kullanici_cevabi
