#!/usr/bin/env python3
import os
import sys

if os.environ.get("DISPLAY") and "GDK_BACKEND" not in os.environ:
    os.environ["GDK_BACKEND"] = "x11,wayland"

import gi

gi.require_version("Gtk", "4.0")
from gi.repository import Gtk, Gio, GLib
from src.windows.main_window import MainWindow


class RastgeleDortIslemApp(Gtk.Application):
    def __init__(self) -> None:
        super().__init__(
            application_id="tr.org.pardus.etap.rastgele-dort-islem-olusturucu",
            flags=Gio.ApplicationFlags.FLAGS_NONE,
        )
        GLib.set_application_name("Dört İşlem Oluşturucu")
        GLib.set_prgname("rastgele-dort-islem-olusturucu")

    def do_activate(self) -> None:
        win = self.props.active_window
        if not win:
            win = MainWindow(self)
        win.present()


def main() -> int:
    app = RastgeleDortIslemApp()
    return app.run(sys.argv)


if __name__ == "__main__":
    sys.exit(main())
