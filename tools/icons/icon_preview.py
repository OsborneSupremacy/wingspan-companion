"""Renders a contact sheet of the icon set plus mock 1-inch cards, for review."""
import pathlib, subprocess, sys, tempfile
from PIL import Image, ImageDraw, ImageFont

ICONS = pathlib.Path(sys.argv[1])
OUT = pathlib.Path(sys.argv[2])
FONT = "/usr/share/fonts/truetype/dejavu/DejaVuSansCondensed.ttf"
FONT_B = "/usr/share/fonts/truetype/dejavu/DejaVuSansCondensed-Bold.ttf"
tmp = pathlib.Path(tempfile.mkdtemp())


def render(svg_path_or_text, px, name):
    src = tmp / f"{name}.svg"
    if isinstance(svg_path_or_text, pathlib.Path):
        src = svg_path_or_text
    else:
        src.write_text(svg_path_or_text)
    dst = tmp / f"{name}-{px}.png"
    subprocess.run(["rsvg-convert", "-w", str(px), "-h", str(px), "-o", str(dst), str(src)], check=True)
    return Image.open(dst).convert("RGBA")


def inner(name):
    t = (ICONS / f"{name}.svg").read_text()
    return t[t.index(">") + 1:t.rindex("</svg>")]


GROUPS = [
    ("Birds & cards", ["bird-card", "hand-cards", "tucked-card", "bonus-card", "hummingbird", "beak-right", "beak-left", "predator", "wingspan", "points-feather"]),
    ("Eggs & nests", ["egg", "egg-set", "nest-bowl", "nest-cavity", "nest-ground", "nest-platform"]),
    ("Habitats & food", ["habitat-forest", "habitat-grassland", "habitat-wetland", "food-invertebrate", "food-seed", "food-fruit", "food-fish", "food-rodent", "food-any", "food-cached"]),
    ("Powers", ["power-brown", "power-white", "power-pink", "power-teal", "power-yellow"]),
    ("Hummingbird lanes", ["symbol-bee", "symbol-flower", "symbol-gem", "symbol-drop", "symbol-diamond"]),
    ("Tableau, actions, duet, modifiers", ["column", "row", "action-cube", "map-edge", "duet-token", "plus", "not", "no-goal"]),
]

# ---- mock 1-inch cards (100 units = 1 inch) ----
def card_svg(icon_rows, label, duet=False, name_style=False, mark="core"):
    corner = "#d79a92" if duet else "#bdb5a8"
    parts = [f'<rect width="100" height="100" fill="#ffffff"/>']
    for x, y in [(0, 0), (100, 0), (0, 100), (100, 100)]:
        parts.append(f'<circle cx="{x}" cy="{y}" r="17" fill="{corner}"/>')
    parts.append('<rect x="0.5" y="0.5" width="99" height="99" fill="none" stroke="#cfc8bc"/>')
    y = 14
    if name_style:
        lines = label
        y0 = 50 - (len(lines) - 1) * 7
        for i, ln in enumerate(lines):
            parts.append(f'<text x="50" y="{y0 + i * 14}" font-family="DejaVu Sans Condensed" font-weight="bold" font-size="11.5" text-anchor="middle" fill="#2d2a26">{ln}</text>')
    else:
        for row in icon_rows:
            if row == "LABEL":
                for i, ln in enumerate(label):
                    parts.append(f'<text x="50" y="{y + 8 + i * 10}" font-family="DejaVu Sans Condensed" font-weight="bold" font-size="9.5" text-anchor="middle" fill="#2d2a26">{ln}</text>')
                y += 4 + 10 * len(label)
                continue
            size = 26 if len(row) <= 2 else (20 if len(row) <= 3 else 15)
            total = size * len(row) + 2 * (len(row) - 1)
            x = 50 - total / 2
            for n in row:
                parts.append(f'<g transform="translate({x} {y}) scale({size / 48})">{inner(n)}</g>')
                x += size + 2
            y += size + 3
    parts.append(f'<text x="50" y="95" font-family="DejaVu Sans Condensed" font-size="6" text-anchor="middle" fill="#8a8378">{mark}</text>')
    return f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 100 100">{"".join(parts)}</svg>'


MOCKS = [
    ("Eggs in forest", card_svg([["egg"], "LABEL", ["habitat-forest"]], ["IN"], mark="core")),
    ("Bowl birds with eggs", card_svg([["nest-bowl", "bird-card"], "LABEL", ["egg"]], ["WITH"], mark="core")),
    ("Fish + rodent in cost", card_svg([["food-fish", "plus", "food-rodent"], "LABEL"], ["IN FOOD COST", "OF YOUR BIRDS"], mark="OE")),
    ("Tokens on edge (duet)", card_svg([["duet-token"], "LABEL", ["map-edge"]], ["ON EDGE OF MAP"], duet=True, mark="A")),
    ("Sitting Duck (name style)", card_svg([], ["'SITTING", "DUCK'"], name_style=True, mark="fan")),
]

CELL, ICON, PAD = 150, 96, 30
cols = 10
title_font = ImageFont.truetype(FONT_B, 30)
head_font = ImageFont.truetype(FONT_B, 20)
lab_font = ImageFont.truetype(FONT, 15)
rows_px = sum(((len(g) + cols - 1) // cols) * CELL + 40 for _, g in GROUPS)
MOCK_PX = 276
H = 70 + rows_px + 60 + MOCK_PX + 160
W = PAD * 2 + cols * CELL
sheet = Image.new("RGB", (W, H), "#f6f3ee")
d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "Wingspan Companion — icon set draft v0.1 (48×48 grid, 44 icons)", font=title_font, fill="#2d2a26")
y = 80
for title, names in GROUPS:
    d.text((PAD, y), title, font=head_font, fill="#5a554e")
    y += 32
    for i, n in enumerate(names):
        cx = PAD + (i % cols) * CELL
        cy = y + (i // cols) * CELL
        d.rounded_rectangle((cx + 8, cy, cx + CELL - 8, cy + CELL - 20), 10, fill="#ffffff")
        im = render(ICONS / f"{n}.svg", ICON, n)
        sheet.paste(im, (cx + (CELL - ICON) // 2, cy + 10), im)
        tw = d.textlength(n, font=lab_font)
        d.text((cx + (CELL - tw) / 2, cy + ICON + 14), n, font=lab_font, fill="#2d2a26")
    y += ((len(names) + cols - 1) // cols) * CELL + 8

d.text((PAD, y + 10), "Mock 1-inch cards (enlarged; each tile prints at 1 in × 1 in)", font=head_font, fill="#5a554e")
y += 50
x = PAD
for label, svgtext in MOCKS:
    im = render(svgtext, MOCK_PX, label.replace(" ", "_").replace("(", "").replace(")", ""))
    sheet.paste(im, (x, y), im)
    tw = d.textlength(label, font=lab_font)
    d.text((x + (MOCK_PX - tw) / 2, y + MOCK_PX + 8), label, font=lab_font, fill="#2d2a26")
    x += MOCK_PX + 18
sheet.save(OUT)
print(OUT, sheet.size)
