"""Draws the Wingspan Companion icon set as standalone SVG files (48x48 grid)."""
import math, pathlib, sys

OUT = pathlib.Path(sys.argv[1])
OUT.mkdir(parents=True, exist_ok=True)

INK = "#2d2a26"
PAPER = "#ffffff"
CARD_BACK = "#d9d2c5"
FOREST, GRASS, WET = "#2f6b3f", "#d9a521", "#2f6fae"
NEST, NEST_LIGHT = "#7a5534", "#a77c55"
INVERT, SEED, FRUIT, FISH, RODENT = "#5f8f2f", "#c89b3c", "#b8323a", "#2a86b8", "#7d6e62"
POWER = {"brown": "#8b5a2b", "pink": "#e07aa6", "teal": "#2a9d8f", "yellow": "#e8c22e", "white": PAPER}
LANE = {"bee": "#e9b21e", "flower": "#a2329b", "gem": "#2f8a4c", "drop": "#e0632a", "diamond": "#8fc3e8"}
SW = 2.5  # standard outline width

icons = {}


def svg(body):
    return (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 48 48" width="48" height="48" '
            f'stroke-linecap="round" stroke-linejoin="round">{body}</svg>\n')


def icon(name):
    def wrap(fn):
        icons[name] = fn()
        return fn
    return wrap


# ---------- shared pieces ----------
def bird(tx=0, ty=0, s=1.0, fill=INK):
    """Perched songbird facing right, drawn on a 48 grid."""
    return (f'<g transform="translate({tx} {ty}) scale({s})">'
            f'<path d="M14 30 L5 39 L11 40 L18 33 Z" fill="{fill}"/>'
            f'<ellipse cx="22" cy="27" rx="12" ry="8" transform="rotate(-22 22 27)" fill="{fill}"/>'
            f'<circle cx="30" cy="16" r="6.5" fill="{fill}"/>'
            f'<path d="M35.5 14 L43 17 L35.5 19.5 Z" fill="{fill}"/>'
            f'<circle cx="31.5" cy="15" r="1.4" fill="{PAPER}"/>'
            f'<path d="M20 34 L18 41 M25 33 L25 41" stroke="{fill}" stroke-width="2"/>'
            f'</g>')


def card(x, y, w, h, fill=PAPER, rot=0, cx=24, cy=44):
    t = f' transform="rotate({rot} {cx} {cy})"' if rot else ""
    return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="3.5" fill="{fill}" stroke="{INK}" stroke-width="{SW}"{t}/>'


EGG_PATH = "M24 6 C33 6 38 21 38 30 C38 38 32 43 24 43 C16 43 10 38 10 30 C10 21 15 6 24 6 Z"


def egg(tx=0, ty=0, s=1.0):
    return (f'<g transform="translate({tx} {ty}) scale({s})"><path d="{EGG_PATH}" fill="{PAPER}" '
            f'stroke="{INK}" stroke-width="{SW / s:.2f}"/></g>')


def badge(color, inner):
    return f'<rect x="4" y="4" width="40" height="40" rx="10" fill="{color}"/>{inner}'


def petals(cx, cy, n, r, rx, ry, color):
    out = []
    for i in range(n):
        a = 360 / n * i
        out.append(f'<ellipse cx="{cx}" cy="{cy - r}" rx="{rx}" ry="{ry}" fill="{color}" transform="rotate({a} {cx} {cy})"/>')
    return "".join(out)


# ---------- birds & cards ----------
@icon("bird-card")
def _():
    return card(10, 4, 28, 40) + bird(10.5, 9, 0.62)


@icon("hand-cards")
def _():
    return (card(13, 8, 22, 32, rot=-18, cy=46) + card(13, 8, 22, 32, rot=0, cy=46)
            + card(13, 8, 22, 32, rot=18, cy=46) + bird(15.5, 13, 0.45))


@icon("tucked-card")
def _():
    return (card(17, 4, 24, 32, fill=CARD_BACK) + card(7, 12, 24, 32) + bird(8.5, 18, 0.45)
            + f'<path d="M36 40 L36 44 M32 41 L36 45 L40 41" stroke="{INK}" stroke-width="{SW}" fill="none"/>')


@icon("bonus-card")
def _():
    return (card(10, 4, 28, 40)
            + f'<path d="M20 26 L17 38 L21 36 L23 40 L24 28 Z M28 26 L31 38 L27 36 L25 40 L24 28 Z" fill="{FRUIT}"/>'
            + f'<circle cx="24" cy="20" r="8" fill="{GRASS}" stroke="{INK}" stroke-width="2"/>'
            + f'<path d="M24 15.5 L25.5 18.8 L29 19.2 L26.4 21.5 L27.1 25 L24 23.2 L20.9 25 L21.6 21.5 L19 19.2 L22.5 18.8 Z" fill="{PAPER}"/>')


@icon("hummingbird")
def _():
    return (f'<path d="M30 20 L46 13" stroke="{INK}" stroke-width="1.8"/>'
            f'<ellipse cx="22" cy="26" rx="11" ry="5.5" transform="rotate(-28 22 26)" fill="#2a9d8f"/>'
            f'<circle cx="29" cy="20" r="4.5" fill="#2a9d8f"/>'
            f'<path d="M18 23 C14 12 18 5 24 3 C24 10 23 17 22 23 Z" fill="#7fcbc0" stroke="{INK}" stroke-width="1.5"/>'
            f'<path d="M14 30 L6 42 L13 38 L16 33 Z" fill="#2a9d8f"/>'
            f'<circle cx="30" cy="19" r="1.1" fill="{PAPER}"/>')


@icon("beak-right")
def _():
    return (f'<circle cx="20" cy="24" r="13" fill="{PAPER}" stroke="{INK}" stroke-width="{SW}"/>'
            f'<path d="M31 18 L45 24 L31 30 Z" fill="{INK}"/>'
            f'<circle cx="23" cy="20" r="2.2" fill="{INK}"/>'
            f'<path d="M10 33 C14 37 20 38 26 36" stroke="{INK}" stroke-width="1.8" fill="none"/>')


@icon("beak-left")
def _():
    return f'<g transform="translate(48 0) scale(-1 1)">{icons["beak-right"]}</g>'


@icon("predator")
def _():
    out = []
    for (x1, y1, x2, y2) in [(9, 25, 39, 40), (39, 25, 9, 40)]:
        dx, dy = x2 - x1, y2 - y1
        n = math.hypot(dx, dy)
        px, py = -dy / n * 2.8, dx / n * 2.8
        out.append(f'<path d="M{x1} {y1} L{x2} {y2}" stroke="{INK}" stroke-width="5"/>')
        for ex, ey in [(x1, y1), (x2, y2)]:
            out.append(f'<circle cx="{ex + px:.1f}" cy="{ey + py:.1f}" r="3.3" fill="{INK}"/>'
                       f'<circle cx="{ex - px:.1f}" cy="{ey - py:.1f}" r="3.3" fill="{INK}"/>')
    out.append(f'<circle cx="24" cy="18" r="13" fill="{INK}"/>'
               f'<rect x="17" y="24" width="14" height="11" rx="3.5" fill="{INK}"/>'
               f'<ellipse cx="19" cy="18.5" rx="4" ry="4.6" fill="{PAPER}"/>'
               f'<ellipse cx="29" cy="18.5" rx="4" ry="4.6" fill="{PAPER}"/>'
               f'<path d="M24 23 L22 27 L26 27 Z" fill="{PAPER}"/>'
               f'<path d="M21 30 L21 34 M24 30 L24 34 M27 30 L27 34" stroke="{PAPER}" stroke-width="1.6"/>')
    return "".join(out)


@icon("wingspan")
def _():
    wing = "M24 26 C18 14 10 9 3 9 C5 13 7 15 9 16 C10 18 12 19 13 19 C15 21 17 22 18 22 C20 24 22 25 24 26 Z"
    return (f'<path d="{wing}" fill="{PAPER}" stroke="{INK}" stroke-width="2"/>'
            f'<path d="{wing}" fill="{PAPER}" stroke="{INK}" stroke-width="2" transform="translate(48 0) scale(-1 1)"/>'
            f'<path d="M6 36 L42 36 M6 32 L6 40 M42 32 L42 40" stroke="{INK}" stroke-width="{SW}"/>'
            f'<path d="M11 33 L6 36 L11 39 M37 33 L42 36 L37 39" stroke="{INK}" stroke-width="2" fill="none"/>')


@icon("points-feather")
def _():
    return (f'<path d="M37 5 C20 9 11 24 12 38 L14 40 C27 35 38 23 37 5 Z" fill="#e4ddd0" stroke="{INK}" stroke-width="{SW}"/>'
            f'<path d="M9 44 L31 14" stroke="{INK}" stroke-width="2"/>'
            f'<path d="M18 30 L13 29 M22 25 L16 23 M26 20 L20 17" stroke="{INK}" stroke-width="1.5"/>')


# ---------- eggs & nests ----------
@icon("egg")
def _():
    return egg()


@icon("egg-set")
def _():
    return egg(-4.2, 10.5, 0.55) + egg(10.8, 10.5, 0.55) + egg(25.8, 10.5, 0.55)


@icon("nest-bowl")
def _():
    return (f'<path d="M6 20 L42 20 C41 33 34 39 24 39 C14 39 7 33 6 20 Z" fill="{NEST}"/>'
            f'<ellipse cx="24" cy="20" rx="18" ry="4" fill="{NEST_LIGHT}"/>'
            f'<path d="M11 27 L37 25 M13 32 L35 31" stroke="{NEST_LIGHT}" stroke-width="1.6"/>')


@icon("nest-cavity")
def _():
    return (f'<rect x="13" y="4" width="22" height="40" rx="4" fill="{NEST}"/>'
            f'<ellipse cx="24" cy="21" rx="6" ry="8" fill="{INK}"/>'
            f'<path d="M17 9 L17 14 M31 30 L31 38 M18 32 L18 37" stroke="{NEST_LIGHT}" stroke-width="1.6"/>')


@icon("nest-ground")
def _():
    pebble = lambda x: f'<ellipse cx="{x}" cy="30" rx="5" ry="6" fill="#efe6d6" stroke="{NEST}" stroke-width="1.8"/>'
    return (f'<path d="M3 30 C10 42 38 42 45 30" stroke="{NEST}" stroke-width="4" fill="none"/>'
            + pebble(16) + pebble(32) + pebble(24)
            + f'<path d="M6 26 L10 24 M38 24 L42 26" stroke="{NEST}" stroke-width="2"/>')


@icon("nest-platform")
def _():
    sticks = [(5, 30, 43, 26), (6, 24, 42, 31), (9, 35, 39, 21), (10, 20, 38, 36), (7, 28, 41, 28)]
    return "".join(f'<path d="M{a} {b} L{c} {d}" stroke="{NEST if i % 2 else NEST_LIGHT}" stroke-width="4"/>'
                   for i, (a, b, c, d) in enumerate(sticks))


# ---------- habitats ----------
@icon("habitat-forest")
def _():
    return badge(FOREST, f'<path d="M24 9 L33 21 L28.5 21 L35 31 L13 31 L19.5 21 L15 21 Z" fill="{PAPER}"/>'
                         f'<rect x="22" y="31" width="4" height="7" fill="{PAPER}"/>')


@icon("habitat-grassland")
def _():
    return badge(GRASS, f'<path d="M17 38 Q15 25 10 15 M24 38 Q24 23 21 10 M31 38 Q33 25 38 17" '
                        f'stroke="{PAPER}" stroke-width="3.2" fill="none"/>'
                        f'<path d="M10 38 L38 38" stroke="{PAPER}" stroke-width="2.5"/>')


@icon("habitat-wetland")
def _():
    wave = lambda y: f'<path d="M9 {y} q3.5 -4 7 0 t7 0 t7 0 t7 0" stroke="{PAPER}" stroke-width="2.8" fill="none"/>'
    return badge(WET, wave(30) + wave(37) + f'<path d="M33 25 L33 10" stroke="{PAPER}" stroke-width="2"/>'
                 f'<rect x="31" y="9" width="4" height="9" rx="2" fill="{PAPER}"/>'
                 f'<path d="M15 25 L15 15 M15 19 L19 15" stroke="{PAPER}" stroke-width="2"/>')


# ---------- food ----------
@icon("food-fish")
def _():
    return (f'<path d="M34 24 L45 15 L43 24 L45 33 Z" fill="{FISH}"/>'
            f'<ellipse cx="21" cy="24" rx="16" ry="9.5" fill="{FISH}"/>'
            f'<circle cx="12" cy="22" r="2" fill="{PAPER}"/>'
            f'<path d="M22 17 C25 21 25 27 22 31" stroke="{PAPER}" stroke-width="1.6" fill="none"/>')


@icon("food-fruit")
def _():
    return (f'<path d="M24 20 L24 9 M24 12 L15 16 M24 12 L33 16" stroke="{NEST}" stroke-width="2" fill="none"/>'
            f'<path d="M24 9 C29 3 36 5 37 8 C32 11 27 11 24 9 Z" fill="{INVERT}"/>'
            f'<circle cx="15" cy="27" r="8" fill="{FRUIT}"/><circle cx="33" cy="27" r="8" fill="{FRUIT}"/>'
            f'<circle cx="24" cy="35" r="8" fill="{FRUIT}"/>'
            f'<circle cx="12" cy="24" r="2" fill="#e88a8f"/><circle cx="21" cy="32" r="2" fill="#e88a8f"/>')


@icon("food-invertebrate")
def _():
    segs = [(10, 33, 5), (16, 27, 5.5), (23, 24, 6), (30, 25, 6), (37, 29, 6.5)]
    return ("".join(f'<circle cx="{x}" cy="{y}" r="{r}" fill="{INVERT}" stroke="{PAPER}" stroke-width="1"/>' for x, y, r in segs)
            + f'<circle cx="39" cy="27" r="1.4" fill="{PAPER}"/>'
            + f'<path d="M38 23 L36 16 M41 24 L43 17" stroke="{INK}" stroke-width="1.6"/>')


@icon("food-rodent")
def _():
    return (f'<path d="M10 34 C3 34 2 26 8 24" stroke="{RODENT}" stroke-width="2.2" fill="none"/>'
            f'<path d="M10 34 C10 22 20 17 30 20 C36 22 41 27 44 31 C38 34 24 36 10 34 Z" fill="{RODENT}"/>'
            f'<circle cx="30" cy="18" r="5" fill="{RODENT}"/><circle cx="30" cy="18" r="2.5" fill="#cbb8a8"/>'
            f'<circle cx="37" cy="27" r="1.5" fill="{PAPER}"/><circle cx="44" cy="31" r="1.5" fill="{INK}"/>')


@icon("food-seed")
def _():
    seed = "M0 -12 C6 -6 6 6 0 12 C-6 6 -6 -6 0 -12 Z"
    return "".join(f'<g transform="translate({x} {y}) rotate({r})"><path d="{seed}" fill="{SEED}"/>'
                   f'<path d="M0 -9 L0 9" stroke="#8c6a24" stroke-width="1.6"/></g>'
                   for x, y, r in [(15, 26, -30), (33, 26, 30), (24, 22, 0)])


FOOD_COLORS = [INVERT, SEED, FRUIT, FISH, RODENT]


@icon("food-any")
def _():
    out = []
    for i, c in enumerate(FOOD_COLORS):
        a = math.radians(-90 + 72 * i)
        out.append(f'<circle cx="{24 + 13 * math.cos(a):.1f}" cy="{25 + 13 * math.sin(a):.1f}" r="7" fill="{c}"/>')
    return "".join(out)


@icon("food-cached")
def _():
    dots = [(28, 37, INVERT), (36, 37, FISH), (32, 30, FRUIT)]
    return (card(6, 4, 24, 34) + bird(7, 9, 0.48)
            + "".join(f'<circle cx="{x}" cy="{y}" r="5" fill="{c}" stroke="{PAPER}" stroke-width="1.5"/>' for x, y, c in dots))


# ---------- powers ----------
def power(color):
    bolt = "M26 15 L19 26 L24 26 L21 34 L29 22 L24 22 Z"
    outline = INK if color == PAPER else color
    bolt_fill = INK if color in (PAPER, POWER["yellow"]) else PAPER
    return (f'<rect x="4" y="13" width="40" height="22" rx="11" fill="{color}" stroke="{outline}" stroke-width="{SW}"/>'
            f'<path d="{bolt}" fill="{bolt_fill}"/>')


for _name, _color in POWER.items():
    icons[f"power-{_name}"] = power(_color)


# ---------- hummingbird lanes ----------
@icon("symbol-bee")
def _():
    return (f'<ellipse cx="17" cy="15" rx="7" ry="9" transform="rotate(-25 17 15)" fill="#f4f1ea" stroke="{INK}" stroke-width="1.8"/>'
            f'<ellipse cx="31" cy="15" rx="7" ry="9" transform="rotate(25 31 15)" fill="#f4f1ea" stroke="{INK}" stroke-width="1.8"/>'
            f'<ellipse cx="24" cy="29" rx="9" ry="13" fill="{LANE["bee"]}"/>'
            f'<path d="M15.5 26 L32.5 26 M15.5 32 L32.5 32" stroke="{INK}" stroke-width="3.5"/>'
            f'<path d="M24 42 L24 45" stroke="{INK}" stroke-width="2"/>')


@icon("symbol-flower")
def _():
    return petals(24, 24, 6, 10, 6, 9, LANE["flower"]) + f'<circle cx="24" cy="24" r="5" fill="{GRASS}"/>'


@icon("symbol-gem")
def _():
    return (f'<path d="M24 4 L41 14 L41 34 L24 44 L7 34 L7 14 Z" fill="{LANE["gem"]}"/>'
            f'<path d="M24 11 L35 17.5 L35 30.5 L24 37 L13 30.5 L13 17.5 Z" fill="none" stroke="#bfe3c9" stroke-width="1.6"/>'
            f'<path d="M24 4 L24 11 M41 14 L35 17.5 M41 34 L35 30.5 M24 44 L24 37 M7 34 L13 30.5 M7 14 L13 17.5" stroke="#bfe3c9" stroke-width="1.6"/>')


@icon("symbol-drop")
def _():
    return f'<path d="M24 4 C24 4 38 20 38 30 C38 38 32 44 24 44 C16 44 10 38 10 30 C10 20 24 4 24 4 Z" fill="{LANE["drop"]}"/>' \
           f'<path d="M17 31 C17 35 19 37 22 38" stroke="#f6b08f" stroke-width="2.4" fill="none"/>'


@icon("symbol-diamond")
def _():
    return (f'<path d="M14 9 L34 9 L43 19 L24 42 L5 19 Z" fill="{LANE["diamond"]}" stroke="#4f86ad" stroke-width="1.8"/>'
            f'<path d="M5 19 L43 19 M14 9 L19 19 L24 42 L29 19 L34 9 M19 19 L24 9 L29 19" stroke="#4f86ad" stroke-width="1.6" fill="none"/>')


# ---------- tableau, actions, duet ----------
def slot(x, y, filled):
    return f'<rect x="{x}" y="{y}" width="11" height="11" rx="2" fill="{"#cfc6b6" if filled else PAPER}" stroke="{INK}" stroke-width="2"/>'


@icon("column")
def _():
    return (slot(4, 4, False) + slot(4, 18.5, False) + slot(4, 33, False)
            + slot(18.5, 4, True) + slot(18.5, 18.5, True) + slot(18.5, 33, True)
            + slot(33, 4, False) + slot(33, 18.5, False) + slot(33, 33, False))


@icon("row")
def _():
    return (slot(4, 4, False) + slot(18.5, 4, False) + slot(33, 4, False)
            + slot(4, 18.5, True) + slot(18.5, 18.5, True) + slot(33, 18.5, True)
            + slot(4, 33, False) + slot(18.5, 33, False) + slot(33, 33, False))


@icon("action-cube")
def _():
    return (f'<path d="M24 6 L40 15 L24 24 L8 15 Z" fill="#8f8a82"/>'
            f'<path d="M8 15 L24 24 L24 42 L8 33 Z" fill="#5e5a54"/>'
            f'<path d="M40 15 L24 24 L24 42 L40 33 Z" fill="#3f3c38"/>')


def hexagon(cx, cy, r):
    pts = " ".join(f"{cx + r * math.cos(math.radians(60 * i - 30)):.1f},{cy + r * math.sin(math.radians(60 * i - 30)):.1f}" for i in range(6))
    return pts


@icon("map-edge")
def _():
    return (f'<polygon points="{hexagon(24, 24, 20)}" fill="#e7e1d5" stroke="{INK}" stroke-width="4"/>'
            f'<polygon points="{hexagon(24, 24, 10)}" fill="{PAPER}" stroke="{INK}" stroke-width="1.5" stroke-dasharray="2.5 2.5"/>')


@icon("duet-token")
def _():
    return (f'<circle cx="18" cy="24" r="13" fill="{INK}"/>'
            f'<circle cx="30" cy="24" r="13" fill="{PAPER}" stroke="{INK}" stroke-width="{SW}"/>'
            f'<path d="M24 12.5 A13 13 0 0 0 24 35.5" fill="none" stroke="{PAPER}" stroke-width="0"/>')


# ---------- modifiers ----------
@icon("plus")
def _():
    return f'<path d="M24 10 L24 38 M10 24 L38 24" stroke="{INK}" stroke-width="5"/>'


@icon("not")
def _():
    return (f'<circle cx="24" cy="24" r="17" fill="none" stroke="{FRUIT}" stroke-width="4"/>'
            f'<path d="M12 36 L36 12" stroke="{FRUIT}" stroke-width="4"/>')


@icon("no-goal")
def _():
    return (f'<circle cx="24" cy="24" r="18" fill="{PAPER}" stroke="{INK}" stroke-width="3"/>'
            f'<path d="M15 24 L33 24" stroke="{INK}" stroke-width="4"/>')


for name, body in icons.items():
    (OUT / f"{name}.svg").write_text(svg(body))
print(len(icons), "icons written")
