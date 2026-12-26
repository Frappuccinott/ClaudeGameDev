# Gercek StartGate binasi (Maslak): giris kati, amfi, dis kabuk ve cevre.
# build_people_city.py icinden exec edilir; B, MATS, BUILD, LAYOUT oradan gelir.
# Giris kati = oyun alani (y=0). Kabuk ayri model: ofise yakinlasinca gizlenir.
GROUND = -0.22
X0, X1, Y0, Y1 = -4.6, 13.0, -8.5, 13.4          # kabugun dis olculeri
BX, BY = (X0 + X1) / 2, (Y0 + Y1) / 2
H_G, H_BELT, H_CW, H_TOP = 3.3, 0.75, 5.4, 0.95   # giris, kusak, cam cephe, ust cerceve
ROOF = GROUND + H_G + H_BELT + H_CW + H_TOP
# Kat plani (StartGate videolarindaki sira): kapi -> turnike -> koridor -> amfi
CX0, CX1 = 4.2, 7.2                                # koridor: solda ofisimiz, sagda iki ofis
DOOR = (CX0 + CX1) / 2                             # doner kapi koridorla ayni eksende
HALL = 4.2                                         # amfi salonunun baslangici

MATS.update({
    "Tile": ("55585F", 0.6, 0, 1), "TileLine": ("44474E", 0.8, 0, 1), "Plaza": ("6B6E76", 0.9, 0, 1), "PlazaB": ("5F626A", 0.9, 0, 1),
    "Panel": ("50555A", 0.7, 0, 1), "PanelB": ("474C51", 0.7, 0, 1), "PanelLine": ("33373C", 0.9, 0, 1),
    "SkyA": ("8FB4DA", 0.2, 0.15, 1), "SkyB": ("7AA2CE", 0.2, 0.12, 1), "SkyC": ("A9C6E4", 0.2, 0.15, 1), "SkyD": ("5E82AE", 0.2, 0.1, 1),
    "WallDark": ("34343D", 0.9, 0, 1), "Seat": ("EE8F2C", 0.7, 0, 1), "Ply": ("DDB274", 0.7, 0, 1), "CurtainRed": ("C61F3A", 1, 0, 1),
    "CurtainRedB": ("A51830", 1, 0, 1), "SofaYellow": ("E3C41E", 0.9, 0, 1), "BookGreen": ("2BA98C", 0.8, 0, 1), "BookBlue": ("4C5FC0", 0.8, 0, 1),
    "StripWood": ("C9794A", 0.8, 0, 1), "PlumB": ("6A2590", 0.9, 0, 1),
    "Accent": ("7A1FB8", 0.7, 0.2, 1), "TowerWhite": ("D5D8DC", 0.7, 0, 1), "TowerLine": ("AEB3BA", 0.8, 0, 1), "TowerGrey": ("9AA0A8", 0.9, 0, 1),
    "LedA": ("C81EE8", 0.5, 0.9, 1), "LedB": ("A41FE6", 0.5, 0.9, 1), "LedC": ("7F22E4", 0.5, 0.9, 1), "LedD": ("5A28E2", 0.5, 0.9, 1), "LedE": ("3A30DE", 0.5, 0.9, 1),
})


# --- giris kati: her zaman gorunur ------------------------------------------
def front(b, x, y0, y1, door, side):
    """Koridora bakan camli ofis cephesi. Kamera icin 1.05 m'de kesik; side: ofisin yonu."""
    d0, d1 = door
    for a, e in ((y0, d0), (d1, y1)):
        if e - a < 0.05:
            continue
        L, c = e - a, (a + e) / 2
        b.box((x, c, 0.06), (0.14, L, 0.12), "Black", 0)
        b.box((x, c, 0.56), (0.03, L, 0.9), "Glass", 0)
        b.box((x, c, 1.03), (0.12, L, 0.06), "Black", 0)
        n = max(1, round(L / 1.3))
        for k in range(n + 1):
            b.box((x, a + 0.04 + k * (L - 0.08) / n, 0.54), (0.12, 0.08, 1.02), "Black", 0)
    b.box((x + side * 0.12, d0 - 0.5, 0.56), (0.05, 1.0, 0.92), "Glass", 0)          # acik surgulu kapi
    b.box((x + side * 0.12, d0 - 0.02, 0.56), (0.08, 0.06, 0.98), "Black", 0)
    b.box((x - side * 0.05, d1 + 0.2, 0.7), (0.05, 0.06, 0.1), "LedWhite", 0)         # kart okuyucu


def ground_floor():
    """Lobi, koridor ve amfi zemini. Ofisimiz (Room) kendi modelidir."""
    b = B("GroundFloor")
    b.box((4.2, -6.15, -0.1), (16.8, 3.9, 0.2), "Tile", 0)
    b.box((DOOR, 0, -0.1), (CX1 - CX0, 8.4, 0.2), "Tile", 0)
    b.box((4.2, 8.7, -0.1), (16.8, 9.0, 0.2), "Tile", 0)
    for i in range(1, 14):                                                       # karo derzleri
        b.box((-4.2 + i * 1.2, -6.15, 0.001), (0.025, 3.9, 0.004), "TileLine", 0)
        b.box((-4.2 + i * 1.2, 8.7, 0.001), (0.025, 9.0, 0.004), "TileLine", 0)
    for y in (-7.2, -6.0, -4.8, 4.8, 6.0, 7.2, 8.4, 9.6, 10.8, 12.0):
        b.box((4.2, y, 0.001), (16.8, 0.025, 0.004), "TileLine", 0)
    for x in (CX0 + 1.0, CX1 - 1.0):
        b.box((x, 0, 0.001), (0.025, 8.4, 0.004), "TileLine", 0)
    for y in (-3.6, -2.4, -1.2, 0, 1.2, 2.4, 3.6):
        b.box((DOOR, y, 0.001), (3.0, 0.025, 0.004), "TileLine", 0)
    for y in (-3.0, -1.0, 1.0, 3.0):                                             # tavan seritlerinin zemindeki yansimasi
        b.box((DOOR, y, 0.004), (1.7, 0.1, 0.006), "LightGrey", 0)
    for x in (CX0 + 0.19, CX1 - 0.19):                                           # koridor kenarindaki turuncu ahsap serit
        b.box((x, 0, 0.006), (0.36, 8.4, 0.014), "StripWood", 0)
        for k in range(3):
            b.box((x - 0.1 + k * 0.1, 0, 0.014), (0.012, 8.4, 0.004), "WoodB", 0)
    # sagdaki iki ofis: ahsap zemin, sari ara duvar, pembe LED
    for y0 in (-4.2, 0.0):
        for i in range(11):
            b.box((CX1 + 0.245 + i * 0.49, y0 + 2.1, -0.09), (0.48, 4.19, 0.2), ("WoodA", "WoodC", "WoodB")[i % 3], 0)
        front(b, CX1, y0 + 0.12, y0 + 4.08, (y0 + 1.5, y0 + 2.6), 1)
        b.box((9.95, y0 + 4.12, 0.62), (5.5, 0.16, 1.24), "WallYellow", 0)
        b.box((9.95, y0 + 4.12, 1.26), (5.5, 0.2, 0.06), "Black", 0)
        b.box((9.95, y0 + 4.03, 0.06), (5.3, 0.03, 0.06), "LedPink", 0)
        for k in range(9):                                                       # gri perde
            b.box((CX1 + 0.13 + (k % 2) * 0.04, y0 + 2.85 + k * 0.125, 0.53), (0.06, 0.12, 0.92), "Curtain", 0.015)
    # mor kavisli STARTGATE duvari (turnikeden sonra sagda) ve oyun sembollu ahsap pano (solda)
    for k in range(9):
        a = math.radians(200 + k * 11)
        b.box((8.75 + 1.55 * math.cos(a), -3.25 + 1.55 * math.sin(a), 0.95), (0.08, 0.32, 1.9), "Plum" if k % 2 else "PlumB", 0, (0, 0, 200 + k * 11))
    b.box((9.75, -4.8, 0.95), (1.9, 0.08, 1.9), "Plum", 0)
    b.logo((9.75, -4.85, 1.35), 1.5, 0.02, "LogoWhite")
    rnd = random.Random(3)
    for k in range(9):
        b.ring((8.95 + k * 0.2, -4.85, 0.3 + rnd.random() * 0.55), 0.055, 0.008, "White", (3, 4, 14)[k % 3], (90, 0, 0))
    b.box((3.55, -4.42, 0.95), (0.75, 0.12, 1.9), "Ply", 0.01)
    for k, sg in enumerate((3, 18, 4)):
        b.ring((3.55, -4.49, 1.55 - k * 0.42), 0.12, 0.03, "DarkGrey", sg, (90, 0, 0))
    b.box((3.55, -4.6, 0.42), (0.85, 0.42, 0.1), "WoodC", 0.01)
    for x, y in ((CX0 + 0.02, -4.12), (CX1 - 0.02, -0.02)):                      # isikli dikey seritler
        b.box((x, y, 0.8), (0.12, 0.3, 1.6), "Black", 0)
        for k in (-0.09, 0, 0.09):
            b.box((x + (0.07 if x < DOOR else -0.07), y + k, 0.8), (0.012, 0.03, 1.56), "ScreenBlue", 0)
    for y in (4.12,):                                                            # yosunlu kolon ve macenta kolon
        b.box((CX1 + 0.05, y, 0.85), (0.34, 0.34, 1.7), "MossC", 0.03)
        for k in range(14):
            b.ball((CX1 - 0.1 + rnd.random() * 0.3, y - 0.17, 0.15 + k * 0.11), (0.2, 0.12, 0.16), ("MossA", "Red", "MossB", "Red")[k % 4])
    b.box((CX0 + 0.05, 4.45, 1.45), (0.5, 0.5, 2.9), "Magenta", 0)
    b.limb((CX0 + 0.42, 4.1, 0.05), (CX0 + 0.42, 4.1, 0.5), 0.07, 0.07, "Black", 8)
    b.limb((CX0 + 0.42, 4.1, 0.5), (CX0 + 0.42, 4.1, 0.58), 0.03, 0.03, "Red", 8)
    for x, y in ((CX1 - 0.3, -0.45), (CX1 - 0.3, 2.95)):                         # cop kutulari
        b.limb((x, y, 0.01), (x, y, 0.62), 0.15, 0.18, "Black", 12)
    # amfi salonu duvarlari
    b.box((4.2, 13.1, 1.6), (17.0, 0.2, 3.2), "WallDark", 0)
    b.box((-4.3, 8.7, 1.6), (0.2, 9.0, 3.2), "WallDark", 0)
    b.box((4.2, 13.1, 3.23), (17.1, 0.24, 0.07), "Black", 0)
    b.box((-4.3, 8.7, 3.23), (0.24, 9.0, 0.07), "Black", 0)
    for i in range(134):                                                         # kirmizi perde: butun arka duvar
        b.box((-3.98 + i * 0.123, 12.95 - (i % 2) * 0.05, 1.6), (0.12, 0.08, 2.95), ("CurtainRed", "CurtainRedB")[i % 2], 0)
    b.box((4.2, 12.93, 3.1), (16.6, 0.1, 0.05), "Black", 0)
    b.text("WHERE", (3.1, 12.86, 2.95), 0.3, "LogoWhite", 0.05)
    b.text("DREAMS", (3.1, 12.86, 2.66), 0.3, "LogoWhite", 0.05)
    b.text("COME TRUE", (3.1, 12.86, 2.37), 0.3, "LogoWhite", 0.05)
    b.box((4.42, 12.86, 2.4), (0.42, 0.12, 1.1), "White", 0.01)
    for x, sg in ((6.0, 24), (6.75, 3), (7.5, 4)):
        b.ring((x, 12.84, 2.45), 0.3, 0.016, "Gold", sg, (90, 0, 0))
    b.box((-4.3, -6.15, 1.25), (0.03, 3.9, 2.3), "Glass", 0)                     # lobi sol cam
    for z, h in ((0.06, 0.12), (2.45, 0.1), (2.83, 0.07)):
        b.box((-4.3, -6.2, z), (0.2, 4.0, h), "Black", 0)
    b.box((-4.3, -6.2, 2.64), (0.18, 4.0, 0.3), "Panel", 0)
    for y in (-8.15, -6.85, -5.55, -4.3):
        b.box((-4.3, y, 1.25), (0.14, 0.09, 2.4), "Black", 0)
    b.box((12.7, 2.5, 0.0), (0.2, 21.2, 0.4), "Panel", 0)                        # kesik on ve sag duvar
    b.box((12.7, 2.5, 0.22), (0.24, 21.2, 0.05), "Black", 0)
    for x0, x1 in ((-4.4, DOOR - 1.2), (DOOR + 1.2, 12.8)):
        b.box(((x0 + x1) / 2, -8.2, 0.0), (x1 - x0, 0.2, 0.4), "Panel", 0)
        b.box(((x0 + x1) / 2, -8.2, 0.22), (x1 - x0, 0.24, 0.05), "Black", 0)
    b.box((DOOR, -7.3, 0.008), (2.2, 1.3, 0.016), "Plum", 0.004)                 # giris paspasi
    b.box((5.2, 8.3, 1.6), (0.36, 0.36, 3.2), "PanelB", 0.01)                    # salonun ortasindaki kolon + halka isik
    b.ring((5.2, 8.3, 3.05), 0.45, 0.04, "LedWhite", 24)
    b.box((5.2, 8.11, 1.45), (0.16, 0.02, 0.24), "White", 0)
    return b.done()


def turnstiles():
    """Uc turnike; koridorun agzinda."""
    b = B("Turnstiles")
    for x in (-1.15, 0, 1.15):
        b.box((x, 0, 0.5), (0.2, 1.15, 1.0), "LightGrey", 0.05)
        b.box((x, 0, 1.01), (0.16, 1.05, 0.03), "Black", 0.005)
        b.box((x, -0.42, 1.03), (0.1, 0.16, 0.012), "CodeGreen", 0)
        b.box((x, -0.58, 0.5), (0.1, 0.012, 0.7), "DarkGrey", 0)
    for x, s in ((-1.15, 1), (0, -1), (0, 1), (1.15, -1)):
        b.box((x + s * 0.32, 0.1, 0.62), (0.44, 0.02, 0.6), "Glass", 0)
    return b.done()


def team_office():
    """Karsi ofislerin sabit esyasi: uzun masa, mor panel, raf, akrobat lambalar. Arka duvar +Y."""
    b = B("TeamOffice")
    b.box((0, 0, 0.74), (4.4, 0.75, 0.05), "DeskTop", 0.008)
    for x in (-2.1, -0.7, 0.7, 2.1):
        b.limb((x, -0.3, 0), (x, -0.12, 0.72), 0.025, 0.025, "Black", 6)
        b.limb((x, 0.3, 0), (x, 0.12, 0.72), 0.025, 0.025, "Black", 6)
    b.box((0, 0.36, 0.98), (4.4, 0.05, 0.42), "Plum", 0.01)
    b.box((0, 0.34, 1.26), (4.4, 0.26, 0.04), "DeskTop", 0.005)
    for x in (-2.18, 0, 2.18):
        b.box((x, 0.4, 0.8), (0.05, 0.06, 1.6), "Black", 0)
    b.box((0, 0.36, 1.6), (4.4, 0.22, 0.04), "DeskTop", 0.005)
    for x in (-0.72, 0.74):
        b.box((x, 0.02, 0.86), (0.04, 0.6, 0.24), "Plum", 0.01)
    for x in (-1.5, 0.35, 1.7):                                                  # lamba
        b.limb((x, 0.3, 1.62), (x + 0.12, 0.2, 1.95), 0.012, 0.012, "Black", 5)
        b.limb((x + 0.12, 0.2, 1.95), (x + 0.05, -0.12, 1.85), 0.012, 0.012, "Black", 5)
        b.limb((x + 0.05, -0.12, 1.87), (x + 0.05, -0.18, 1.74), 0.03, 0.08, "Black", 10)
    for i, (x, m, h) in enumerate(((-1.9, "White", 0.22), (-1.65, "White", 0.26), (-0.9, "Red", 0.27), (0.9, "Teal", 0.24), (1.02, "Gold", 0.22), (1.14, "Magenta", 0.25), (1.8, "White", 0.2))):
        b.box((x, 0.34, 1.28 + h / 2), (0.1 if i > 2 else 0.2, 0.18, h), m, 0.005)
    return b.done()


def roll_banner():
    """Koridordaki dik afis; kendi tasarimimiz. Onu -Y."""
    b = B("RollBanner")
    b.box((0, 0, 0.04), (0.86, 0.24, 0.08), "LightGrey", 0.01)
    b.box((0, 0.02, 0.98), (0.8, 0.02, 1.8), "SkyA", 0)
    b.box((0, 0.005, 0.35), (0.8, 0.02, 0.54), "MossB", 0)
    b.ball((0, -0.01, 1.18), (0.44, 0.05, 0.44), "Gold", 2)
    for sx in (-0.08, 0.08):
        b.ball((sx, -0.04, 1.24), (0.06, 0.02, 0.09), "Black")
    b.box((0, -0.04, 1.08), (0.18, 0.02, 0.03), "Black", 0)
    b.text("BUILD DAY", (0, -0.01, 1.66), 0.15, "Plum", 0.012)
    b.text("PLAY", (0, -0.015, 0.4), 0.22, "White", 0.012)
    return b.done()


RISE, RUN = 0.46, 0.7
AMFI = (-4.18, 12.9)                                                              # arka sol kose


def amphitheater():
    """L bicimli ahsap amfi. Orijin arka sol kose; uzun kol arka duvarda (koridora bakar), kisa kol sol duvarda."""
    b = B("Amphitheater")
    W, END = 12.7, -7.6
    for i in range(4):
        d, h = RUN * (4 - i), RISE * (i + 1)
        x0 = d - RUN                                                             # uzun kol: x0..W, basamak on yuzu y = -d
        b.box(((x0 + W) / 2, -d + RUN / 2, h / 2), (W - x0, RUN, h), "Ply", 0)
        b.box(((x0 + W) / 2, -d + RUN / 2, h + 0.012), (W - x0, RUN + 0.02, 0.026), "Seat", 0)
        b.box(((d + W) / 2, -d - 0.012, h - 0.004), (W - d, 0.02, 0.02), "Black", 0)
        y1 = -d                                                                  # kisa kol
        b.box((d - RUN / 2, (END + y1) / 2, h / 2), (RUN, y1 - END, h), "Ply", 0)
        b.box((d - RUN / 2, (END + y1) / 2, h + 0.012), (RUN + 0.02, y1 - END, 0.026), "Seat", 0)
        b.box((d + 0.012, (END + y1) / 2, h - 0.004), (0.02, y1 - END, 0.02), "Black", 0)
    for i in range(3):                                                           # ara basamak kutulari
        b.box((6.2, -RUN * (4 - i) - 0.16, RISE * i + RISE / 4 + 0.012), (0.7, 0.34, RISE / 2), "Tribune", 0)
        b.box((RUN * (4 - i) + 0.16, -5.4, RISE * i + RISE / 4 + 0.012), (0.34, 0.7, RISE / 2), "Tribune", 0)
    for t, x, i, s in (("LIVE BETTER.", 4.4, 0, 0.27), ("TRUST THE PROCESS", 8.6, 1, 0.22), ("IMAGINE BIGGER", 11.2, 0, 0.24), ("DO GOOD THINGS", 4.4, 2, 0.2),
                       ("THINK BIG", 11.4, 2, 0.2), ("TEAMWORK MAKES THE DREAMWORK", 8.4, 3, 0.17)):
        b.text(t, (x, -RUN * (4 - i) - 0.004, RISE * i + RISE / 2), s, "White", 0.012)
    seats = [(x, -RUN * (4 - i) - 0.05, i, 0) for x, i in ((3.6, 1), (5.2, 1), (7.4, 1), (9.0, 1), (12.2, 1), (3.0, 2), (5.6, 2), (7.6, 2), (10.0, 2), (12.3, 2), (2.2, 3), (4.6, 3), (7.0, 3), (9.7, 3), (12.0, 3))]
    seats += [(RUN * (4 - i) + 0.05, y, i, 0) for y, i in ((-6.6, 1), (-4.2, 1), (-3.4, 2), (-5.9, 2), (-6.9, 3), (-4.4, 3))]
    for x, y, i, _ in seats:                                                     # sehpalar
        z = RISE * i + 0.18
        b.box((x, y, z + 0.06), (0.07, 0.07, 0.24), "Black", 0.015)
        b.limb((x, y, z + 0.06), (x, y, z + 0.62), 0.013, 0.013, "Black", 6)
        b.limb((x, y, z + 0.62), (x, y, z + 0.645), 0.15, 0.15, "Black", 12)
    return b.done()


def stage_screen():
    """Mor LED duvar; onu -Y'ye bakar."""
    b = B("StageScreen")
    b.box((0, 0.1, 0.2), (3.3, 0.34, 0.4), "Ply", 0.01)
    b.box((0, 0.1, 1.38), (3.3, 0.12, 1.94), "Black", 0.01)
    for i, m in enumerate(("LedA", "LedB", "LedC", "LedD", "LedE")):
        b.box((-1.28 + i * 0.64, 0.035, 1.38), (0.64, 0.012, 1.84), m, 0)
    b.logo((0, 0.025, 1.52), 2.3, 0.015, "LogoWhite")
    b.text("Where dreams come true!", (0.2, 0.02, 1.05), 0.17, "White", 0.012)
    return b.done()


def jury_table():
    """Juri +Y'ye (sahneye) bakar."""
    b = B("JuryTable")
    b.box((0, 0, 0.73), (2.3, 0.6, 0.05), "DeskTop", 0.01)
    b.box((0, 0.24, 0.38), (2.24, 0.04, 0.66), "Plum", 0.006)
    for s in (-1, 1):
        b.box((s * 1.08, 0, 0.36), (0.05, 0.5, 0.7), "Black", 0.008)
    for i, m in enumerate(("Gold", "Magenta", "Teal")):
        x = -0.72 + i * 0.72
        b.box((x, 0.12, 0.81), (0.26, 0.03, 0.12), m, 0.004, (-15, 0, 0))
        b.box((x, -0.08, 0.76), (0.21, 0.28, 0.008), "White", 0)
        b.limb((x + 0.22, 0.0, 0.755), (x + 0.22, 0.0, 0.86), 0.028, 0.032, "BoothWall", 10)
    return b.done()


def reception():
    """Beyaz karsilama bankosu; ziyaretci -Y tarafinda."""
    b = B("Reception")
    b.box((0, 0, 0.99), (2.3, 0.75, 0.09), "White", 0.03)
    b.box((-0.5, 0.05, 0.48), (0.95, 0.55, 0.95), "White", 0.05, (0, 0, 0), 1.35)
    b.box((0.75, 0.05, 0.48), (0.5, 0.55, 0.95), "LightGrey", 0.05, (0, 0, 0), 1.2)
    b.box((0.35, 0.15, 1.05), (0.24, 0.18, 0.02), "LightGrey", 0.005)
    b.box((0.35, 0.18, 1.14), (0.04, 0.03, 0.18), "LightGrey", 0)
    b.box((0.35, 0.15, 1.36), (0.6, 0.03, 0.36), "LightGrey", 0.01, (8, 0, 0))
    b.ring((-0.5, -0.36, 0.55), 0.13, 0.014, "Accent", 3, (90, 0, 0))
    b.ring((-0.9, 0.1, 1.32), 0.24, 0.02, "Gold", 24, (90, 0, 0))
    return b.done()


def yellow_sofa():
    b = B("YellowSofa")
    b.box((0, 0, 0.24), (1.9, 0.8, 0.4), "SofaYellow", 0.05)
    b.box((0, 0.32, 0.6), (1.9, 0.2, 0.5), "SofaYellow", 0.05)
    for s in (-1, 1):
        b.box((s * 0.88, 0, 0.45), (0.18, 0.8, 0.34), "SofaYellow", 0.05)
    b.box((-0.45, 0.12, 0.56), (0.36, 0.14, 0.32), "Plum", 0.05, (-14, 0, 8))
    b.box((0.4, 0.12, 0.56), (0.36, 0.14, 0.32), "Teal", 0.05, (-14, 0, -8))
    return b.done()


def book_wall():
    """Girisin renkli dev kitaplari; harfler ust uste."""
    b = B("BookWall")
    for i, (w, m, h) in enumerate((("CREATE", "Gold", 1.55), ("CODE", "BookGreen", 1.45), ("PLAY", "Magenta", 1.55), ("PEOPLE", "BookBlue", 1.5), ("GAMES", "Plum", 1.42))):
        x = -0.84 + i * 0.42
        b.box((x, 0, h / 2), (0.4, 0.5, h), m, 0.03)
        for k, c in enumerate(w):
            b.text(c, (x, -0.255, h - 0.2 - k * 0.2), 0.2, "White", 0.012)
    return b.done()


def revolving_door():
    b = B("RevolvingDoor")
    b.limb((0, 0, 0), (0, 0, 0.04), 1.12, 1.12, "Grey", 24)
    for a in (35, 125):
        b.box((0, 0, 1.25), (2.0, 0.03, 2.35), "Glass", 0, (0, 0, a))
        b.box((0, 0, 0.12), (2.04, 0.06, 0.12), "Black", 0, (0, 0, a))
        b.box((0, 0, 2.44), (2.04, 0.06, 0.08), "Black", 0, (0, 0, a))
        for s in (-1, 1):
            c, d = math.cos(math.radians(a)) * s, math.sin(math.radians(a)) * s
            b.box((c, d, 1.25), (0.06, 0.06, 2.4), "Black", 0, (0, 0, a))
            b.limb((c * 0.6, d * 0.6, 0.9), (c * 0.6, d * 0.6, 1.5), 0.03, 0.03, "White", 6)
    b.limb((0, 0, 0), (0, 0, 2.5), 0.05, 0.05, "Black", 8)
    b.ring((0, 0, 2.52), 1.08, 0.05, "Black", 24)
    return b.done()


BUILD.update({"GroundFloor": ground_floor, "Amphitheater": amphitheater, "StageScreen": stage_screen, "JuryTable": jury_table,
              "Reception": reception, "YellowSofa": yellow_sofa, "BookWall": book_wall, "RevolvingDoor": revolving_door,
              "Turnstiles": turnstiles, "TeamOffice": team_office, "RollBanner": roll_banner})
BUILD.pop("Tribune", None)                                                        # yerine Amphitheater geldi
LAYOUT[:] = [t for t in LAYOUT if t[0] not in ("Sign", "Tribune")]                # yosun logo ve tribun aslinda amfide
JURY, JURY_RZ = (8.35, 7.0), -41
_jx, _jy = math.cos(math.radians(JURY_RZ)), math.sin(math.radians(JURY_RZ))
JURY_SEATS = [(round(JURY[0] + s * 0.72 * _jx + 0.7 * _jy, 2), round(JURY[1] + s * 0.72 * _jy - 0.7 * _jx, 2)) for s in (-1, 0, 1)]
STAGE = (10.4, 9.3, 135)                                                           # sunan kisi: x, y, rz
AUDIENCE = [(x, round(AMFI[1] - RUN * (4 - i) + 0.2, 2), round(RISE * (i + 1) - 0.49, 2)) for x, i in ((5.6, 0), (6.4, 0), (7.4, 1), (4.7, 1), (6.0, 2), (8.1, 2))]
LAYOUT += [("Whiteboard", (-0.95, 3.95, 0.95), 0), ("GroundFloor", (0, 0, 0), 0), ("Amphitheater", (*AMFI, 0), 0),
           ("Sign", (-4.14, 8.6, 2.05), 90), ("StageScreen", (11.0, 11.2, 0), -25), ("JuryTable", (*JURY, 0), JURY_RZ)]
LAYOUT += [("Chair", (x, y, 0), JURY_RZ) for x, y in JURY_SEATS]
for _y in (-0.55, 3.65):                                                            # karsi iki ofis
    LAYOUT.append(("TeamOffice", (10.2, _y - 0.05, 0), 0))
    for _x in (8.75, 10.2, 11.65):
        LAYOUT += [("PC", (_x, _y - 0.1, 0.765), 0), ("Chair", (_x, _y - 0.8, 0), 0)]
LAYOUT += [("Turnstiles", (DOOR, -5.6, 0), 0), ("RollBanner", (4.8, 3.0, 0), 35), ("Reception", (-0.9, -6.5, 0), 0), ("BookWall", (1.4, -4.9, 0), 0),
           ("YellowSofa", (10.9, -5.9, 0), 0), ("RevolvingDoor", (DOOR, -8.55, -0.2), 0),
           ("Plant", (-3.8, -7.6, 0), 0), ("Plant", (12.2, -5.0, 0), 0), ("Plant", (12.1, 5.0, 0), 0)]


# --- dis kabuk: uzak gorunumde acik ------------------------------------------
def shell():
    b = B("BuildingShell")
    w, d = X1 - X0, Y1 - Y0
    zb, zc, zt = GROUND + H_G, GROUND + H_G + H_BELT, GROUND + H_G + H_BELT + H_CW
    b.box((BX, BY, (GROUND + ROOF) / 2), (w - 0.3, d - 0.3, ROOF - GROUND - 0.02), "PanelB", 0)
    rnd = random.Random(4)
    # on cephe, giris kati: koyu cam
    n = 14
    pw = (w - 0.9) / n
    for i in range(n):
        x = X0 + 0.45 + (i + 0.5) * pw
        if abs(x - DOOR) < 1.7:
            continue
        b.box((x, Y0 + 0.12, GROUND + 1.6), (pw, 0.05, 3.2), rnd.choice(("WinDark", "WinDark", "SkyD")), 0)
        b.box((x - pw / 2, Y0 + 0.08, GROUND + 1.6), (0.07, 0.08, 3.2), "Black", 0)
    b.box((-0.9, Y0 + 0.07, GROUND + 0.55), (2.2, 0.03, 0.95), "White", 0)          # camdan gorunen banko
    b.box((10.9, Y0 + 0.07, GROUND + 0.42), (1.8, 0.03, 0.7), "SofaYellow", 0)
    for i, m in enumerate(("Gold", "BookGreen", "Magenta", "BookBlue", "Plum")):
        b.box((0.8 + i * 0.4, Y0 + 0.07, GROUND + 1.3), (0.36, 0.03, 2.4), m, 0)
    b.box((DOOR, Y0 + 0.12, GROUND + 1.5), (3.2, 0.05, 3.0), "Black", 0)
    # panel cerceve
    b.box((BX, Y0 + 0.05, zb + H_BELT / 2), (w, 0.3, H_BELT), "Panel", 0)
    b.box((BX, Y0 + 0.0, zt + H_TOP / 2), (w, 0.5, H_TOP), "Panel", 0)
    for x in (X0 + 0.55, X1 - 0.55):
        b.box((x, Y0 + 0.0, (zb + zt) / 2), (1.1, 0.5, zt - zb), "Panel", 0)
    for x in (X0 + 0.2, X1 - 0.2):
        b.box((x, Y0 + 0.05, GROUND + H_G / 2), (0.4, 0.3, H_G), "Panel", 0)
    for i in range(1, 12):
        x = X0 + i * w / 12
        b.box((x, Y0 - 0.252, zt + H_TOP / 2), (0.025, 0.01, H_TOP), "PanelLine", 0)
        b.box((x, Y0 - 0.102, zb + H_BELT / 2), (0.025, 0.01, H_BELT), "PanelLine", 0)
    for i in range(7):
        for x in (X0 + 0.55, X1 - 0.55):
            b.box((x, Y0 - 0.252, zb + i * (zt - zb) / 6), (1.1, 0.01, 0.025), "PanelLine", 0)
    # dev cam cephe: 12 x 6, gokyuzu ve agac yansimali
    cols, rows = 12, 6
    cw, rh = (w - 2.2) / cols, H_CW / rows
    for i in range(cols):
        for k in range(rows):
            x, z = X0 + 1.1 + (i + 0.5) * cw, zc + (k + 0.5) * rh
            m = "SkyD" if k < 1 + 2.2 * abs(math.sin(i * 0.9 + 0.6)) else rnd.choice(("SkyA", "SkyB", "SkyC", "SkyA"))
            b.box((x, Y0 + 0.08, z), (cw, 0.05, rh), m, 0)
    for i in range(cols + 1):
        b.box((X0 + 1.1 + i * cw, Y0 + 0.03, zc + H_CW / 2), (0.075, 0.12, H_CW), "Black", 0)
    for k in range(rows + 1):
        b.box((BX, Y0 + 0.045, zc + k * rh), (w - 2.2, 0.06, 0.035), "Black", 0)
    b.box((X0 + 1.1 + 4.5 * cw, Y0 - 0.12, zc + 4.35 * rh), (cw, 0.05, rh * 0.95), "SkyC", 0, (-18, 0, 0))   # acik kanat
    # yan cepheler: panel + dikey pencereler
    for s, x in ((1, X1), (-1, X0)):
        b.box((x - s * 0.08, BY, (GROUND + ROOF) / 2), (0.16, d, ROOF - GROUND), "Panel", 0)
        for k in range(1, 7):
            b.box((x, BY, GROUND + k * 1.5), (0.02, d, 0.025), "PanelLine", 0)
        for k in range(1, 9):
            b.box((x, Y0 + k * d / 9, (GROUND + ROOF) / 2), (0.02, 0.025, ROOF - GROUND), "PanelLine", 0)
        for y in (-5.6, -2.7, 0.2, 3.1, 6.0, 8.9, 11.8):
            for z, h in ((zb - 1.55, 2.0), (zc + 1.2, 1.7), (zc + 3.7, 1.7)):
                b.box((x, y, z), (0.05, 1.15, h), rnd.choice(("WinBlue", "SkyD", "WinDark", "WinLit")), 0)
                b.box((x + s * 0.015, y, z), (0.05, 0.05, h), "Black", 0)
    b.box((BX, Y1 - 0.08, (GROUND + ROOF) / 2), (w, 0.16, ROOF - GROUND), "Panel", 0)
    # sacak: asagi daralan koyu kutu + logo + yan ayaklar
    b.box((DOOR, Y0 - 0.75, GROUND + 3.2), (4.6, 1.5, 0.95), "Canopy", 0.01, (0, 0, 0), 1.2)
    b.logo((DOOR, Y0 - 1.62, GROUND + 3.24), 2.7, 0.06, "LogoWhite")
    for s in (-1, 1):
        b.box((DOOR + s * 1.55, Y0 - 0.45, GROUND + 1.4), (0.55, 1.1, 2.8), "Canopy", 0.01)
    # cati harfleri: beyaz, mor vurgulu
    b.logo((X0 + 4.6, Y0 + 0.3, ROOF + 0.72), 8.4, 0.4, "White", "Accent")
    b.box((X0 + 4.6, Y0 + 0.2, ROOF + 0.06), (8.6, 0.12, 0.08), "Black", 0)
    # teras: cam korkuluk, masalar, kapali semsiyeler
    b.box((BX, BY, ROOF - 0.03), (w - 0.2, d - 0.2, 0.08), "Plaza", 0)
    for x0, y0, x1, y1 in ((X0 + 9.3, Y0 + 0.2, X1 - 0.15, Y0 + 0.2), (X1 - 0.15, Y0 + 0.2, X1 - 0.15, 9.8), (X0 + 0.15, Y0 + 0.2, X0 + 0.15, 9.8)):
        L = max(abs(x1 - x0), abs(y1 - y0))
        cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
        hor = x1 != x0
        b.box((cx, cy, ROOF + 0.5), (L, 0.03, 0.85) if hor else (0.03, L, 0.85), "Glass", 0)
        b.box((cx, cy, ROOF + 0.96), (L, 0.06, 0.05) if hor else (0.06, L, 0.05), "Grey", 0)
        for k in range(int(L // 1.8) + 1):
            t = k / (L // 1.8)
            b.box((x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, ROOF + 0.48), (0.05, 0.05, 0.96), "Grey", 0)
    for x, y in ((-2.4, -3.2), (1.2, -4.6), (4.6, -3.0), (8.0, -4.8), (10.8, -2.6), (-1.0, -0.6), (7.6, -1.0), (3.0, -0.6), (-2.2, 3.4), (1.6, 5.0), (5.4, 3.2), (9.2, 4.6), (-0.6, 7.4), (4.0, 7.2), (8.0, 7.6), (11.0, 1.4)):
        b.box((x, y, ROOF + 0.74), (1.3, 0.85, 0.06), "DeskTop", 0.01)
        b.box((x, y, ROOF + 0.37), (0.9, 0.1, 0.7), "DarkGrey", 0)
        for s in (-1, 1):
            for q in (-0.32, 0.32):
                b.box((x + q, y + s * 0.72, ROOF + 0.44), (0.46, 0.44, 0.06), "DarkGrey", 0.01)
                b.box((x + q, y + s * 0.92, ROOF + 0.68), (0.46, 0.05, 0.46), "DarkGrey", 0.01)
                b.box((x + q, y + s * 0.72, ROOF + 0.21), (0.38, 0.36, 0.42), "Black", 0)
    for x, y in ((-3.6, -5.6), (3.0, -5.9), (9.6, -6.2), (12.0, -3.8), (-3.6, -0.4), (5.9, -1.2), (-0.2, 3.0), (3.6, 4.6), (7.3, 3.4), (11.4, 6.4), (2.0, 7.2)):
        b.box((x, y, ROOF + 0.12), (0.7, 0.7, 0.22), "White", 0.04)
        b.limb((x, y, ROOF + 0.2), (x, y, ROOF + 2.7), 0.035, 0.035, "Black", 6)
        b.limb((x, y, ROOF + 1.0), (x, y, ROOF + 2.6), 0.2, 0.05, "DarkGrey", 7)
    # teras kati: koyu cam, sacak ve ikinci tabela
    b.box((BX, 11.75, ROOF + 1.35), (w - 1.6, 3.1, 2.7), "WinDark", 0)
    for i in range(12):
        b.box((X0 + 0.8 + i * (w - 1.6) / 11, 10.19, ROOF + 1.35), (0.08, 0.06, 2.7), "Black", 0)
    for x in (1.0, 7.4):
        b.box((x, 10.17, ROOF + 1.2), (1.3, 0.04, 2.3), "WinLit", 0)
    b.box((BX, 11.4, ROOF + 3.05), (w - 0.4, 3.9, 0.75), "Panel", 0)
    b.box((BX, 11.4, ROOF + 3.44), (w - 0.7, 3.6, 0.06), "PanelB", 0)
    b.logo((BX, 9.44, ROOF + 3.05), 4.2, 0.12, "LogoWhite", "Accent")
    for x in (0.5, 3.2, 8.6):                                                      # klima gruplari
        b.box((x, 11.9, ROOF + 3.95), (1.6, 1.2, 1.0), "WallWhite", 0.03)
        b.limb((x, 11.9, ROOF + 4.45), (x, 11.9, ROOF + 4.55), 0.45, 0.45, "DarkGrey", 14)
    return b.done()


def round_tower():
    """Soldaki yuvarlak komsu kule: beyaz kusak, cam bant, yatay lameller."""
    b = B("TowerRound")
    b.limb((0, 0, 0), (0, 0, 22.6), 4.4, 4.4, "WinDark", 28)
    for f in range(7):
        z = f * 3.2
        b.limb((0, 0, z), (0, 0, z + 1.1), 4.7, 4.7, "TowerWhite", 28)
        b.limb((0, 0, z + 2.0), (0, 0, z + 2.05), 4.52, 4.52, "TowerGrey", 28)
        for k in range(3):
            b.ring((0, 0, z + 2.5 + k * 0.2), 5.0, 0.035, "TowerGrey", 28)
    b.limb((0, 0, 22.4), (0, 0, 23.4), 4.7, 4.7, "TowerWhite", 28)
    return b.done()


def white_tower():
    b = B("TowerWhite")
    b.box((0, 0, 9), (11, 9, 18), "TowerWhite", 0)
    for k in range(1, 12):
        b.box((0, 0, k * 1.5), (11.03, 9.03, 0.04), "TowerLine", 0)
    for i in range(1, 7):
        b.box((-5.5 + i * 11 / 7, 0, 9), (0.04, 9.03, 18), "TowerLine", 0)
    for i in range(1, 6):
        b.box((0, -4.5 + i * 1.5, 9), (11.03, 0.04, 18), "TowerLine", 0)
    for k in range(5):
        b.box((-0.8, -4.5, 3 + k * 3.0), (6.2, 0.06, 0.8), "WinDark", 0)
        b.box((5.5, 0.6, 3 + k * 3.0), (0.06, 5.0, 0.8), "WinDark", 0)
    return b.done()


def grey_block():
    b = B("BlockGrey")
    b.box((0, 0, 8.2), (13, 8, 16.4), "TowerGrey", 0)
    b.box((0, 0, 16.5), (13.4, 8.4, 0.4), "Grey", 0)
    rnd = random.Random(8)
    for f in range(5):
        for i in range(6):
            b.box((-5.3 + i * 2.1, -4.0, 2.0 + f * 3.1), (1.35, 0.08, 1.4), "White", 0)
            b.box((-5.3 + i * 2.1, -4.03, 2.0 + f * 3.1), (1.18, 0.08, 1.2), rnd.choice(("WinDark", "WinBlue", "WinDark", "WinLit")), 0)
        for i in range(3):
            b.box((6.5, -2.5 + i * 2.5, 2.0 + f * 3.1), (0.08, 1.35, 1.4), "White", 0)
            b.box((6.53, -2.5 + i * 2.5, 2.0 + f * 3.1), (0.08, 1.18, 1.2), "WinDark", 0)
    return b.done()


def street():
    """Zemin; ust yuzeyi z=0, GROUND kotuna konur. Eski Buyukdere Caddesi onde."""
    b = B("Street")
    b.box((4, -2, -0.35), (76, 68, 0.5), "Grass", 0)
    rnd = random.Random(2)
    for _ in range(40):
        x, y = rnd.uniform(-32, 40), rnd.uniform(-34, 30)
        b.limb((x, y, -0.1), (x, y, -0.092), (r := rnd.uniform(0.6, 2.0)), r, "GrassB", 9)
    b.box((4.2, -1.9, -0.06), (24.5, 32.7, 0.1), "Plaza", 0)                               # koyu tas avlu
    for i in range(1, 17):
        b.box((-8.05 + i * 1.45, -13.4, -0.009), (0.035, 9.7, 0.006), "PlazaB", 0)
    for i in range(7):
        b.box((4.2, -17.6 + i * 1.45, -0.008), (24.5, 0.035, 0.006), "PlazaB", 0)
    b.box((4, -23.4, -0.08), (76, 6.4, 0.06), "Road", 0)
    b.box((27, -2, -0.079), (6.4, 68, 0.06), "Road", 0)
    for y in (-19.3, -27.5):
        for x0, x1 in ((-34, 23), (31, 42)):
            b.box(((x0 + x1) / 2, y, -0.045), (x1 - x0, 1.8, 0.1), "Walk", 0)
    for x in (22.9, 31.1):
        for y0, y1 in ((-36, -27.0), (-19.8, 32)):
            b.box((x, (y0 + y1) / 2, -0.046), (1.8, y1 - y0, 0.1), "Walk", 0)
    for i in range(38):
        x = -33 + i * 2
        if not 22.5 < x < 31.5:
            b.box((x, -23.4, -0.045), (1.0, 0.12, 0.012), "RoadLine", 0)
        y = -35 + i * 2
        if not -28 < y < -19 and y < 32:
            b.box((27, y, -0.044), (0.12, 1.0, 0.012), "RoadLine", 0)
    for i in range(8):
        b.box((21.0, -26.2 + i * 0.8, -0.043), (1.6, 0.42, 0.012), "RoadLine", 0)
        b.box((24.2 + i * 0.8, -17.9, -0.043), (0.42, 1.6, 0.012), "RoadLine", 0)
    b.box((-17, -11.5, -0.06), (13.5, 9.0, 0.06), "Road", 0)                                # otopark
    for i in range(5):
        b.box((-22.4 + i * 2.7, -9.3, -0.026), (0.1, 3.4, 0.012), "RoadLine", 0)
    b.box((-17, -7.6, -0.026), (10.9, 0.1, 0.012), "RoadLine", 0)
    for s, x in ((-1, -7.4), (1, 15.8)):                                                   # isikli banklar
        b.box((x, -12.5, 0.24), (0.7, 5.6, 0.46), "DarkGrey", 0.02)
        b.box((x - s * 0.36, -12.5, 0.4), (0.03, 5.5, 0.05), "WinLit", 0)
        b.box((x, -12.5, 0.49), (0.74, 5.6, 0.05), "DeskTop", 0.01)
    return b.done()


def flag():
    b = B("Flag")
    b.box((0, 0, 0.05), (0.7, 0.7, 0.1), "Black", 0.02)
    b.limb((-0.3, 0, 0.1), (-0.3, 0, 3.3), 0.025, 0.02, "Grey", 6)
    b.box((0.03, 0, 2.0), (0.62, 0.03, 2.5), "White", 0.01)
    for i, c in enumerate("STARTGATE"):
        b.text(c, (0.03, -0.02, 3.08 - i * 0.265), 0.25, "Plum", 0.01)
    return b.done()


def pot_tree():
    b = B("PotTree")
    b.limb((0, 0, 0), (0, 0, 0.75), 0.26, 0.38, "Teal", 10)
    b.limb((0, 0, 0.7), (0, 0, 1.2), 0.04, 0.04, "Trunk", 6)
    for i in range(12):
        a = i * 2.4
        b.leaf((0, 0, 1.0 + i * 0.03), (0.75 * math.cos(a), 0.75 * math.sin(a), 1.35 + 0.07 * i), 0.1, ("Green", "GreenDark", "MossB")[i % 3])
    return b.done()


CITY = {"BuildingShell": shell, "TowerRound": round_tower, "TowerWhite": white_tower, "BlockGrey": grey_block, "Street": street,
        "Flag": flag, "PotTree": pot_tree, "TreePink": lambda: tree("TreePink", "LeafPink", "LeafPinkB"),
        "TreeGreen": lambda: tree("TreeGreen", "LeafGreen", "LeafGreenB"), "TreePine": pine, "Car": car, "StreetLamp": lamp}
CITY_LAYOUT = [("BuildingShell", (0, 0, 0), 0), ("Street", (0, 0, GROUND), 0), ("TowerRound", (-12.5, 5.5, GROUND), 0),
               ("TowerWhite", (16.0, 21.5, GROUND), 0), ("BlockGrey", (-4.0, 24.0, GROUND), 0),
               ("Flag", (-1.6, -10.4, GROUND), 0), ("PotTree", (-4.0, -9.4, GROUND), 0), ("PotTree", (12.4, -9.4, GROUND), 40)]
for _x, _y, _m in ((-9.5, -5, "TreeGreen"), (-10.5, -16.6, "TreePink"), (-19, -2, "TreePine"), (-22, 4, "TreeGreen"), (-20, 12, "TreePine"),
                   (18.2, -4, "TreeGreen"), (19.5, 1.5, "TreePink"), (18.6, 7, "TreePine"), (19.2, -13.5, "TreePink"),
                   (6.0, 18.5, "TreeGreen"), (-13, 14, "TreePink"), (-28, -4, "TreePink"), (-27, -14, "TreeGreen"), (35, -6, "TreePink"),
                   (36, 4, "TreeGreen"), (35, 14, "TreePine"), (35, -31, "TreeGreen"), (16, -31, "TreePink"), (5, -30.5, "TreeGreen"),
                   (-7, -31.5, "TreePine"), (-18, -30.5, "TreePink")):
    CITY_LAYOUT.append((_m, (_x, _y, GROUND - 0.1), (_x * 37 + _y * 11) % 360))
CITY_LAYOUT += [("Car", (-21.05, -9.4, GROUND - 0.03), 180), ("Car", (-15.65, -9.4, GROUND - 0.03), 0), ("Car", (-4, -24.9, GROUND - 0.05), -90),
                ("Car", (28.5, 3, GROUND - 0.05), 0), ("Car", (9.5, -21.9, GROUND - 0.05), 90)]
for _x in (-13, 1, 15):
    CITY_LAYOUT.append(("StreetLamp", (_x, -19.6, GROUND), 180))
for _y in (-9, 4, 17):
    CITY_LAYOUT.append(("StreetLamp", (23.2, _y, GROUND), -90))
