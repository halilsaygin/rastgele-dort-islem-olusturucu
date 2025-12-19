# Dört İşlem Oluşturucu

![Uygulama Ekran Görüntüleri](ekran_resimleri.png)

Matematik öğretmenleri ve öğrenciler için tasarlanmış, rastgele dört işlem soruları oluşturan Windows Forms uygulaması.

## 📋 Özellikler

### Desteklenen İşlemler
- **Toplama**: 2-4 sayı ile toplama işlemleri
- **Çıkarma**: İki sayı ile çıkarma işlemleri  
- **Çarpma**: İki sayı ile çarpma işlemleri
- **Bölme**: Kalanlı ve kalansız bölme işlemleri

### Ana Özellikler
- **Manuel Mod**: Basamak sayılarını kendiniz belirleyin
- **Rastgele Mod**: Otomatik rastgele değerler oluşturun
- **Cevap Gösterme**: İstediğiniz cevapları gösterebilir/gizleyebilirsiniz
- **Özelleştirilebilir**: Her işlem türü için farklı ayarlar

## 🚀 Kullanım

1. Ana pencereden istediğiniz işlem türünü seçin
2. **Manuel Mod**: Basamak sayılarını ayarlayın
3. **Rastgele Mod**: Otomatik değerler için "Rastgele Oluştur" seçeneğini işaretleyin
4. "Oluştur" butonuna tıklayın
5. Cevapları görmek için "Cevap Göster" seçeneklerini kullanın

## 📐 İşlem Detayları

### Toplama
- 2-4 adet sayı ile toplama
- Her sayı için ayrı basamak sayısı ayarı (1-5 basamak)
- Sonuç gösterme/gizleme

### Çıkarma  
- İki sayı ile çıkarma (eksilen - çıkan)
- Basamak sayısı kontrolü (eksilen ≥ çıkan)
- Negatif sonuç önleme

### Çarpma
- İki sayı ile çarpma (üst çarpan × alt çarpan)
- 1-3 basamak arası çarpanlar
- Sonuç gösterme/gizleme

### Bölme
- Kalanlı ve kalansız bölme seçenekleri
- Bölünen: 1-4 basamak, Bölen: 1-2 basamak
- Bölüm ve kalan ayrı ayrı gösterme

## 🛠️ Teknik Bilgiler

### Gereksinimler
- Windows işletim sistemi
- .NET Framework 4.7.2 veya üzeri

### Proje Yapısı
```
├── Forms/              # Form dosyaları
├── Operations/         # İş mantığı sınıfları  
├── Resources/          # Görseller ve ikonlar
└── Properties/         # Proje ayarları
```

### Geliştirici Notları
- **Mimari**: Windows Forms, MVP pattern
- **Dil**: C#
- **IDE**: Visual Studio
- **İş Mantığı**: Her işlem türü için ayrı Actions sınıfı

## 📝 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

## 🤝 Katkıda Bulunma

1. Projeyi fork edin
2. Feature branch oluşturun (`git checkout -b feature/yeni-ozellik`)
3. Değişikliklerinizi commit edin (`git commit -am 'Yeni özellik eklendi'`)
4. Branch'inizi push edin (`git push origin feature/yeni-ozellik`)
5. Pull Request oluşturun

---

**Not**: Bu uygulama matematik öğretimi ve pratik yapmak amacıyla geliştirilmiştir.