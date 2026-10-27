#!/usr/bin/env python3
"""Hicolor simge hiyerarşisi üretici.

Kaynak simge (resources/icons/app_icon.png) kullanılarak standart hicolor
dizin yapısında 48x48, 64x64, 128x128 ve 256x256 boyutlarında PNG dosyaları
üretir. Üretilen dosyalar `icons/hicolor/<boyut>/apps/` altına yazılır ve
paketleme sırasında `/usr/share/icons/hicolor/<boyut>/apps/` altına kurulur.

Kullanım:
    python3 tools/generate_hicolor_icons.py

Gereksinim: Pillow (python3-pil)
"""
from __future__ import annotations

import sys
from pathlib import Path

try:
    from PIL import Image, ImageFilter
except ImportError:  # pragma: no cover
    sys.exit("Hata: Pillow kurulu değil. 'sudo apt install python3-pil' veya 'pip install Pillow'")

ROOT = Path(__file__).resolve().parent.parent
SOURCE_ICON = ROOT / "resources" / "icons" / "app_icon.png"
THEMED_ICON = ROOT / "resources" / "icons" / "rastgele-dort-islem-olusturucu.png"
OUTPUT_ROOT = ROOT / "icons" / "hicolor"
ICON_NAME = "rastgele-dort-islem-olusturucu.png"
SIZES = (48, 64, 128, 256)


def resize_icon(source: Image.Image, size: int) -> Image.Image:
    """Kaynak simgeyi hedef boyuta yeniden ölçekler.

    Büyütmede LANCZOS enterpolasyonu + hafif keskinleştirme kullanılır;
    düşürmede yalnızca LANCZOS yeterlidir.
    """
    target = source if source.size == (size, size) else source.resize(
        (size, size), Image.LANCZOS
    )
    if size > source.size[0]:
        target = target.filter(ImageFilter.UnsharpMask(radius=0.8, percent=150, threshold=2))
    return target


def main() -> int:
    if not SOURCE_ICON.exists():
        sys.exit(f"Hata: kaynak simge bulunamadı: {SOURCE_ICON}")

    with Image.open(SOURCE_ICON) as img:
        source = img.convert("RGBA")

    # Tema adlı kopya: /usr/share/pixmaps/rastgele-dort-islem-olusturucu.png
    # olarak kurulabilmesi için kaynak simgenin aynı adlı kopyası gerekir
    # (dh_install yeniden adlandırma yapamaz).
    source.save(THEMED_ICON, "PNG", optimize=True)
    print(f"  üretildi: {THEMED_ICON.relative_to(ROOT)}")

    for size in SIZES:
        target_dir = OUTPUT_ROOT / f"{size}x{size}" / "apps"
        target_dir.mkdir(parents=True, exist_ok=True)
        out_file = target_dir / ICON_NAME
        resize_icon(source, size).save(out_file, "PNG", optimize=True)
        print(f"  üretildi: {out_file.relative_to(ROOT)}")

    print(f"\nTamamlandı: {len(SIZES)} simge üretildi.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
