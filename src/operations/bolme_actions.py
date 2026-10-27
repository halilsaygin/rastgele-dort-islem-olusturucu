import math
import random
from typing import Tuple


class BolmeActions:
    """Bölme işlemi oluşturma ve kontrol iş mantığı sınıfı."""

    def __init__(self) -> None:
        self._random = random.Random()

    def bolme_islemi_olustur(
        self,
        bolunen_basamak_sayisi: int,
        bolen_basamak_sayisi: int,
        kalansiz_mi: bool,
    ) -> Tuple[int, int, int, int]:
        """Belirtilen basamak sayılarına ve kalan durumuna göre bölme işlemi oluşturur.

        Returns:
            (bolunen, bolen, bolum, kalan)
        """
        bolunen_min = 10 ** (bolunen_basamak_sayisi - 1)
        bolunen_max = (10**bolunen_basamak_sayisi) - 1

        bolen_min = 10 ** (bolen_basamak_sayisi - 1)
        bolen_max = (10**bolen_basamak_sayisi) - 1

        # 1 basamaklı bölen ve bölünenlerde kalanlı bölme yapılabilmesi için
        # kalanlı bölmede bölen en az 2 olmalı (kalan 1..bolen-1 aralığında seçildiği için)
        effective_bolen_min = max(bolen_min, 2) if not kalansiz_mi else bolen_min

        bolen = self._random.randint(effective_bolen_min, bolen_max)

        if kalansiz_mi:
            min_bolum, max_bolum = self._bolum_araligini_hesapla(
                bolen, bolunen_min, bolunen_max
            )

            while min_bolum > max_bolum or min_bolum == -1:
                bolen = self._random.randint(bolen_min, bolen_max)
                min_bolum, max_bolum = self._bolum_araligini_hesapla(
                    bolen, bolunen_min, bolunen_max
                )

            bolum = self._random.randint(min_bolum, max_bolum)
            bolunen = bolum * bolen
            kalan = 0
        else:
            min_bolum, max_bolum = self._bolum_araligini_hesapla(
                bolen, bolunen_min, bolunen_max
            )

            attempts = 0
            while (
                min_bolum > max_bolum
                or min_bolum == -1
                or (bolen * min_bolum + 1 > bolunen_max)
            ) and attempts < 200:
                bolen = self._random.randint(effective_bolen_min, bolen_max)
                min_bolum, max_bolum = self._bolum_araligini_hesapla(
                    bolen, bolunen_min, bolunen_max
                )
                attempts += 1

            bolum = self._random.randint(min_bolum, max_bolum)
            kalan = self._random.randint(1, max(1, bolen - 1))
            bolunen = (bolum * bolen) + kalan

            # Eğer hesaplanan bölünen basamak sınırını aşıyorsa
            if bolunen > bolunen_max:
                max_mumkun_bolum = (bolunen_max - 1) // bolen
                if max_mumkun_bolum >= 1:
                    bolum = max_mumkun_bolum
                    max_kalan = bolunen_max - (bolum * bolen)
                    ust_kalan_siniri = min(max_kalan, bolen - 1)
                    kalan = (
                        self._random.randint(1, ust_kalan_siniri)
                        if ust_kalan_siniri >= 1
                        else 1
                    )
                    bolunen = (bolum * bolen) + kalan

            # Eğer bölünen hala minimum değerin altındaysa
            if bolunen < bolunen_min:
                min_kalan = bolunen_min - (bolum * bolen)
                if 0 < min_kalan < bolen:
                    kalan = min_kalan
                    bolunen = (bolum * bolen) + kalan

        return bolunen, bolen, bolum, kalan

    def _bolum_araligini_hesapla(
        self, bolen: int, bolunen_min: int, bolunen_max: int
    ) -> Tuple[int, int]:
        if bolen > bolunen_max:
            return -1, -1

        min_bolum = int(math.ceil(bolunen_min / bolen))
        max_bolum = bolunen_max // bolen
        min_bolum = max(min_bolum, 1)

        return min_bolum, max_bolum

    def varsayilan_islem_olustur(self) -> Tuple[int, int, int, int]:
        return self.bolme_islemi_olustur(2, 1, True)

    def cevabi_kontrol_et(
        self,
        bolunen: int,
        bolen: int,
        kullanici_bolum: int,
        kullanici_kalan: int,
    ) -> bool:
        if bolen == 0:
            return False
        dogru_bolum = bolunen // bolen
        dogru_kalan = bolunen % bolen
        return dogru_bolum == kullanici_bolum and dogru_kalan == kullanici_kalan
