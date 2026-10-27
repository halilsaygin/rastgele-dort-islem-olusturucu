#!/bin/bash
# ============================================================================
# Debian (.deb) Paketleme Betiği
# ============================================================================
# Kullanım:
#   ./build_deb.sh                      # kök dizine rastgele-dort-islem-olusturucu_1.0.0_all.deb
#
# Betik, dpkg-deb --root-owner-group --build yöntemiyle debhelper'a ihtiyaç
# duymadan paketi derler ve her seferinde proje kök dizinine kaydeder.
# ============================================================================
set -euo pipefail

PROJ_NAME="rastgele-dort-islem-olusturucu"
VERSION="1.0.0"
PKG_ARCH="all"
DEB_NAME="${PROJ_NAME}_${VERSION}_${PKG_ARCH}.deb"

# Hicolor simge boyutları (standart ikon hiyerarşisi)
ICON_SIZES="48 64 128 256"

# Proje kök dizinini belirle (betik nerede ise kökün kendisi)
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SRC_DIR="${SCRIPT_DIR}"
OUT_DEB="${SRC_DIR}/${DEB_NAME}"

# Geçici paketleme dizini (stage)
STAGE=$(mktemp -d -t "${PROJ_NAME}_pkg_XXXXXX")
trap 'rm -rf "${STAGE}"' EXIT

echo "==> [1/7] Geçici paket dizini hazırlanıyor: ${STAGE}"
mkdir -p "${STAGE}/DEBIAN"
mkdir -p "${STAGE}/usr/bin"
mkdir -p "${STAGE}/usr/share/applications"
mkdir -p "${STAGE}/usr/share/pixmaps"
mkdir -p "${STAGE}/usr/share/doc/${PROJ_NAME}"
mkdir -p "${STAGE}/usr/share/${PROJ_NAME}"
for size in ${ICON_SIZES}; do
    mkdir -p "${STAGE}/usr/share/icons/hicolor/${size}x${size}/apps"
done

echo "==> [2/7] DEBIAN/control yazılıyor"
cat > "${STAGE}/DEBIAN/control" <<'EOF'
Package: rastgele-dort-islem-olusturucu
Version: 1.0.0
Section: education
Priority: optional
Architecture: all
Maintainer: halilsaygin <hllsygn357@hotmail.com>
Homepage: https://github.com/halilsaygin/rastgele-dort-islem-olusturucu
Depends: python3, python3-gi, python3-gi-cairo, gir1.2-gtk-4.0
Description: Pardus ETAP icin rastgele dort islem olusturucu egitim uygulamasi
 Matematik ogretmenleri ve ogrenciler icin tasarlanmis, toplama, cikarma,
 carpma ve bolme islemlerini manuel basamak secimiyle veya rastgele modda
 olusturan PyGTK4 (GTK4) tabanli Pardus ETAP egitim uygulamasi.
EOF
chmod 644 "${STAGE}/DEBIAN/control"

echo "==> [3/7] Bakım (maintainer) betikleri DEBIAN/ altına kopyalanıyor"
for script in postinst prerm postrm; do
    if [ -f "${SRC_DIR}/debian/${script}" ]; then
        install -m 0755 "${SRC_DIR}/debian/${script}" "${STAGE}/DEBIAN/${script}"
        echo "    -> DEBIAN/${script} (755)"
    else
        echo "    !! Uyarı: debian/${script} bulunamadı, atlanıyor" >&2
    fi
done

echo "==> [4/7] Uygulama dosyaları kopyalanıyor"
# Başlatıcı betik
install -m 0755 "${SRC_DIR}/debian/bin/rastgele-dort-islem-olusturucu" \
    "${STAGE}/usr/bin/rastgele-dort-islem-olusturucu"

# Masaüstü kısayolu
install -m 0644 "${SRC_DIR}/rastgele-dort-islem-olusturucu.desktop" \
    "${STAGE}/usr/share/applications/rastgele-dort-islem-olusturucu.desktop"

# İkonlar (pixmaps - geriye dönük uyumluluk)
install -m 0644 "${SRC_DIR}/resources/icons/app_icon.png" \
    "${STAGE}/usr/share/pixmaps/app_icon.png"
install -m 0644 "${SRC_DIR}/resources/icons/rastgele-dort-islem-olusturucu.png" \
    "${STAGE}/usr/share/pixmaps/rastgele-dort-islem-olusturucu.png"

# İkonlar (standart hicolor hiyerarşisi)
for size in ${ICON_SIZES}; do
    icon_src="${SRC_DIR}/icons/hicolor/${size}x${size}/apps/${PROJ_NAME}.png"
    if [ -f "${icon_src}" ]; then
        install -m 0644 "${icon_src}" \
            "${STAGE}/usr/share/icons/hicolor/${size}x${size}/apps/${PROJ_NAME}.png"
        echo "    -> /usr/share/icons/hicolor/${size}x${size}/apps/${PROJ_NAME}.png"
    else
        echo "    !! Uyarı: ${icon_src} bulunamadı, ${size}x${size} atlanıyor" >&2
    fi
done

# .desktop dosyasındaki Icon= adı ile hicolor simge adının eşleştiğini doğrula
desktop_icon=$(grep -m1 '^Icon=' "${SRC_DIR}/rastgele-dort-islem-olusturucu.desktop" | cut -d= -f2- | tr -d '[:space:]')
if [ "${desktop_icon}" = "${PROJ_NAME}" ]; then
    echo "    -> .desktop Icon=${desktop_icon} hicolor simge adıyla eşleşiyor"
else
    echo "    !! Uyarı: .desktop Icon=${desktop_icon} ile hicolor simge adı (${PROJ_NAME}) eşleşmiyor" >&2
fi

# Dokümantasyon (copyright + changelog.gz)
install -m 0644 "${SRC_DIR}/debian/copyright" \
    "${STAGE}/usr/share/doc/${PROJ_NAME}/copyright"
gzip -c -n -9 "${SRC_DIR}/debian/changelog" \
    > "${STAGE}/usr/share/doc/${PROJ_NAME}/changelog.gz"
chmod 644 "${STAGE}/usr/share/doc/${PROJ_NAME}/changelog.gz"

# Uygulama kaynak kodu
install -m 0755 "${SRC_DIR}/main.py" \
    "${STAGE}/usr/share/${PROJ_NAME}/main.py"
cp -r "${SRC_DIR}/src" "${STAGE}/usr/share/${PROJ_NAME}/src"
cp -r "${SRC_DIR}/resources" "${STAGE}/usr/share/${PROJ_NAME}/resources"

echo "==> [5/7] Önceden derlenmiş baytkod artıkları temizleniyor"
# Kaynak ağacında birikmiş __pycache__ / *.pyc dosyalarını paketten çıkar
find "${SRC_DIR}" -type d -name '__pycache__' -prune -exec rm -rf {} + 2>/dev/null || true
find "${SRC_DIR}" -type f -name '*.pyc' -delete 2>/dev/null || true
# Stage içindeki artıkları da temizle
find "${STAGE}/usr/share/${PROJ_NAME}" -type d -name '__pycache__' -prune -exec rm -rf {} + 2>/dev/null || true
find "${STAGE}/usr/share/${PROJ_NAME}" -type f -name '*.pyc' -delete 2>/dev/null || true

echo "==> [6/7] Dizin izinleri düzeltiliyor"
# mktemp -d 0700 ile oluşturur; paket kökü 0755 olmalı
chmod 0755 "${STAGE}"
find "${STAGE}/usr/share/${PROJ_NAME}" -type d -exec chmod 0755 {} +
find "${STAGE}/usr/share/${PROJ_NAME}" -type f -exec chmod 0644 {} +
chmod 0755 "${STAGE}/usr/share/${PROJ_NAME}/main.py"
find "${STAGE}/usr/share/${PROJ_NAME}/src" -type f -name '*.py' -exec chmod 0644 {} +

echo "==> [7/7] dpkg-deb ile paket oluşturuluyor"
rm -f "${OUT_DEB}"
dpkg-deb --root-owner-group --build "${STAGE}" "${OUT_DEB}"

echo ""
echo "✅ Paket başarıyla oluşturuldu: ${OUT_DEB}"
echo ""
dpkg-deb -I "${OUT_DEB}" | head -15
echo ""
echo "Paket içeriği (maintainer betikleri ve simgeler):"
dpkg-deb -c "${OUT_DEB}" | grep -E 'DEBIAN/|icons/hicolor|pixmaps' || true
echo ""
echo "Kurulum için:"
echo "  sudo apt install ./${DEB_NAME}"
