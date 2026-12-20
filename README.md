<div align="center">

<img src="resources/icons/app_icon.png" alt="Rastgele Dört İşlem Oluşturucu İkonu" width="80" height="80">

# Rastgele Dört İşlem Oluşturucu

**Pardus ETAP (Etkileşimli Tahta) ve Linux Masaüstü Sistemler İçin PyGTK4 Tabanlı Dört İşlem Soru Oluşturma Uygulaması**

[![Platform](https://img.shields.io/badge/Platform-Pardus%20ETAP%20%7C%20Debian%20%7C%20Linux-blue?style=flat-square)](#)
[![GTK](https://img.shields.io/badge/UI-PyGTK4%20(GTK%204.0)-4a86cf?style=flat-square)](#)
[![Kategori](https://img.shields.io/badge/Section-Education-success?style=flat-square)](#)
[![Versiyon](https://img.shields.io/badge/Version-1.1.0-orange?style=flat-square)](#)
[![Lisans](https://img.shields.io/badge/License-MIT-lightgrey?style=flat-square)](#lisans)

</div>

---

## 🎯 Proje Hakkında

**Rastgele Dört İşlem Oluşturucu**, matematik öğretmenleri ve öğrenciler için sınıf içi etkinliklerde (**Pardus ETAP** etkileşimli tahtalarda) ve bireysel çalışmalarda kullanılmak üzere geliştirilmiş bir **PyGTK4 (GTK 4.0)** uygulamasıdır. **Toplama**, **Çıkarma**, **Çarpma** ve **Bölme** işlemlerini istediğiniz basamak sayılarında **Manuel Mod** ile veya tek tıkla **Rastgele Mod** ile oluşturabilir, cevapları istediğiniz an gösterip gizleyebilirsiniz.

---

## 📸 Ekran Görüntüleri

<div align="center">

### Giriş (Ana Menü) Ekranı
<img src="screenshots/giris_ekrani.png" alt="Giriş Ekranı" width="420">

<br><br>

<table>
  <tr>
    <td align="center"><b>Toplama İşlemi Ekranı</b></td>
    <td align="center"><b>Çıkarma İşlemi Ekranı</b></td>
  </tr>
  <tr>
    <td align="center">
      <img src="screenshots/toplama_ekrani.png" alt="Toplama İşlemi Ekranı" width="440">
    </td>
    <td align="center">
      <img src="screenshots/cikarma_ekrani.png" alt="Çıkarma İşlemi Ekranı" width="440">
    </td>
  </tr>
  <tr>
    <td align="center"><b>Çarpma İşlemi Ekranı</b></td>
    <td align="center"><b>Bölme İşlemi Ekranı</b></td>
  </tr>
  <tr>
    <td align="center">
      <img src="screenshots/carpma_ekrani.png" alt="Çarpma İşlemi Ekranı" width="440">
    </td>
    <td align="center">
      <img src="screenshots/bolme_ekrani.png" alt="Bölme İşlemi Ekranı" width="440">
    </td>
  </tr>
</table>

</div>

---

## ✨ Özellikler

- **Pardus ETAP & Dokunmatik Uyumlu Arayüz:** GTK4 ve özel CSS ile tasarlanmış, etkileşimli tahtada uzaktan rahatça okunabilen büyük rakamlar ve kontroller.
- **Manuel Mod:** Her işlem türünde sayıların basamak adedini kendiniz belirleyebilirsiniz.
- **Rastgele Mod:** "Rastgele Oluştur" seçeneğiyle basamak sayılarını ve işlem türlerini otomatik olarak rastgele üretebilirsiniz.
- **Cevap Göster / Gizle:** Öğrenciler soruyu çözdükten sonra tek tıkla sonucu (bölme işleminde **Bölüm** ve **Kalan** ayrı ayrı) açıp kapatabilirsiniz.
- **Ekran Ortasında Açılma:** Ana pencere ve alt işlem pencereleri ekranın tam ortasında konumlanır.

---

## 📐 İşlem Detayları

### 1. Toplama İşlemi
- **2 ila 4 adet** sayı ile alt alta toplama işlemi oluşturma.
- Her toplanan sayı için ayrı basamak sayısı ayarı (**1–5 basamak**).
- Sonuç gösterme / gizleme.

### 2. Çıkarma İşlemi
- İki sayı ile alt alta çıkarma işlemi (`Eksilen - Çıkan`).
- **1–6 basamak** arası seçim ve basamak sayısı kontrolü (`Eksilen ≥ Çıkan`).
- Negatif sonuç çıkmasını önleyen akıllı sayı üretimi.

### 3. Çarpma İşlemi
- İki sayı ile alt alta çarpma işlemi (`Üst Çarpan × Alt Çarpan`).
- **1–3 basamak** arası çarpan seçimi.
- Sonuç gösterme / gizleme.

### 4. Bölme İşlemi
- Klasik Türk bölme çizgisi düzeninde **Kalanlı** ve **Kalansız** bölme seçenekleri.
- **Bölünen:** `1–4 basamak`, **Bölen:** `1–2 basamak` (`Bölünen ≥ Bölen` basamak kontrolü).
- **Bölüm** ve **Kalan** değerlerini ayrı ayrı gösterme / gizleme.

---

## 📦 Kurulum

### Yöntem 1: Hazır `.deb` Paketi ile Kurulum (Önerilen)

Proje kök dizininde yer alan `rastgele-dort-islem-olusturucu_1.1.0_all.deb` paketini doğrudan Pardus veya Debian tabanlı sisteminize kurabilirsiniz:

```bash
sudo apt install ./rastgele-dort-islem-olusturucu_1.1.0_all.deb
```

Kurulum tamamlandıktan sonra uygulama **Eğitim (Education)** menüsünde **Dört İşlem Oluşturucu** olarak yerini alır veya terminalden aşağıdaki komutla başlatılabilir:

```bash
rastgele-dort-islem-olusturucu
```

> 💡 Simge, standart **hicolor** tema hiyerarşisine (`48x48`, `64x64`, `128x128`, `256x256`) kurulur; bu sayede XFCE/Cinnamon menüsünde yüksek çözünürlüklü ve net görünür. Kurulum sonrası masaüstü ve simge önbellekleri paketin `postinst` betiğiyle otomatik tazelenir.

---

### Yöntem 2: Kaynak Koddan ve `.venv` Sanal Ortamı ile Çalıştırma

1. **Sistem Bağımlılıklarını Yükleyin:**
   ```bash
   sudo apt update
   sudo apt install -y python3-venv python3-gi python3-gi-cairo gir1.2-gtk-4.0
   ```

2. **`.venv` Sanal Ortamını Oluşturun ve Etkinleştirin:**
   ```bash
   python3 -m venv --system-site-packages .venv
   source .venv/bin/activate
   ```

3. **Uygulamayı Başlatın:**
   ```bash
   python3 main.py
   ```

> 💡 **Windows 11 (WSL2 / WSLg)** üzerinde çalıştırma komutları için [`run_app.md`](run_app.md) dosyasına göz atabilirsiniz.

---

## 🛠️ `.deb` Paketini Yeniden Oluşturma

Kaynak kodda değişiklik yaptıktan sonra yeni bir `.deb` paketi üretmek için iki yol bulunur:

### Yol 1 — `build_deb.sh` (Önerilen, debhelper gerektirmez)

```bash
chmod +x build_deb.sh
./build_deb.sh
```

Betik geçici bir paketleme dizini hazırlar, `debian/postinst`, `debian/prerm` ve
`debian/postrm` betiklerini `DEBIAN/` altına `755` izniyle yerleştirir, hicolor
simgelerini kurar ve paketi `dpkg-deb --root-owner-group` ile oluşturur.

### Yol 2 — `dpkg-buildpackage` (debhelper)

```bash
sudo apt install -y debhelper
dpkg-buildpackage -us -uc -b
```

> ℹ️ Paket içine önceden derlenmiş baytkod sızmaması için her iki yolda da
> `__pycache__` / `*.pyc` artıkları derleme öncesinde temizlenir.

> ⚠️ **WSL / Windows notu:** `/mnt/c`, `/mnt/d` gibi DrvFs bağlantılarında POSIX
> izin bitleri saklanamaz (`chmod` çalışmaz). Bu nedenle `dh_install`,
> `debian/install` dosyasını "çalıştırılabilir config" sanıp hata verir.
> Native derlemeyi WSL'nin Linux tarafında çalıştırın:
> ```bash
> cp -r /mnt/d/PROJELER/Python_Projeler/rastgele-dort-islem-olusturucu ~/build/
> cd ~/build/rastgele-dort-islem-olusturucu
> dpkg-buildpackage -us -uc -b
> ```
> `build_deb.sh` ise bu sınırlamadan etkilenmez; her iki bağlama türünde de
> çalışır.

---

## 📁 Proje Yapısı

```text
rastgele-dort-islem-olusturucu/
├── main.py                                        # GTK4 Gtk.Application giriş noktası
├── rastgele-dort-islem-olusturucu_1.1.0_all.deb   # Kuruluma hazır Debian paketi (v1.1.0)
├── rastgele-dort-islem-olusturucu.desktop         # Masaüstü menü kısayolu (Education;Math;)
├── build_deb.sh                                   # dpkg-deb tabanlı paket oluşturma betiği
├── run_app.md                                     # Linux ve Win11 WSL çalıştırma kılavuzu
├── requirements.txt                               # Python bağımlılıkları
├── debian/                                        # Debian paket yapılandırma dosyaları
│   ├── bin/rastgele-dort-islem-olusturucu         # /usr/bin altındaki başlatıcı betiği
│   ├── postinst                                   # Kurulum sonrası baytkod + önbellek tazeleme
│   ├── prerm                                      # Kaldırma sırasında __pycache__ temizliği
│   ├── postrm                                     # Kaldırma sonrası veritabanı temizliği
│   ├── control / rules / install / changelog      # dpkg-buildpackage yapılandırması
│   └── copyright
├── icons/hicolor/                                 # Standart hicolor simge hiyerarşisi
│   ├── 48x48/apps/rastgele-dort-islem-olusturucu.png
│   ├── 64x64/apps/rastgele-dort-islem-olusturucu.png
│   ├── 128x128/apps/rastgele-dort-islem-olusturucu.png
│   └── 256x256/apps/rastgele-dort-islem-olusturucu.png
├── tools/generate_hicolor_icons.py                # Hicolor simgelerini yeniden üretir
├── screenshots/                                   # Uygulama ekran görüntüleri
│   ├── giris_ekrani.png
│   ├── toplama_ekrani.png
│   ├── cikarma_ekrani.png
│   ├── carpma_ekrani.png
│   └── bolme_ekrani.png
├── resources/
│   ├── icons/app_icon.png                         # Kaynak uygulama ikonu (64x64)
│   └── styles/style.css                           # GTK4 CSS tema dosyası
└── src/
    ├── operations/                                # Dört işlem üretim ve kontrol sınıfları
    │   ├── toplama_actions.py
    │   ├── cikarma_actions.py
    │   ├── carpma_actions.py
    │   └── bolme_actions.py
    └── windows/                                   # PyGTK4 pencere sınıfları
        ├── base_window.py
        ├── main_window.py
        ├── toplama_window.py
        ├── cikarma_window.py
        ├── carpma_window.py
        └── bolme_window.py
```

---

## 👤 Geliştirici & Paket Bilgileri

- **Section:** `education`
- **Maintainer:** `halilsaygin <hllsygn357@hotmail.com>`
- **Homepage:** [https://github.com/halilsaygin/rastgele-dort-islem-olusturucu](https://github.com/halilsaygin/rastgele-dort-islem-olusturucu)

## 📄 Lisans

Bu proje **MIT Lisansı** altında lisanslanmıştır.
