import gi

gi.require_version("Gtk", "4.0")
from gi.repository import Gtk

from ..operations.cikarma_actions import CikarmaActions
from .base_window import (
    setup_window_icon,
    center_window_on_map,
    show_warning_dialog,
)

class CikarmaWindow(Gtk.Window):
    """Çıkarma İşlemi penceresi (Form_Cikarma karşılığı)."""

    def __init__(self, parent: Gtk.Window | None = None) -> None:
        super().__init__(
            title="Çıkarma İşlemi",
            transient_for=parent,
            modal=True,
            default_width=520,
            default_height=390,
            resizable=False,
        )
        self.add_css_class("operation-window")
        setup_window_icon(self)
        center_window_on_map(self, 520, 390)

        self.cikarma_actions = CikarmaActions()
        self.mevcut_eksilen = 0
        self.mevcut_cikan = 0
        self.mevcut_sonuc = 0

        root_box = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=10)
        root_box.set_margin_top(12)
        root_box.set_margin_bottom(16)
        root_box.set_margin_start(20)
        root_box.set_margin_end(20)
        self.set_child(root_box)

        # İçerik Alanı
        content_box = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=24)
        content_box.set_hexpand(True)
        content_box.set_vexpand(True)
        root_box.append(content_box)

        # --- SOL PANEL: İşlem Alanı + Cevabı Göster ---
        left_column = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=12)
        left_column.set_valign(Gtk.Align.CENTER)
        left_column.set_hexpand(True)
        content_box.append(left_column)

        math_card = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=4)
        math_card.add_css_class("math-display-card")
        left_column.append(math_card)

        self.lbl_eksilen = Gtk.Label(label="")
        self.lbl_eksilen.add_css_class("math-number")
        self.lbl_eksilen.set_halign(Gtk.Align.END)
        self.lbl_eksilen.set_xalign(1.0)
        math_card.append(self.lbl_eksilen)

        cikan_row = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=8)
        self.lbl_isaret = Gtk.Label(label="—")
        self.lbl_isaret.add_css_class("math-operator")
        self.lbl_isaret.set_halign(Gtk.Align.START)
        self.lbl_isaret.set_valign(Gtk.Align.END)

        self.lbl_cikan = Gtk.Label(label="")
        self.lbl_cikan.add_css_class("math-number")
        self.lbl_cikan.set_halign(Gtk.Align.END)
        self.lbl_cikan.set_xalign(1.0)
        self.lbl_cikan.set_hexpand(True)

        cikan_row.append(self.lbl_isaret)
        cikan_row.append(self.lbl_cikan)
        math_card.append(cikan_row)

        self.lbl_cizgi = Gtk.Box()
        self.lbl_cizgi.add_css_class("math-line")
        self.lbl_cizgi.set_size_request(210, 5)
        math_card.append(self.lbl_cizgi)

        sonuc_holder = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL)
        sonuc_holder.set_size_request(210, 52)
        self.lbl_sonuc = Gtk.Label(label="")
        self.lbl_sonuc.add_css_class("math-result")
        self.lbl_sonuc.set_halign(Gtk.Align.END)
        self.lbl_sonuc.set_xalign(1.0)
        self.lbl_sonuc.set_hexpand(True)
        self.lbl_sonuc.set_visible(False)
        sonuc_holder.append(self.lbl_sonuc)
        math_card.append(sonuc_holder)

        self.chbox_sonuc_goster = Gtk.CheckButton(label="Cevabı Göster")
        self.chbox_sonuc_goster.set_halign(Gtk.Align.CENTER)
        left_column.append(self.chbox_sonuc_goster)

        # --- SAĞ PANEL: Seçenekleri Ayarla ---
        options_frame = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=12)
        options_frame.add_css_class("options-outer-frame")
        options_frame.set_valign(Gtk.Align.CENTER)
        content_box.append(options_frame)

        frame_title = Gtk.Label(label="Seçenekleri Ayarla")
        frame_title.add_css_class("frame-title")
        frame_title.set_halign(Gtk.Align.START)
        options_frame.append(frame_title)

        self.grp_basamak_sayilari = Gtk.Box(
            orientation=Gtk.Orientation.VERTICAL, spacing=10
        )
        self.grp_basamak_sayilari.add_css_class("options-sub-frame")
        options_frame.append(self.grp_basamak_sayilari)

        sub_title = Gtk.Label(label="Basamak Sayıları")
        sub_title.add_css_class("sub-frame-title")
        sub_title.set_halign(Gtk.Align.START)
        self.grp_basamak_sayilari.append(sub_title)

        grid = Gtk.Grid()
        grid.set_row_spacing(10)
        grid.set_column_spacing(12)
        self.grp_basamak_sayilari.append(grid)

        lbl_eksilen_basamak = Gtk.Label(label="Eksilen:")
        lbl_eksilen_basamak.add_css_class("option-label")
        lbl_eksilen_basamak.set_halign(Gtk.Align.START)

        adj_eksilen = Gtk.Adjustment(
            value=2, lower=1, upper=6, step_increment=1, page_increment=1
        )
        self.num_eksilen_basamak = Gtk.SpinButton(
            adjustment=adj_eksilen, climb_rate=1, digits=0
        )

        lbl_cikan_basamak = Gtk.Label(label="Çıkan:")
        lbl_cikan_basamak.add_css_class("option-label")
        lbl_cikan_basamak.set_halign(Gtk.Align.START)

        adj_cikan = Gtk.Adjustment(
            value=2, lower=1, upper=6, step_increment=1, page_increment=1
        )
        self.num_cikan_basamak = Gtk.SpinButton(
            adjustment=adj_cikan, climb_rate=1, digits=0
        )

        grid.attach(lbl_eksilen_basamak, 0, 0, 1, 1)
        grid.attach(self.num_eksilen_basamak, 1, 0, 1, 1)
        grid.attach(lbl_cikan_basamak, 0, 1, 1, 1)
        grid.attach(self.num_cikan_basamak, 1, 1, 1, 1)

        self.chbox_rastgele_olustur = Gtk.CheckButton(label="Rastgele Oluştur")
        self.chbox_rastgele_olustur.set_halign(Gtk.Align.CENTER)
        options_frame.append(self.chbox_rastgele_olustur)

        self.btn_olustur = Gtk.Button(label="Oluştur")
        self.btn_olustur.add_css_class("create-btn")
        self.btn_olustur.set_halign(Gtk.Align.CENTER)
        options_frame.append(self.btn_olustur)

        # Sinyalleri bağla
        self.btn_olustur.connect("clicked", self.on_btn_olustur_clicked)
        self.chbox_sonuc_goster.connect(
            "toggled", self.on_sonuc_goster_toggled
        )
        self.chbox_rastgele_olustur.connect(
            "toggled", self.on_rastgele_olustur_toggled
        )

        self.cikarma_islemi_goster()
        self.btn_olustur.grab_focus()

    def on_btn_olustur_clicked(self, _btn: Gtk.Button) -> None:
        self.cikarma_islemi_goster()

    def cikarma_islemi_goster(self) -> None:
        if self.chbox_rastgele_olustur.get_active():
            (
                eksilen,
                cikan,
                sonuc,
                eksilen_basamak,
                cikan_basamak,
            ) = self.cikarma_actions.rastgele_cikarma_islemi_olustur()

            self.mevcut_eksilen = eksilen
            self.mevcut_cikan = cikan
            self.mevcut_sonuc = sonuc

            self.num_eksilen_basamak.set_value(eksilen_basamak)
            self.num_cikan_basamak.set_value(cikan_basamak)
        else:
            eksilen_basamak = int(self.num_eksilen_basamak.get_value())
            cikan_basamak = int(self.num_cikan_basamak.get_value())

            gecerli, hata_mesaji = self.cikarma_actions.basamak_sayisi_kontrol(
                eksilen_basamak, cikan_basamak
            )
            if not gecerli:
                show_warning_dialog(self, "Uyarı", hata_mesaji)
                return

            eksilen, cikan, sonuc = self.cikarma_actions.cikarma_islemi_olustur(
                eksilen_basamak, cikan_basamak
            )
            self.mevcut_eksilen = eksilen
            self.mevcut_cikan = cikan
            self.mevcut_sonuc = sonuc

        self.lbl_eksilen.set_label(str(self.mevcut_eksilen))
        self.lbl_cikan.set_label(str(self.mevcut_cikan))
        self.lbl_sonuc.set_label(str(self.mevcut_sonuc))
        self.lbl_sonuc.set_visible(self.chbox_sonuc_goster.get_active())

    def on_sonuc_goster_toggled(self, _check: Gtk.CheckButton) -> None:
        self.lbl_sonuc.set_visible(self.chbox_sonuc_goster.get_active())

    def on_rastgele_olustur_toggled(self, _check: Gtk.CheckButton) -> None:
        rastgele_secili = self.chbox_rastgele_olustur.get_active()
        self.grp_basamak_sayilari.set_sensitive(not rastgele_secili)
        self.num_eksilen_basamak.set_sensitive(not rastgele_secili)
        self.num_cikan_basamak.set_sensitive(not rastgele_secili)
