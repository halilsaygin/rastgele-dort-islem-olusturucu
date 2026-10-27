import random
import gi

gi.require_version("Gtk", "4.0")
from gi.repository import Gtk

from ..operations.bolme_actions import BolmeActions
from .base_window import (
    setup_window_icon,
    center_window_on_map,
    show_warning_dialog,
)

class BolmeWindow(Gtk.Window):
    """Bölme İşlemi penceresi (Form_Bolme karşılığı)."""

    def __init__(self, parent: Gtk.Window | None = None) -> None:
        super().__init__(
            title="Bölme İşlemi",
            transient_for=parent,
            modal=True,
            default_width=690,
            default_height=395,
            resizable=False,
        )
        self.add_css_class("operation-window")
        setup_window_icon(self)
        center_window_on_map(self, 690, 395)

        self.bolme_actions = BolmeActions()
        self.random = random.Random()
        self.mevcut_bolunen = 0
        self.mevcut_bolen = 0
        self.mevcut_bolum = 0
        self.mevcut_kalan = 0

        root_box = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=10)
        root_box.set_margin_top(12)
        root_box.set_margin_bottom(16)
        root_box.set_margin_start(20)
        root_box.set_margin_end(20)
        self.set_child(root_box)

        # İçerik Alanı
        content_box = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=22)
        content_box.set_hexpand(True)
        content_box.set_vexpand(True)
        root_box.append(content_box)

        # --- SOL PANEL: Türk Usulü Bölme İşlemi Çizgisi ve Sayılar ---
        left_card = Gtk.Box(orientation=Gtk.Orientation.VERTICAL)
        left_card.add_css_class("math-display-card")
        left_card.set_valign(Gtk.Align.CENTER)
        left_card.set_hexpand(True)
        content_box.append(left_card)

        div_grid = Gtk.Grid()
        div_grid.set_row_spacing(0)
        div_grid.set_column_spacing(0)
        div_grid.set_halign(Gtk.Align.CENTER)
        div_grid.set_valign(Gtk.Align.CENTER)
        left_card.append(div_grid)

        # (0, 0): Bölünen (Sağa hizalı, sağ kenar dikey bölme çizgisi)
        cell_bolunen = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL)
        cell_bolunen.add_css_class("div-cell-bolunen")
        self.lbl_bolunen = Gtk.Label(label="")
        self.lbl_bolunen.add_css_class("math-number")
        self.lbl_bolunen.set_halign(Gtk.Align.END)
        self.lbl_bolunen.set_xalign(1.0)
        self.lbl_bolunen.set_hexpand(True)
        cell_bolunen.append(self.lbl_bolunen)
        div_grid.attach(cell_bolunen, 0, 0, 1, 1)

        # (1, 0): Bölen (Sola hizalı, alt kenar yatay bölme çizgisi)
        cell_bolen = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL)
        cell_bolen.add_css_class("div-cell-bolen")
        self.lbl_bolen = Gtk.Label(label="")
        self.lbl_bolen.add_css_class("math-number")
        self.lbl_bolen.set_halign(Gtk.Align.START)
        self.lbl_bolen.set_xalign(0.0)
        self.lbl_bolen.set_hexpand(True)
        cell_bolen.append(self.lbl_bolen)
        div_grid.attach(cell_bolen, 1, 0, 1, 1)

        # (0, 1): Bölünenin altı (Sağ kenar dikey çizginin devamı, alt kenar kalan üstü çizgisi)
        cell_middle_left = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL)
        cell_middle_left.add_css_class("div-cell-middle-left")
        div_grid.attach(cell_middle_left, 0, 1, 1, 1)

        # (1, 1): Bölüm (Sola hizalı, bölen çizgisinin altında)
        cell_bolum = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL)
        cell_bolum.add_css_class("div-cell-bolum")
        self.lbl_bolum = Gtk.Label(label="")
        self.lbl_bolum.add_css_class("math-number")
        self.lbl_bolum.set_halign(Gtk.Align.START)
        self.lbl_bolum.set_xalign(0.0)
        self.lbl_bolum.set_hexpand(True)
        cell_bolum.append(self.lbl_bolum)
        div_grid.attach(cell_bolum, 1, 1, 1, 1)

        # (0, 2): Kalan (Sağa hizalı, sol alt çizginin altında)
        cell_kalan = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL)
        cell_kalan.add_css_class("div-cell-kalan")
        self.lbl_kalan = Gtk.Label(label="")
        self.lbl_kalan.add_css_class("math-number")
        self.lbl_kalan.set_halign(Gtk.Align.END)
        self.lbl_kalan.set_xalign(1.0)
        self.lbl_kalan.set_hexpand(True)
        cell_kalan.append(self.lbl_kalan)
        div_grid.attach(cell_kalan, 0, 2, 1, 1)

        # --- SAĞ PANEL: Seçenekleri Ayarla ---
        options_frame = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=12)
        options_frame.add_css_class("options-outer-frame")
        options_frame.set_valign(Gtk.Align.CENTER)
        content_box.append(options_frame)

        frame_title = Gtk.Label(label="Seçenekleri Ayarla")
        frame_title.add_css_class("frame-title")
        frame_title.set_halign(Gtk.Align.START)
        options_frame.append(frame_title)

        # Üst Satır: [Basamak Sayıları] ve [Kalan Seçimi]
        top_groups_row = Gtk.Box(
            orientation=Gtk.Orientation.HORIZONTAL, spacing=12
        )
        options_frame.append(top_groups_row)

        # 1) Basamak Sayıları Grubu
        self.grp_basamak_sayilari = Gtk.Box(
            orientation=Gtk.Orientation.VERTICAL, spacing=8
        )
        self.grp_basamak_sayilari.add_css_class("options-sub-frame")
        top_groups_row.append(self.grp_basamak_sayilari)

        basamak_title = Gtk.Label(label="Basamak Sayıları")
        basamak_title.add_css_class("sub-frame-title")
        basamak_title.set_halign(Gtk.Align.START)
        self.grp_basamak_sayilari.append(basamak_title)

        basamak_grid = Gtk.Grid()
        basamak_grid.set_row_spacing(8)
        basamak_grid.set_column_spacing(10)
        self.grp_basamak_sayilari.append(basamak_grid)

        lbl_bolunen_basamak = Gtk.Label(label="Bölünen:")
        lbl_bolunen_basamak.add_css_class("option-label")
        lbl_bolunen_basamak.set_halign(Gtk.Align.START)

        adj_bolunen = Gtk.Adjustment(
            value=2, lower=1, upper=4, step_increment=1, page_increment=1
        )
        self.num_bolunen_basamak = Gtk.SpinButton(
            adjustment=adj_bolunen, climb_rate=1, digits=0
        )

        lbl_bolen_basamak = Gtk.Label(label="Bölen:")
        lbl_bolen_basamak.add_css_class("option-label")
        lbl_bolen_basamak.set_halign(Gtk.Align.START)

        adj_bolen = Gtk.Adjustment(
            value=1, lower=1, upper=2, step_increment=1, page_increment=1
        )
        self.num_bolen_basamak = Gtk.SpinButton(
            adjustment=adj_bolen, climb_rate=1, digits=0
        )

        basamak_grid.attach(lbl_bolunen_basamak, 0, 0, 1, 1)
        basamak_grid.attach(self.num_bolunen_basamak, 1, 0, 1, 1)
        basamak_grid.attach(lbl_bolen_basamak, 0, 1, 1, 1)
        basamak_grid.attach(self.num_bolen_basamak, 1, 1, 1, 1)

        # 2) Kalan Seçimi Grubu
        self.grp_kalan_secimi = Gtk.Box(
            orientation=Gtk.Orientation.VERTICAL, spacing=8
        )
        self.grp_kalan_secimi.add_css_class("options-sub-frame")
        top_groups_row.append(self.grp_kalan_secimi)

        kalan_title = Gtk.Label(label="Kalan Seçimi")
        kalan_title.add_css_class("sub-frame-title")
        kalan_title.set_halign(Gtk.Align.START)
        self.grp_kalan_secimi.append(kalan_title)

        self.rdbtn_kalanli = Gtk.CheckButton(label="Kalanlı")
        self.rdbtn_kalansiz = Gtk.CheckButton(label="Kalansız")
        self.rdbtn_kalansiz.set_group(self.rdbtn_kalanli)

        self.grp_kalan_secimi.append(self.rdbtn_kalanli)
        self.grp_kalan_secimi.append(self.rdbtn_kalansiz)

        # Alt Satır: Sol [Rastgele Oluştur + Cevap Göster], Sağ [Oluştur Butonu]
        bottom_controls_row = Gtk.Box(
            orientation=Gtk.Orientation.HORIZONTAL, spacing=12
        )
        options_frame.append(bottom_controls_row)

        bottom_left_col = Gtk.Box(
            orientation=Gtk.Orientation.VERTICAL, spacing=8
        )
        bottom_left_col.set_hexpand(True)
        bottom_controls_row.append(bottom_left_col)

        self.chbox_rastgele_olustur = Gtk.CheckButton(label="Rastgele Oluştur")
        self.chbox_rastgele_olustur.set_halign(Gtk.Align.START)
        bottom_left_col.append(self.chbox_rastgele_olustur)

        # Cevap Göster Grubu
        self.grp_cevap_goster = Gtk.Box(
            orientation=Gtk.Orientation.VERTICAL, spacing=4
        )
        self.grp_cevap_goster.add_css_class("options-sub-frame")
        bottom_left_col.append(self.grp_cevap_goster)

        cevap_title = Gtk.Label(label="Cevap Göster")
        cevap_title.add_css_class("sub-frame-title")
        cevap_title.set_halign(Gtk.Align.START)
        self.grp_cevap_goster.append(cevap_title)

        cevap_checks_row = Gtk.Box(
            orientation=Gtk.Orientation.HORIZONTAL, spacing=12
        )
        self.chbox_bolum_cevap_goster = Gtk.CheckButton(label="Bölüm")
        self.chbox_kalan_cevap_goster = Gtk.CheckButton(label="Kalan")
        cevap_checks_row.append(self.chbox_bolum_cevap_goster)
        cevap_checks_row.append(self.chbox_kalan_cevap_goster)
        self.grp_cevap_goster.append(cevap_checks_row)

        # Sağ: Oluştur Butonu
        self.btn_olustur = Gtk.Button(label="Oluştur")
        self.btn_olustur.add_css_class("create-btn")
        self.btn_olustur.add_css_class("create-btn-tall")
        self.btn_olustur.set_valign(Gtk.Align.FILL)
        bottom_controls_row.append(self.btn_olustur)

        # Sinyalleri bağla
        self.btn_olustur.connect("clicked", self.on_btn_olustur_clicked)
        self.chbox_bolum_cevap_goster.connect(
            "toggled", self.on_cevap_goster_toggled
        )
        self.chbox_kalan_cevap_goster.connect(
            "toggled", self.on_cevap_goster_toggled
        )
        self.chbox_rastgele_olustur.connect(
            "toggled", self.on_rastgele_olustur_toggled
        )

        # Varsayılan değerleri ayarla ve ilk işlemi oluştur
        self.varsayilan_degerleri_ayarla()
        self.yeni_islem_olustur()
        self.btn_olustur.grab_focus()

    def varsayilan_degerleri_ayarla(self) -> None:
        self.num_bolunen_basamak.set_value(2)
        self.num_bolen_basamak.set_value(1)
        self.rdbtn_kalansiz.set_active(True)
        self.chbox_rastgele_olustur.set_active(False)
        self.kontrolleri_aktif_pasif_yap()

    def on_btn_olustur_clicked(self, _btn: Gtk.Button) -> None:
        self.yeni_islem_olustur()

    def yeni_islem_olustur(self) -> None:
        if self.chbox_rastgele_olustur.get_active():
            bolen_basamak = self.random.randint(1, 2)
            bolunen_basamak = self.random.randint(bolen_basamak, 4)
            kalansiz_mi = self.random.randint(0, 1) == 0

            self.num_bolunen_basamak.set_value(bolunen_basamak)
            self.num_bolen_basamak.set_value(bolen_basamak)
            if kalansiz_mi:
                self.rdbtn_kalansiz.set_active(True)
            else:
                self.rdbtn_kalanli.set_active(True)
        else:
            bolunen_basamak = int(self.num_bolunen_basamak.get_value())
            bolen_basamak = int(self.num_bolen_basamak.get_value())
            kalansiz_mi = self.rdbtn_kalansiz.get_active()

            if bolunen_basamak < bolen_basamak:
                show_warning_dialog(
                    self,
                    "Geçersiz Basamak Sayısı",
                    "Bölünen basamak sayısı bölen basamak sayısından küçük olamaz!\n\n"
                    "Lütfen bölünen basamak sayısını artırın veya bölen basamak sayısını azaltın.",
                )
                return

        (
            bolunen,
            bolen,
            bolum,
            kalan,
        ) = self.bolme_actions.bolme_islemi_olustur(
            bolunen_basamak, bolen_basamak, kalansiz_mi
        )
        self.mevcut_bolunen = bolunen
        self.mevcut_bolen = bolen
        self.mevcut_bolum = bolum
        self.mevcut_kalan = kalan

        self.lbl_bolunen.set_label(str(self.mevcut_bolunen))
        self.cevaplari_guncelle()

    def cevaplari_guncelle(self) -> None:
        self.lbl_bolen.set_label(str(self.mevcut_bolen))

        if self.chbox_bolum_cevap_goster.get_active():
            self.lbl_bolum.set_label(str(self.mevcut_bolum))
        else:
            self.lbl_bolum.set_label("")

        if self.chbox_kalan_cevap_goster.get_active():
            if self.rdbtn_kalansiz.get_active():
                self.lbl_kalan.set_label("0")
            else:
                self.lbl_kalan.set_label(str(self.mevcut_kalan))
        else:
            self.lbl_kalan.set_label("")

    def on_cevap_goster_toggled(self, _check: Gtk.CheckButton) -> None:
        self.cevaplari_guncelle()

    def on_rastgele_olustur_toggled(self, _check: Gtk.CheckButton) -> None:
        self.kontrolleri_aktif_pasif_yap()

    def kontrolleri_aktif_pasif_yap(self) -> None:
        rastgele_mi = self.chbox_rastgele_olustur.get_active()
        self.grp_basamak_sayilari.set_sensitive(not rastgele_mi)
        self.grp_kalan_secimi.set_sensitive(not rastgele_mi)
        self.grp_cevap_goster.set_sensitive(True)
