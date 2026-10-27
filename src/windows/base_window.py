import ctypes
import os
import subprocess
import warnings
import gi

gi.require_version("Gtk", "4.0")
from gi.repository import Gtk, Gdk, GLib

try:
    gi.require_version("GdkX11", "4.0")
    from gi.repository import GdkX11  # noqa: F401
except Exception:
    GdkX11 = None


def get_base_dir() -> str:
    return os.path.dirname(
        os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
    )


def load_app_stylesheet(base_dir: str | None = None) -> None:
    if base_dir is None:
        base_dir = get_base_dir()
    style_path = os.path.join(base_dir, "resources", "styles", "style.css")
    if os.path.exists(style_path):
        css_provider = Gtk.CssProvider()
        css_provider.load_from_path(style_path)
        display = Gdk.Display.get_default()
        if display is not None:
            Gtk.StyleContext.add_provider_for_display(
                display,
                css_provider,
                Gtk.STYLE_PROVIDER_PRIORITY_APPLICATION,
            )


def setup_window_icon(window: Gtk.Window, base_dir: str | None = None) -> None:
    if base_dir is None:
        base_dir = get_base_dir()
    icon_dir = os.path.join(base_dir, "resources", "icons")
    display = Gdk.Display.get_default()
    if display is not None and os.path.isdir(icon_dir):
        icon_theme = Gtk.IconTheme.get_for_display(display)
        icon_theme.add_search_path(icon_dir)
    window.set_icon_name("app_icon")


def _move_x11_window(xid: int, x: int, y: int) -> bool:
    try:
        xlib = ctypes.cdll.LoadLibrary("libX11.so.6")
        xlib.XOpenDisplay.argtypes = [ctypes.c_char_p]
        xlib.XOpenDisplay.restype = ctypes.c_void_p
        xlib.XMoveWindow.argtypes = [
            ctypes.c_void_p,
            ctypes.c_ulong,
            ctypes.c_int,
            ctypes.c_int,
        ]
        xlib.XFlush.argtypes = [ctypes.c_void_p]
        xlib.XCloseDisplay.argtypes = [ctypes.c_void_p]

        dpy = xlib.XOpenDisplay(None)
        if dpy:
            xlib.XMoveWindow(dpy, ctypes.c_ulong(xid), x, y)
            xlib.XFlush(dpy)
            xlib.XCloseDisplay(dpy)
            return True
    except Exception:
        pass

    for cmd in (
        ["xdotool", "windowmove", str(xid), str(x), str(y)],
        ["wmctrl", "-i", "-r", hex(xid), "-e", f"0,{x},{y},-1,-1"],
    ):
        try:
            res = subprocess.run(
                cmd,
                stdout=subprocess.DEVNULL,
                stderr=subprocess.DEVNULL,
            )
            if res.returncode == 0:
                return True
        except Exception:
            continue
    return False


def center_window_on_map(
    window: Gtk.Window, default_width: int, default_height: int
) -> None:
    def _on_map(_widget: Gtk.Widget) -> None:
        GLib.idle_add(_center)
        GLib.timeout_add(40, _center)

    def _center() -> bool:
        try:
            display = window.get_display()
            surface = window.get_surface()
            if display is None or surface is None:
                return GLib.SOURCE_REMOVE

            monitor = display.get_monitor_at_surface(surface)
            if monitor is None:
                monitors = display.get_monitors()
                if monitors.get_n_items() > 0:
                    monitor = monitors.get_item(0)
            if monitor is None:
                return GLib.SOURCE_REMOVE

            geo = monitor.get_geometry()
            width = window.get_width() or default_width
            height = window.get_height() or default_height
            x = geo.x + max(0, (geo.width - width) // 2)
            y = geo.y + max(0, (geo.height - height) // 2)

            if hasattr(surface, "get_xid"):
                with warnings.catch_warnings():
                    warnings.simplefilter("ignore", DeprecationWarning)
                    xid = surface.get_xid()
                _move_x11_window(xid, x, y)
        except Exception:
            pass
        return GLib.SOURCE_REMOVE

    window.connect("map", _on_map)


def show_warning_dialog(
    parent: Gtk.Window, title: str, message: str
) -> None:
    if hasattr(Gtk, "AlertDialog"):
        dialog = Gtk.AlertDialog()
        dialog.set_message(title)
        dialog.set_detail(message)
        dialog.set_buttons(["Tamam"])
        dialog.set_default_button(0)
        dialog.set_modal(True)
        dialog.show(parent)
    else:
        msg_dialog = Gtk.MessageDialog(
            transient_for=parent,
            modal=True,
            message_type=Gtk.MessageType.WARNING,
            buttons=Gtk.ButtonsType.OK,
            text=title,
            secondary_text=message,
        )
        msg_dialog.connect("response", lambda d, _r: d.destroy())
        msg_dialog.present()
