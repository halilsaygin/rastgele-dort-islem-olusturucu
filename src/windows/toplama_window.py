import random
from typing import List
import gi

gi.require_version("Gtk", "4.0")
from gi.repository import Gtk

from ..operations.toplama_actions import ToplamaActions
from .base_window import setup_window_icon, center_window_on_map

class ToplamaWindow(Gtk.Window):
    """Toplama İşlemi penceresi (Form_Toplama karşılığı)."""

    def __init__(self, parent: Gtk.Window | None = None) -> None:
        super().__init__(
            title="Toplama İşlemi",
            transient_for=parent,
            modal=True,
            default_width=580,
            default_height=410,
            resizable=False,
        )
        self.add_css_class("operation-window")
        setup_window_icon(self)
        center_window_on_map(self, 580, 410)

        self.toplama_actions = ToplamaActions()
        self.random = random.Random()

        root_box = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=10)
        root_box.set_margin_top(12)
        root_box.set_margin_bottom(16)
        root_box.set_margin_start(20)
        root_box.set_margin_end(20)
        self.set_child(root_box)

        # İçerik Alanı (Sol: İşlem Görünümü, Sağ: Seçenekleri Ayarla)
        content_box = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=24)
        content_box.set_hexpand(True)
        content_box.set_vexpand(True)
        root_box.append(content_box)

        # --- SOL PANEL: Sayılar, + İşareti, Çizgi ve Sonuç ---
        left_box = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=2)
        left_box.add_css_class("math-display-card")
        left_box.set_valign(Gtk.Align.CENTER)
        left_box.set_hexpand(True)
        content_box.append(left_box)

        # Yukarıdan aşağıya 4, 3, 2, 1 toplanan etiketleri
        self.lbl_toplanan_4 = Gtk.Label(label="")
        self.lbl_toplanan_3 = Gtk.Label(label="")
        self.lbl_toplanan_2 = Gtk.Label(label="")
        self.lbl_toplanan_1 = Gtk.Label(label="")

        for lbl in (
            self.lbl_toplanan_4,
            self.lbl_toplanan_3,
            self.lbl_toplanan_2,
        ):
            lbl.add_css_class("math-number")
            lbl.set_halign(Gtk.Align.END)
            lbl.set_xalign(1.0)
            left_box.append(lbl)

        # En alt toplanan satırı: Solunda "+" işareti, sağında lbl_toplanan_1
        bottom_operand_row = Gtk.Box(
            orientation=Gtk.Orientation.HORIZONTAL, spacing=8
        )
        self.lbl_isaret = Gtk.Label(label="+")
        self.lbl_isaret.add_css_class("math-operator")
        self.lbl_isaret.set_halign(Gtk.Align.START)
        self.lbl_isaret.set_valign(Gtk.Align.END)

        self.lbl_toplanan_1.add_css_class("math-number")
        self.lbl_toplanan_1.set_halign(Gtk.Align.END)
        self.lbl_toplanan_1.set_xalign(1.0)
        self.lbl_toplanan_1.set_hexpand(True)

        bottom_operand_row.append(self.lbl_isaret)
        bottom_operand_row.append(self.lbl_toplanan_1)
        left_box.append(bottom_operand_row)

        # İşlem Çizgisi
        self.lbl_cizgi = Gtk.Box()
        self.lbl_cizgi.add_css_class("math-line")
        self.lbl_cizgi.set_size_request(210, 5)
        left_box.append(self.lbl_cizgi)

        # Sonuç Satırı (Sabit yükseklikli kutu içinde, gizlendiğinde kayma yapmaz)
        sonuc_holder = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL)
        sonuc_holder.set_size_request(210, 52)
        self.lbl_sonuc = Gtk.Label(label="")
        self.lbl_sonuc.add_css_class("math-result")
        self.lbl_sonuc.set_halign(Gtk.Align.END)
        self.lbl_sonuc.set_xalign(1.0)
        self.lbl_sonuc.set_hexpand(True)
        self.lbl_sonuc.set_visible(False)
        sonuc_holder.append(self.lbl_sonuc)
        left_box.append(sonuc_holder)

        # --- SAĞ PANEL: Seçenekleri Ayarla + Cevabı Göster ---
        right_column = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=10)
        right_column.set_valign(Gtk.Align.CENTER)
        content_box.append(right_column)

        options_frame = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=12)
        options_frame.add_css_class("options-outer-frame")
        right_column.append(options_frame)

        frame_title = Gtk.Label(label="Seçenekleri Ayarla")
        frame_title.add_css_class("frame-title")
        frame_title.set_halign(Gtk.Align.START)
        options_frame.append(frame_title)

        # Toplanan Sayısı kutusu
        count_sub_frame = Gtk.Box(
            orientation=Gtk.Orientation.HORIZONTAL, spacing=12
        )
        count_sub_frame.add_css_class("options-sub-frame")

        lbl_toplanan_sayisi = Gtk.Label(label="Toplanan Sayısı:")
        lbl_toplanan_sayisi.add_css_class("option-label")
        lbl_toplanan_sayisi.set_halign(Gtk.Align.START)
        lbl_toplanan_sayisi.set_hexpand(True)

        adj_count = Gtk.Adjustment(
            value=2, lower=2, upper=4, step_increment=1, page_increment=1
        )
        self.num_toplanan_sayisi = Gtk.SpinButton(
            adjustment=adj_count, climb_rate=1, digits=0
        )
        self.num_toplanan_sayisi.set_valign(Gtk.Align.CENTER)

        count_sub_frame.append(lbl_toplanan_sayisi)
        count_sub_frame.append(self.num_toplanan_sayisi)
        options_frame.append(count_sub_frame)

        # Basamak Sayıları kutusu
        digits_sub_frame = Gtk.Box(
            orientation=Gtk.Orientation.VERTICAL, spacing=8
        )
        digits_sub_frame.add_css_class("options-sub-frame")

        digits_title = Gtk.Label(label="Basamak Sayıları")
        digits_title.add_css_class("sub-frame-title")
        digits_title.set_halign(Gtk.Align.START)
        digits_sub_frame.append(digits_title)

        digits_spins_box = Gtk.Box(
            orientation=Gtk.Orientation.HORIZONTAL, spacing=8
        )
        digits_spins_box.set_halign(Gtk.Align.START)

        self.num_toplanan_1 = self._create_digit_spin()
        self.num_toplanan_2 = self._create_digit_spin()
        self.num_toplanan_3 = self._create_digit_spin()
        self.num_toplanan_4 = self._create_digit_spin()

        for spin in (
            self.num_toplanan_1,
            self.num_toplanan_2,
            self.num_toplanan_3,
            self.num_toplanan_4,
        ):
            digits_spins_box.append(spin)

        digits_sub_frame.append(digits_spins_box)
        options_frame.append(digits_sub_frame)

        # Rastgele Oluştur CheckButton
        self.chbox_rastgele_olustur = Gtk.CheckButton(label="Rastgele Oluştur")
        self.chbox_rastgele_olustur.set_halign(Gtk.Align.CENTER)
        options_frame.append(self.chbox_rastgele_olustur)

        # Oluştur Butonu
        self.btn_olustur = Gtk.Button(label="Oluştur")
        self.btn_olustur.add_css_class("create-btn")
        self.btn_olustur.set_halign(Gtk.Align.CENTER)
        options_frame.append(self.btn_olustur)

        # Cevabı Göster CheckButton (Seçenekler kutusunun altında)
        self.chbox_sonuc_goster = Gtk.CheckButton(label="Cevabı Göster")
        self.chbox_sonuc_goster.set_halign(Gtk.Align.START)
        right_column.append(self.chbox_sonuc_goster)

        # Sinyalleri bağla
        self.chbox_rastgele_olustur.connect(
            "toggled", self.on_rastgele_olustur_toggled
        )
        self.btn_olustur.connect("clicked", self.on_btn_olustur_clicked)
        self.chbox_sonuc_goster.connect(
            "toggled", self.on_sonuc_goster_toggled
        )
        self.num_toplanan_sayisi.connect(
            "value-changed", self.on_toplanan_sayisi_changed
        )

        # Başlangıç durumu
        self.toplanan_sayisini_guncelle()
        self.sayilari_olustur()
        self.btn_olustur.grab_focus()

    def _create_digit_spin(self) -> Gtk.SpinButton:
        adj = Gtk.Adjustment(
            value=2, lower=1, upper=5, step_increment=1, page_increment=1
        )
        spin = Gtk.SpinButton(
            adjustment=adj,
            climb_rate=1,
            digits=0,
            orientation=Gtk.Orientation.VERTICAL,
        )
        spin.add_css_class("compact-spin")
        return spin

    def on_rastgele_olustur_toggled(self, _check: Gtk.CheckButton) -> None:
        rastgele = self.chbox_rastgele_olustur.get_active()

        self.num_toplanan_sayisi.set_sensitive(not rastgele)
        self.num_toplanan_1.set_sensitive(not rastgele)
        self.num_toplanan_2.set_sensitive(not rastgele)
        self.num_toplanan_3.set_sensitive(not rastgele)
        self.num_toplanan_4.set_sensitive(not rastgele)

        if rastgele:
            self.num_toplanan_sayisi.set_value(self.random.randint(2, 4))
            self.toplanan_sayisini_guncelle()

    def on_btn_olustur_clicked(self, _btn: Gtk.Button) -> None:
        self.sayilari_olustur()

    def sayilari_olustur(self) -> None:
        if self.chbox_rastgele_olustur.get_active():
            (
                toplananlar,
                toplam,
                toplanan_sayisi,
                basamak_sayilari,
            ) = self.toplama_actions.rastgele_toplama_islemi_olustur()

            self.num_toplanan_sayisi.set_value(toplanan_sayisi)
            spins = [
                self.num_toplanan_1,
                self.num_toplanan_2,
                self.num_toplanan_3,
                self.num_toplanan_4,
            ]
            for i, basamak in enumerate(basamak_sayilari):
                spins[i].set_value(basamak)

            self.toplanan_sayisini_guncelle()
            self.sayilari_ekranda_goster(toplananlar, toplam)
        else:
            toplanan_sayisi = int(self.num_toplanan_sayisi.get_value())
            all_spins = [
                self.num_toplanan_1,
                self.num_toplanan_2,
                self.num_toplanan_3,
                self.num_toplanan_4,
            ]
            basamak_sayilari = [
                int(all_spins[i].get_value()) for i in range(toplanan_sayisi)
            ]

            toplananlar, toplam = self.toplama_actions.toplama_islemi_olustur(
                toplanan_sayisi, basamak_sayilari
            )
            self.sayilari_ekranda_goster(toplananlar, toplam)

    def sayilari_ekranda_goster(
        self, toplananlar: List[int], toplam: int
    ) -> None:
        self.lbl_toplanan_1.set_label("")
        self.lbl_toplanan_2.set_label("")
        self.lbl_toplanan_3.set_label("")
        self.lbl_toplanan_4.set_label("")

        # Yukarıdan aşağıya 4, 3, 2, 1 sırasıyla hizalanır (son toplanan lbl_toplanan_1'e gelir)
        labels = [
            self.lbl_toplanan_1,
            self.lbl_toplanan_2,
            self.lbl_toplanan_3,
            self.lbl_toplanan_4,
        ]
        count = len(toplananlar)
        for i, sayi in enumerate(toplananlar):
            target_idx = count - 1 - i
            if 0 <= target_idx < len(labels):
                labels[target_idx].set_label(str(sayi))

        self.lbl_sonuc.set_label(str(toplam))
        self.lbl_sonuc.set_visible(self.chbox_sonuc_goster.get_active())

    def on_sonuc_goster_toggled(self, _check: Gtk.CheckButton) -> None:
        self.lbl_sonuc.set_visible(self.chbox_sonuc_goster.get_active())

    def on_toplanan_sayisi_changed(self, _spin: Gtk.SpinButton) -> None:
        self.toplanan_sayisini_guncelle()

    def toplanan_sayisini_guncelle(self) -> None:
        toplanan_sayisi = int(self.num_toplanan_sayisi.get_value())

        self.num_toplanan_1.set_visible(True)
        self.num_toplanan_2.set_visible(toplanan_sayisi >= 2)
        self.num_toplanan_3.set_visible(toplanan_sayisi >= 3)
        self.num_toplanan_4.set_visible(toplanan_sayisi >= 4)

        if toplanan_sayisi < 4:
            self.lbl_toplanan_4.set_label("")
        if toplanan_sayisi < 3:
            self.lbl_toplanan_3.set_label("")
        if toplanan_sayisi < 2:
            self.lbl_toplanan_2.set_label("")
