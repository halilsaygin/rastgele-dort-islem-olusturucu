import gi

gi.require_version("Gtk", "4.0")
from gi.repository import Gtk

from .base_window import (
    get_base_dir,
    load_app_stylesheet,
    setup_window_icon,
    center_window_on_map,
)
from .toplama_window import ToplamaWindow
from .cikarma_window import CikarmaWindow
from .carpma_window import CarpmaWindow
from .bolme_window import BolmeWindow

class MainWindow(Gtk.ApplicationWindow):
    """Ana pencere: Toplama, Çıkarma, Çarpma ve Bölme seçim ekranı."""

    def __init__(self, application: Gtk.Application) -> None:
        super().__init__(
            application=application,
            title="Dört İşlem Oluşturucu",
            default_width=450,
            default_height=320,
        )
        self.add_css_class("main-window")

        self.base_dir = get_base_dir()
        load_app_stylesheet(self.base_dir)
        setup_window_icon(self, self.base_dir)
        center_window_on_map(self, 450, 320)

        self._child_windows: list[Gtk.Window] = []

        # 2x2 Grid Layout (TableLayoutPanel karşılığı)
        grid = Gtk.Grid()
        grid.set_row_homogeneous(True)
        grid.set_column_homogeneous(True)
        grid.set_row_spacing(18)
        grid.set_column_spacing(18)
        grid.set_margin_top(20)
        grid.set_margin_bottom(20)
        grid.set_margin_start(20)
        grid.set_margin_end(20)
        grid.set_hexpand(True)
        grid.set_vexpand(True)
        self.set_child(grid)

        # Toplama Butonu (Sol Üst: 0, 0)
        self.btn_toplama = Gtk.Button(label="Toplama")
        self.btn_toplama.add_css_class("main-menu-btn")
        self.btn_toplama.connect("clicked", self.on_btn_toplama_clicked)
        grid.attach(self.btn_toplama, 0, 0, 1, 1)

        # Çıkarma Butonu (Sağ Üst: 1, 0)
        self.btn_cikarma = Gtk.Button(label="Çıkarma")
        self.btn_cikarma.add_css_class("main-menu-btn")
        self.btn_cikarma.connect("clicked", self.on_btn_cikarma_clicked)
        grid.attach(self.btn_cikarma, 1, 0, 1, 1)

        # Çarpma Butonu (Sol Alt: 0, 1)
        self.btn_carpma = Gtk.Button(label="Çarpma")
        self.btn_carpma.add_css_class("main-menu-btn")
        self.btn_carpma.connect("clicked", self.on_btn_carpma_clicked)
        grid.attach(self.btn_carpma, 0, 1, 1, 1)

        # Bölme Butonu (Sağ Alt: 1, 1)
        self.btn_bolme = Gtk.Button(label="Bölme")
        self.btn_bolme.add_css_class("main-menu-btn")
        self.btn_bolme.connect("clicked", self.on_btn_bolme_clicked)
        grid.attach(self.btn_bolme, 1, 1, 1, 1)

    def _open_child_window(self, window_cls: type[Gtk.Window]) -> None:
        win = window_cls(parent=self)
        self._child_windows.append(win)
        win.connect(
            "close-request",
            lambda w: self._child_windows.remove(w)
            if w in self._child_windows
            else False,
        )
        win.present()

    def on_btn_toplama_clicked(self, _button: Gtk.Button) -> None:
        self._open_child_window(ToplamaWindow)

    def on_btn_cikarma_clicked(self, _button: Gtk.Button) -> None:
        self._open_child_window(CikarmaWindow)

    def on_btn_carpma_clicked(self, _button: Gtk.Button) -> None:
        self._open_child_window(CarpmaWindow)

    def on_btn_bolme_clicked(self, _button: Gtk.Button) -> None:
        self._open_child_window(BolmeWindow)
