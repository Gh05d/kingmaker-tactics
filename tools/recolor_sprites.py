#!/usr/bin/env python3
"""Leather-and-gold recolour of the purple Wrath UI sprites (Kingmaker look, 2026-12-22).

Usage: recolor_sprites.py <dir with the original Wrath icons> <output icons dir>
The originals live unchanged in wrath-tactics/WrathTactics/Assets/icons. Always start from
them: running the script on its own output shifts the colours a second time.
Needs numpy + Pillow.
"""
import os
import sys

import numpy as np
from PIL import Image

LEATHER_HUE, GOLD_HUE = 24, 40
# Purple fill -> leather, silver/lavender/blue line work -> gold.
RECOLOR = [
    "band_mauve", "action_button_normal", "action_button_hover", "action_button_pressed",
    "tab_header_active", "tab_header_inactive", "close_button_normal", "close_button_hover",
    "close_button_pressed", "titlebar_background", "toggle_on", "toggle_off",
    "scrollbar_track", "scrollbar_handle",
]


def load(path):
    im = Image.open(path).convert("RGBA")
    a = np.array(im)
    hsv = np.array(Image.fromarray(a[..., :3]).convert("HSV")).astype(float)
    return a, hsv[..., 0] * 360 / 255, hsv[..., 1] / 255, hsv[..., 2] / 255


def save(path, h, s, v, alpha):
    hsv = np.stack([h * 255 / 360, np.clip(s, 0, 1) * 255, np.clip(v, 0, 1) * 255], -1)
    rgb = np.array(Image.fromarray(hsv.round().astype("uint8"), "HSV").convert("RGB"))
    Image.fromarray(np.dstack([rgb, alpha])).save(path, optimize=True)


def leather_gold(src, dst):
    a, h, s, v = load(src)
    is_button = "button" in src or "tab_" in src or "toggle" in src   # near-white hover frames
    cool = (h >= 180) & (h < 358)
    fill = cool & (h >= 262) & (s > 0.16)
    line = (cool & ~fill) | (s < 0.10) | (is_button & (s < 0.25) & (v > 0.7))
    # Vivid purple (active tab, hover) becomes a brighter saddle brown, muted purple dark leather.
    vivid = np.clip((s - 0.35) / 0.3, 0, 1)
    h2, s2, v2 = h.copy(), s.copy(), v.copy()
    h2[fill] = LEATHER_HUE
    s2[fill] = np.clip(s * 1.45 + 0.08, 0.38, 0.80)[fill]
    v2[fill] = (v * (0.86 + 0.42 * vivid))[fill]
    h2[line] = GOLD_HUE
    s2[line] = np.clip(0.62 - 0.22 * v, 0.36, 0.62)[line]
    v2[line] = np.clip(v * 0.90 + 0.02, 0, 1)[line]
    save(dst, h2, s2, v2, a[..., 3])


def neutral_band(src, dst):
    """Grey band for pack colours: Image.color multiplies, so any hue in the sprite would tint them."""
    a, h, s, v = load(src)
    save(dst, h * 0, s * 0, v * 1.12, a[..., 3])


def main():
    src, dst = sys.argv[1], sys.argv[2]
    for name in RECOLOR:
        leather_gold(os.path.join(src, name + ".png"), os.path.join(dst, name + ".png"))
    neutral_band(os.path.join(src, "band_mauve.png"), os.path.join(dst, "band_neutral.png"))


if __name__ == "__main__":
    main()
