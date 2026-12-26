# Parcali calisanlar + StartGate binasi + sokak. build_office.py'nin ustune kurulur.
# Calistirma: exec sonrasi build_all(), export_all(<repo>/Assets/Resources/Models)
import os, math, random, json
import bpy
from mathutils import Matrix, Vector

_here = globals().get("SG_ROOT") or os.path.dirname(os.path.abspath(__file__))
SG_ROOT = _here
exec(compile(open(os.path.join(_here, "build_office.py"), encoding="utf-8").read(), "build_office.py", "exec"), globals())

MATS.update({
    "Jacket": ("2E3A56", 0.9, 0, 1), "Grass": ("5E9440", 1, 0, 1), "GrassB": ("679E47", 1, 0, 1),
    "Road": ("3C3648", 1, 0, 1), "RoadLine": ("CFC3D2", 1, 0, 1), "Walk": ("B79AA6", 1, 0, 1),
    "WalkB": ("A98C99", 1, 0, 1), "Facade": ("8E9296", 0.9, 0, 1), "FacadeB": ("7C8085", 0.9, 0, 1),
    "Canopy": ("4A5256", 0.8, 0, 1), "WinLit": ("FFD98A", 0.4, 0.8, 1), "WinBlue": ("5F86A8", 0.2, 0.1, 1),
    "WinDark": ("33475E", 0.2, 0, 1), "Trunk": ("6B4A3E", 1, 0, 1), "LeafPink": ("E0588F", 1, 0, 1),
    "LeafPinkB": ("C9467D", 1, 0, 1), "LeafGreen": ("4F8A4A", 1, 0, 1), "LeafGreenB": ("417840", 1, 0, 1),
    "CarPaint": ("C4364A", 0.5, 0, 1), "Tire": ("1C1B20", 1, 0, 1), "HeadLight": ("FFF2C8", 0.4, 1.5, 1),
    "TailLight": ("E83A3A", 0.4, 0.8, 1), "ParkBlue": ("4A57C4", 0.9, 0, 1),
})


class P(B):
    """Kaydirilabilir B: govdeyi oturur/ayakta poza tasir."""
    off = (0, 0, 0)

    def _add(self, tmp, m, mx):
        super()._add(tmp, m, Matrix.Translation(self.off) @ mx)


STAND = 0.36          # ayakta pozda bas parcalari bu kadar yukari


def body(name, female, outfit, stand):
    b = P(name)
    w = 0.29 if female else 0.33
    if stand:
        for s in (-1, 1):
            x = s * 0.085
            b.limb((x, -0.03, 0.95), (x * 1.1, -0.02, 0.5), 0.088, 0.066, "Pants", 10)
            b.limb((x * 1.1, -0.02, 0.51), (x * 1.15, -0.04, 0.1), 0.066, 0.048, "Pants", 10)
            b.box((x * 1.15, 0.01, 0.065), (0.1, 0.24, 0.075), "Shoes", 0.025)
            b.box((x * 1.15, 0.01, 0.014), (0.108, 0.25, 0.028), "Sole", 0.008)
        b.off = (0, 0, STAND)
    else:
        for x in (-0.1, 0.1):
            b.limb((x * 0.9, -0.04, 0.585), (x, 0.32, 0.585), 0.09, 0.07, "Pants", 10)
            b.ball((x, 0.33, 0.58), (0.145, 0.145, 0.145), "Pants", 2)
            b.limb((x, 0.335, 0.575), (x, 0.3, 0.13), 0.068, 0.048, "Pants", 10)
            b.limb((x, 0.3, 0.14), (x, 0.3, 0.085), 0.054, 0.054, "Pants", 10)
            b.box((x, 0.345, 0.065), (0.1, 0.24, 0.075), "Shoes", 0.025)
            b.box((x, 0.345, 0.014), (0.108, 0.25, 0.028), "Sole", 0.008)
    b.box((0, -0.04, 0.585), (w, 0.24, 0.15), "Pants", 0.045)
    sleeve, fore = "Shirt", "Shirt"
    if outfit == "Hoodie":
        b.box((0, -0.045, 0.665), (w, 0.215, 0.045), "DarkGrey", 0.012)
        b.box((0, -0.05, 0.82), (w, 0.2, 0.36), "Shirt", 0.055, (0, 0, 0), 1.13)
        b.ring((0, -0.055, 1.03), 0.075, 0.02, "Shirt", 12, (-14, 0, 0))
        b.box((0, -0.15, 0.97), (0.2, 0.07, 0.13), "Shirt", 0.03, (12, 0, 0))
        b.box((0, 0.058, 0.76), (w * 0.62, 0.03, 0.1), "Shirt", 0.012)
        for x in (-0.03, 0.03):
            b.limb((x, 0.056, 0.99), (x * 1.2, 0.07, 0.9), 0.006, 0.006, "White", 5)
    elif outfit == "Tee":
        fore = "Skin"
        b.box((0, -0.05, 0.81), (w * 0.98, 0.2, 0.38), "Shirt", 0.05, (0, 0, 0), 1.12)
        b.ring((0, -0.045, 1.012), 0.066, 0.012, "Shirt", 12, (-10, 0, 0))
        b.ring((0, 0.072, 0.86), 0.045, 0.008, "White", 3, (90, 0, 0))              # StartGate ucgeni
    else:                                                                           # Blazer
        sleeve = fore = "Jacket"
        b.box((0, -0.05, 0.815), (w, 0.205, 0.4), "Jacket", 0.045, (0, 0, 0), 1.13)
        b.box((0, 0.05, 0.86), (0.13, 0.03, 0.27), "Shirt", 0.008, (0, 0, 0), 1.25)
        for s in (-1, 1):
            b.box((s * 0.075, 0.07, 0.9), (0.045, 0.014, 0.2), "Jacket", 0.004, (0, s * 20, 0))
            b.box((s * 0.034, 0.022, 1.018), (0.045, 0.05, 0.022), "Shirt", 0.005, (0, s * 28, 0))
        for k in range(2):
            b.limb((0.02, 0.066, 0.72 - k * 0.05), (0.02, 0.074, 0.72 - k * 0.05), 0.009, 0.009, "Black", 8)
    b.limb((0, -0.045, 0.97), (0, -0.04, 1.045), 0.125, 0.062, "Jacket" if outfit == "Blazer" else "Shirt", 10)
    if outfit != "Tee":
        b.box((0.075, 0.078, 0.82), (0.05, 0.008, 0.066), "White", 0)               # yaka karti
        b.box((0.075, 0.083, 0.838), (0.05, 0.004, 0.018), "Plum", 0)
    b.limb((0, -0.035, 1.02), (0, -0.025, 1.12), 0.05, 0.045, "Skin", 10)
    sh = w / 2 + 0.03
    for s in (-1, 1):
        b.ball((s * sh, -0.045, 0.955), (0.15, 0.15, 0.15), sleeve, 2)
        if not stand:
            el, wr, hd, rot = (s * (sh + 0.035), 0.08, 0.775), (s * 0.15, 0.32, 0.806), (s * 0.135, 0.385, 0.815), (0, 0, s * 8)
        elif s < 0:                                                                 # serbest kol
            el, wr, hd, rot = (s * (sh + 0.04), -0.06, 0.74), (s * (sh + 0.045), 0.02, 0.56), (s * (sh + 0.045), 0.03, 0.525), (80, 0, 0)
        else:                                                                       # sunum yapan kol
            el, wr, hd, rot = (s * (sh + 0.08), 0.03, 0.77), (s * (sh + 0.14), 0.24, 0.88), (s * (sh + 0.155), 0.3, 0.915), (28, 0, 0)
        b.limb((s * sh, -0.04, 0.955), el, 0.066, 0.056, sleeve, 10)
        b.ball(el, (0.115, 0.115, 0.115), sleeve if fore == sleeve else "Skin", 2)
        if outfit == "Tee":
            mid = tuple(Vector((s * sh, -0.04, 0.955)).lerp(Vector(el), 0.75))
            b.limb((s * sh, -0.04, 0.955), mid, 0.074, 0.07, "Shirt", 10)
        b.limb(el, wr, 0.055 if fore != "Skin" else 0.047, 0.045 if fore != "Skin" else 0.034, fore, 10)
        b.box(hd, (0.07, 0.085, 0.032), "Skin", 0.012, rot)
        if not stand:
            for k in range(4):
                b.limb((s * 0.135 + (k - 1.5) * 0.018, 0.42, 0.818), (s * 0.13 + (k - 1.5) * 0.019, 0.465, 0.8), 0.0095, 0.008, "Skin", 5)
            b.limb((s * 0.1, 0.38, 0.812), (s * 0.085, 0.425, 0.805), 0.01, 0.009, "Skin", 5)
    # bas (sacsiz)
    jaw = 0.105 if female else 0.13
    b.box((0, -0.01, 1.21), (0.2, 0.21, 0.24), "Skin", 0.055)
    b.box((0, 0.02, 1.105), (jaw, 0.12, 0.05), "Skin", 0.02)
    b.box((0, 0.1, 1.19), (0.026 if female else 0.032, 0.035, 0.045), "Skin", 0.01)
    b.box((0, 0.094, 1.145), (0.055, 0.01, 0.014 if female else 0.011), "Lips", 0)
    for s in (-1, 1):
        b.box((s * 0.048, 0.093, 1.222), (0.036, 0.008, 0.036), "White", 0)
        b.box((s * 0.046, 0.097, 1.22), (0.019, 0.008, 0.028), "Black", 0)
        b.box((s * 0.048, 0.098, 1.257), (0.045, 0.012, 0.009 if female else 0.013), "Hair", 0)
        b.box((s * 0.105, -0.01, 1.2), (0.022, 0.045, 0.06), "Skin", 0.008)
    return b.done()


def hair(kind):
    b = B("Hair_" + kind)
    H = "Hair"
    if kind != "Afro":
        b.box((0, -0.03, 1.31), (0.22, 0.235, 0.09), H, 0.035)
        b.box((0, -0.105, 1.235), (0.215, 0.06, 0.16), H, 0.022)
        for s in (-1, 1):
            b.box((s * 0.102, -0.035, 1.25), (0.02, 0.09, 0.08), H, 0.006)
    if kind == "Spiky":
        for i, x in enumerate((-0.075, -0.025, 0.025, 0.075)):
            for j, y in enumerate((0.06, -0.02)):
                b.box((x, y, 1.345 + 0.01 * ((i + j) % 2)), (0.055, 0.09, 0.06), H, 0.016, (18, 0, x * 160))
    elif kind == "SidePart":
        b.box((0.03, 0.045, 1.345), (0.19, 0.17, 0.055), H, 0.025, (8, 10, 6))
        b.box((-0.085, 0.03, 1.32), (0.05, 0.15, 0.06), H, 0.018, (0, -20, 0))
    elif kind == "Buzz":
        b.box((0, -0.012, 1.325), (0.212, 0.222, 0.05), H, 0.03)
    elif kind == "Afro":
        rnd = random.Random(5)
        for i in range(26):
            a, t = i * 2.4, i / 25
            r = 0.105 * math.sqrt(1 - (t * 0.95) ** 2) + 0.015
            b.ball((r * math.cos(a), -0.035 + r * math.sin(a) * 0.85, 1.27 + 0.12 * t), (0.1 + rnd.random() * 0.025,) * 3, H)
        b.box((0, -0.08, 1.24), (0.24, 0.12, 0.2), H, 0.04)
    elif kind == "Long":
        b.box((0, -0.11, 1.15), (0.24, 0.09, 0.34), H, 0.035)
        b.box((0, -0.14, 0.97), (0.21, 0.07, 0.22), H, 0.03)
        for s in (-1, 1):
            b.box((s * 0.112, -0.015, 1.18), (0.035, 0.11, 0.28), H, 0.015)
        b.box((0.03, 0.082, 1.305), (0.15, 0.04, 0.05), H, 0.015, (0, 14, 0))
    elif kind == "Bob":
        b.box((0, -0.085, 1.19), (0.255, 0.12, 0.25), H, 0.04)
        for s in (-1, 1):
            b.box((s * 0.115, 0.01, 1.185), (0.045, 0.16, 0.23), H, 0.018)
        b.box((0, 0.088, 1.3), (0.2, 0.035, 0.055), H, 0.012)
    elif kind == "Bun":
        b.ball((0, -0.09, 1.41), (0.13, 0.13, 0.12), H, 2)
        b.ring((0, -0.075, 1.365), 0.04, 0.012, "LedPink", 10, (30, 0, 0))
        b.box((0, 0.075, 1.315), (0.19, 0.05, 0.04), H, 0.015)
    elif kind == "Ponytail":
        b.ring((0, -0.15, 1.31), 0.03, 0.013, "Teal", 10, (60, 0, 0))
        b.limb((0, -0.14, 1.32), (0, -0.23, 1.24), 0.035, 0.055, H, 8)
        b.limb((0, -0.23, 1.25), (0, -0.22, 1.03), 0.055, 0.02, H, 8)
        b.box((-0.03, 0.08, 1.31), (0.15, 0.045, 0.045), H, 0.015, (0, -12, 0))
    elif kind == "Curly":
        rnd = random.Random(9)
        for i in range(22):
            a, t = i * 2.4, i / 21
            r = 0.115 - 0.06 * t
            b.ball((r * math.cos(a), -0.03 + r * math.sin(a), 1.31 + 0.07 * t), (0.07 + rnd.random() * 0.02,) * 3, H)
    return b.done()


def extra(kind):
    b = B("Extra_" + kind)
    if kind == "Glasses":
        for s in (-1, 1):
            b.ring((s * 0.048, 0.107, 1.22), 0.03, 0.0045, "Black", 12, (90, 0, 0))
            b.box((s * 0.105, 0.045, 1.225), (0.006, 0.12, 0.008), "Black", 0)
        b.box((0, 0.109, 1.225), (0.03, 0.006, 0.007), "Black", 0)
    elif kind == "Headphones":
        b.ring((0, -0.01, 1.265), 0.132, 0.009, "Black", 18, (90, 0, 0), 1.6)
        for s in (-1, 1):
            b.limb((s * 0.112, -0.01, 1.2), (s * 0.147, -0.01, 1.2), 0.042, 0.038, "Black", 12)
            b.limb((s * 0.147, -0.01, 1.2), (s * 0.151, -0.01, 1.2), 0.024, 0.024, "LedPink", 10)
    elif kind == "Beard":
        b.box((0, 0.052, 1.115), (0.17, 0.09, 0.07), "Hair", 0.022)
        b.box((0, 0.101, 1.162), (0.075, 0.014, 0.014), "Hair", 0.003)
        for s in (-1, 1):
            b.box((s * 0.092, 0.03, 1.16), (0.022, 0.07, 0.1), "Hair", 0.008)
        b.box((0, 0.1, 1.146), (0.045, 0.01, 0.009), "Lips", 0)
    return b.done()


OUTFITS = ("Hoodie", "Tee", "Blazer")
HAIRS = ("Spiky", "SidePart", "Buzz", "Curly", "Afro", "Long", "Bob", "Bun", "Ponytail")
EXTRAS = ("Glasses", "Headphones", "Beard")
CHARS = {}
for _g in "MF":
    for _o in OUTFITS:
        for _p in ("Sit", "Stand"):
            _n = f"Body_{_g}_{_o}_{_p}"
            CHARS[_n] = (lambda n=_n, g=_g, o=_o, p=_p: body(n, g == "F", o, p == "Stand"))
for _h in HAIRS:
    CHARS["Hair_" + _h] = lambda k=_h: hair(k)
for _e in EXTRAS:
    CHARS["Extra_" + _e] = lambda k=_e: extra(k)

# --- bina ve sokak: agac, araba, lamba burada; bina startgate_building.py'de ---
def tree(name, a, c):
    b = B(name)
    b.limb((0, 0, 0), (0.05, 0, 1.3), 0.13, 0.08, "Trunk", 7)
    b.limb((0.04, 0, 1.0), (0.45, 0.1, 1.7), 0.06, 0.04, "Trunk", 6)
    b.limb((0.04, 0, 1.0), (-0.4, -0.15, 1.6), 0.06, 0.04, "Trunk", 6)
    for p, d, m in (((0.05, 0, 2.4), 1.5, a), ((0.65, 0.15, 1.95), 1.05, c), ((-0.6, -0.2, 1.85), 1.1, a),
                    ((0.1, -0.5, 1.9), 0.9, c), ((0.0, 0.5, 2.05), 0.95, a)):
        b.ball(p, (d, d, d * 0.85), m, 1)
    return b.done()


def pine():
    b = B("TreePine")
    b.limb((0, 0, 0), (0, 0, 0.6), 0.12, 0.1, "Trunk", 7)
    for i, (z, r) in enumerate(((0.45, 0.95), (1.1, 0.75), (1.7, 0.52), (2.2, 0.32))):
        b.limb((0, 0, z), (0, 0, z + 0.95), r, r * 0.12, ("LeafGreenB", "LeafGreen")[i % 2], 8)
    return b.done()


def car():
    """On tarafi +Y."""
    b = B("Car")
    b.box((0, 0, 0.45), (1.7, 3.9, 0.42), "CarPaint", 0.12)
    b.box((0, -0.25, 0.83), (1.5, 2.1, 0.46), "CarPaint", 0.06, (0, 0, 0), 0.76)
    b.box((0, -0.25, 0.83), (1.3, 2.13, 0.34), "WinDark", 0.02, (0, 0, 0), 0.8)
    b.box((0, -0.25, 0.83), (1.53, 1.75, 0.32), "WinDark", 0.02, (0, 0, 0), 0.79)
    b.box((0, -0.25, 1.06), (1.16, 1.6, 0.03), "CarPaint", 0.01)
    b.box((0, 0, 0.27), (1.74, 3.8, 0.1), "Black", 0.02)
    for s in (-1, 1):
        for y in (-1.25, 1.25):
            b.limb((s * 0.68, y, 0.32), (s * 0.88, y, 0.32), 0.32, 0.32, "Tire", 14)
            b.limb((s * 0.88, y, 0.32), (s * 0.895, y, 0.32), 0.18, 0.16, "LightGrey", 10)
        b.box((s * 0.58, 1.945, 0.5), (0.34, 0.03, 0.13), "HeadLight", 0.01)
        b.box((s * 0.58, -1.945, 0.5), (0.34, 0.03, 0.12), "TailLight", 0.01)
        b.box((s * 0.88, 0.62, 0.78), (0.16, 0.1, 0.1), "CarPaint", 0.02)
    b.box((0, 1.95, 0.4), (0.5, 0.02, 0.12), "White", 0)
    b.box((0, -1.95, 0.4), (0.5, 0.02, 0.12), "White", 0)
    return b.done()


def lamp():
    """Kolu +Y'ye uzanir."""
    b = B("StreetLamp")
    b.limb((0, 0, 0), (0, 0, 0.3), 0.12, 0.09, "Grey", 8)
    b.limb((0, 0, 0.3), (0, 0, 3.6), 0.055, 0.045, "Grey", 8)
    b.limb((0, 0, 3.58), (0, 0.4, 3.85), 0.045, 0.04, "Grey", 8)
    b.limb((0, 0.38, 3.84), (0, 1.0, 3.85), 0.04, 0.04, "Grey", 8)
    b.box((0, 1.05, 3.83), (0.26, 0.55, 0.1), "DarkGrey", 0.02)
    b.box((0, 1.05, 3.77), (0.2, 0.45, 0.03), "LedWhite", 0)
    return b.done()


exec(compile(open(os.path.join(_here, "startgate_building.py"), encoding="utf-8").read(), "startgate_building.py", "exec"), globals())
exec(compile(open(os.path.join(_here, "shop_models.py"), encoding="utf-8").read(), "shop_models.py", "exec"), globals())
OFFICE = dict(BUILD)

SHIRTS = {"Kurucu": ("F2C230", "E0A81E"), "Programci": ("3F7FD0", "2F62AE", "55A0DD"), "Tasarimci": ("E667A8", "C94A8B", "F08CBE")}
JACKETS = {"Programci": "233F6B", "Tasarimci": "7E2C5C"}
CARS = ("C4364A", "3F6FC4", "E0B23A", "E8E6E2", "3E8E6A")
SKINS = ("F3C9A8", "E0A583", "C68A62", "9A6242", "6B4330")
HAIRCOL = ("2A1D1A", "4A2E22", "7A4526", "B5793A", "D9B36A", "A83F2A", "8C8C92", "6A3A8C")
PANTS = ("2F3850", "3A3A42", "5B6B8C", "6B5B4A")


def tint(prefix, hx):
    n = f"PV_{prefix}_{hx}"
    MATS[n] = (hx, 0.9, 0, 1)
    return mat(n)


def person(sc, meshes, loc, rz, seed, role, stand=False):
    """Unity'deki EmployeeFactory ile ayni kural: govde + sac + aksesuar + renk."""
    r = random.Random(seed)
    g = r.choice("MF")
    outfit = r.choice(OUTFITS[:2] if role == "Kurucu" else OUTFITS)
    parts = [f"Body_{g}_{outfit}_{'Stand' if stand else 'Sit'}",
             "Hair_" + r.choice(("Spiky", "SidePart", "Buzz", "Curly", "Afro") if g == "M" else ("Long", "Bob", "Bun", "Ponytail", "Afro"))]
    parts += ["Extra_Glasses"] * (r.random() < 0.4) + ["Extra_Headphones"] * (r.random() < 0.35)
    parts += ["Extra_Beard"] * (g == "M" and r.random() < 0.35)
    col = {"Shirt": r.choice(SHIRTS[role]), "SG_Skin": r.choice(SKINS), "SG_Hair": r.choice(HAIRCOL), "SG_Pants": r.choice(PANTS), "SG_Jacket": JACKETS.get(role, "3A3A42")}
    for i, n in enumerate(parts):
        o = bpy.data.objects.new(f"{role}.{n}", meshes[n])
        o.location = Vector(loc) + Vector((0, 0, STAND if stand and i else 0))
        o.rotation_euler.z = math.radians(rz)
        sc.collection.objects.link(o)
        for k, m in enumerate(meshes[n].materials):
            if m.name in col:
                o.material_slots[k].link = "OBJECT"
                o.material_slots[k].material = tint(m.name, col[m.name])


def build_all():
    BUILD.clear()
    BUILD.update(OFFICE)
    build()
    sc = bpy.data.scenes[SCENE]
    ms = {n: f() for d in (CHARS, CITY) for n, f in d.items()}
    cars = 0
    for n, loc, rz in CITY_LAYOUT:
        o = bpy.data.objects.new("City." + n, ms[n])
        o.location, o.rotation_euler.z = loc, math.radians(rz)
        sc.collection.objects.link(o)
        if n == "Car":
            k = [m.name for m in ms[n].materials].index("SG_CarPaint")
            o.material_slots[k].link = "OBJECT"
            o.material_slots[k].material = tint("Car", CARS[cars % len(CARS)])
            cars += 1
    roles = ("Kurucu", "Programci", "Tasarimci", "Tasarimci", "Programci", "Programci")
    for i, ((x, y), role) in enumerate(zip(DESKS, roles)):
        person(sc, ms, (x, y - 0.7, 0), 0, 11 + i * 5, role)
    for me in [m for m in bpy.data.meshes if "_old" in m.name and m.users == 0]:
        bpy.data.meshes.remove(me)
    tris = {}
    for n, me in ms.items():
        me.calc_loop_triangles()
        tris[n] = len(me.loop_triangles)
    print(tris)


def export_all(folder):
    for sub, d in (("", OFFICE), ("Characters", CHARS), ("City", CITY)):
        BUILD.clear()
        BUILD.update(d)
        export(os.path.join(folder, sub) if sub else folder)
    BUILD.clear()
    BUILD.update(OFFICE)
    for fn, lay in (("office_layout.json", LAYOUT), ("city_layout.json", CITY_LAYOUT)):
        items = [dict(model=n, x=round(p[0], 3), y=round(p[2], 3), z=round(p[1], 3), rotY=round((-r) % 360, 1)) for n, p, r in lay]
        with open(os.path.join(os.path.dirname(folder), fn), "w", encoding="utf-8", newline="\n") as f:
            f.write('{"items":[\n' + ",\n".join("  " + json.dumps(x) for x in items) + "\n]}\n")
