# Market esyalari, Software Inc.'teki gibi seviyeli ve yumusak hacimli. build_people_city.py icinden exec edilir.
# Hepsi kendi cizimimiz. Oturan -Y'de durur, sandalyenin sirti -Y. Masa ustu 0.75, oturma yuksekligi 0.51.
MATS.update({
    "Beige": ("D2C6B2", 0.75, 0, 1), "BeigeDark": ("A79A86", 0.85, 0, 1), "Crt": ("1B2B26", 0.25, 0.05, 1),
    "Holo": ("58D6FF", 0.3, 0.9, 0.42), "HoloLine": ("C9F4FF", 0.4, 2, 1), "Leather": ("4A2E3A", 0.55, 0, 1), "LeatherB": ("63404F", 0.55, 0, 1),
    "ShellRed": ("D8394F", 0.45, 0, 1), "ShellRedB": ("A92A3F", 0.6, 0, 1), "ShelfFrame": ("C9CBD6", 0.7, 0, 1), "ShelfWood": ("4E3A34", 0.8, 0, 1),
    "Shade": ("FFF1CF", 0.6, 1.6, 1), "TopWhite": ("CFC9D6", 0.5, 0, 1), "Steel": ("8E93A3", 0.4, 0, 1), "Chrome": ("C3C7D2", 0.25, 0, 1),
    "Pine": ("DDB48A", 0.7, 0, 1), "PineDark": ("B98B63", 0.8, 0, 1), "TopDark": ("26302F", 0.45, 0, 1), "LegWhite": ("D9D3E0", 0.5, 0, 1),
    "Graphite": ("3B4150", 0.6, 0, 1), "GraphiteD": ("272B37", 0.7, 0, 1), "Fabric": ("4F7FC0", 0.95, 0, 1), "FabricD": ("3C659E", 0.95, 0, 1),
    "Mesh": ("5A6072", 0.9, 0, 1), "Mint": ("3DBE8B", 0.8, 0, 1), "SofaY": ("EDB62E", 0.9, 0, 1), "SofaYD": ("CF9A1F", 0.9, 0, 1),
    "Snake": ("5E8C4A", 0.7, 0, 1), "SnakeD": ("3F6B3C", 0.7, 0, 1), "SnakeL": ("B9C26A", 0.7, 0, 1), "Pot": ("E3D9E2", 0.5, 0, 1), "Soil": ("3A2A26", 1, 0, 1),
    "Water": ("6FB7E8", 0.1, 0.1, 0.55), "RackBlue": ("2F7BE6", 0.4, 0.9, 1), "Can1": ("E5484D", 0.4, 0, 1), "Can2": ("3FA7F0", 0.4, 0, 1),
    "Can3": ("F2B632", 0.4, 0, 1), "GlowW": ("EAF4FF", 0.4, 0.9, 1), "ArcP": ("6A2E8C", 0.6, 0, 1), "Clay": ("B4694A", 0.85, 0, 1),
})


class S(B):
    """B'nin yumusak hali: yuvarlak kenar, puruzsuz golge, kavisli yuzey."""

    def _bm(self, t, m, mx=None):
        bmesh.ops.recalc_face_normals(t, faces=t.faces[:])
        self._add(t, m, mx or Matrix())
        return self

    @staticmethod
    def _mx(c, rot):
        return Matrix.Translation(c) @ Euler([math.radians(a) for a in rot]).to_matrix().to_4x4()

    def box(self, c, s, m, bev=0.012, rot=(0, 0, 0), taper=1.0, seg=None):
        t = bmesh.new()
        bmesh.ops.create_cube(t, size=1)
        for v in t.verts:
            k = taper if v.co.z > 0 else 1
            v.co = Vector((v.co.x * s[0] * k, v.co.y * s[1] * k, v.co.z * s[2]))
        if bev:
            bmesh.ops.bevel(t, geom=t.edges[:], offset=min(bev, min(s) * 0.45), segments=seg or (3 if bev > 0.014 else 2 if bev > 0.006 else 1), profile=0.5, affect="EDGES")
        return self._bm(t, m, self._mx(c, rot))

    def pad(self, c, s, m, n=4.5, rot=(0, 0, 0), cuts=5, bend=0.0):
        """Minder: kosesi yuvarlak, ortasi sisik kutu. bend: x boyunca one kivrilma (m)."""
        t = bmesh.new()
        bmesh.ops.create_cube(t, size=2)
        bmesh.ops.subdivide_edges(t, edges=t.edges[:], cuts=cuts, use_grid_fill=True)
        for v in t.verts:
            x, y, z = v.co
            k = 1 / (abs(x) ** n + abs(y) ** n + abs(z) ** n) ** (1 / n)
            x, y, z = x * k, y * k, z * k
            v.co = Vector((x * s[0] / 2, y * s[1] / 2 + bend * x * x, z * s[2] / 2))
        return self._bm(t, m, self._mx(c, rot))

    def lathe(self, prof, m, c=(0, 0, 0), seg=24, rot=(0, 0, 0)):
        """(yaricap, z) listesini dondurur."""
        t = bmesh.new()
        rows = []
        for r, z in prof:
            rows.append([t.verts.new((max(r, 1e-4) * math.cos(a), max(r, 1e-4) * math.sin(a), z)) for a in (2 * math.pi * i / seg for i in range(seg))])
        for p, q in zip(rows, rows[1:]):
            for i in range(seg):
                j = (i + 1) % seg
                t.faces.new((p[i], p[j], q[j], q[i]))
        t.faces.new(rows[0][::-1])
        t.faces.new(rows[-1])
        return self._bm(t, m, self._mx(c, rot))

    def tube(self, pts, r, m, seg=8, step=5, r2=None):
        """Noktalardan gecen yumusak boru."""
        P = [Vector(p) for p in pts]
        path = []
        if len(P) == 2 or step == 1:
            path = P
        else:
            Q = [P[0] * 2 - P[1]] + P + [P[-1] * 2 - P[-2]]
            for i in range(1, len(Q) - 2):
                a, b, c, d = Q[i - 1:i + 3]
                for k in range(step):
                    u = k / step
                    path.append(0.5 * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u ** 3))
            path.append(P[-1])
        t = bmesh.new()
        rows, up = [], None
        for i, p in enumerate(path):
            d = (path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)]).normalized()
            if up is None:
                up = d.orthogonal().normalized()
            up = (up - d * up.dot(d)).normalized()
            side = d.cross(up)
            rr = r if r2 is None else r + (r2 - r) * i / (len(path) - 1)
            rows.append([t.verts.new(p + (up * math.cos(a) + side * math.sin(a)) * rr) for a in (2 * math.pi * k / seg for k in range(seg))])
        for p, q in zip(rows, rows[1:]):
            for i in range(seg):
                t.faces.new((p[i], p[(i + 1) % seg], q[(i + 1) % seg], q[i]))
        t.faces.new(rows[0][::-1])
        t.faces.new(rows[-1])
        return self._bm(t, m)

    def sheet(self, f, m, nu=10, nv=10, th=0.015, edge=None):
        """f(u, v) -> nokta, u ve v 0..1. Kalinligi olan kavisli yuzey."""
        t = bmesh.new()
        g = [[Vector(f(i / nu, j / nv)) for j in range(nv + 1)] for i in range(nu + 1)]
        A, C = [], []
        for i in range(nu + 1):
            ra, rc = [], []
            for j in range(nv + 1):
                du = g[min(i + 1, nu)][j] - g[max(i - 1, 0)][j]
                dv = g[i][min(j + 1, nv)] - g[i][max(j - 1, 0)]
                n = du.cross(dv)
                n = n.normalized() * th / 2 if n.length > 1e-9 else Vector((0, 0, th / 2))
                ra.append(t.verts.new(g[i][j] + n))
                rc.append(t.verts.new(g[i][j] - n))
            A.append(ra)
            C.append(rc)
        for i in range(nu):
            for j in range(nv):
                t.faces.new((A[i][j], A[i + 1][j], A[i + 1][j + 1], A[i][j + 1]))
                t.faces.new((C[i][j], C[i][j + 1], C[i + 1][j + 1], C[i + 1][j]))
        for i in range(nu):
            for j in (0, nv):
                t.faces.new((A[i][j], C[i][j], C[i + 1][j], A[i + 1][j]))
        for j in range(nv):
            for i in (0, nu):
                t.faces.new((A[i][j], A[i][j + 1], C[i][j + 1], C[i][j]))
        return self._bm(t, m)

    def done(self):
        me = super().done()
        for p in me.polygons:
            p.use_smooth = True
        me.set_sharp_from_angle(angle=math.radians(38))
        return me


def mix(a, b, t):
    return a + (b - a) * t


def crt(b, z, w, h, body="Beige", back="BeigeDark", tilt=-4):
    """Tuplu ekran: disbukey cam, kademeli tup, havalandirma yariklari."""
    b.box((0, 0.03, z), (w, 0.13, h), body, 0.03, (tilt, 0, 0), seg=4)
    b.box((0, 0.17, z - 0.005), (w * 0.86, 0.2, h * 0.86), body, 0.05, (tilt, 0, 0), seg=4)
    b.box((0, 0.3, z - 0.02), (w * 0.6, 0.14, h * 0.6), back, 0.04, (tilt, 0, 0), seg=4)
    b.box((0, -0.03, z + 0.015), (w * 0.86, 0.02, h * 0.78), back, 0.02, (tilt, 0, 0), seg=3)
    b.pad((0, -0.028, z + 0.018), (w * 0.78, 0.045, h * 0.68), "Crt", 7, (tilt, 0, 0))
    for i in range(7):
        b.box((-w * 0.3 + i * w * 0.1, 0.17, z + h * 0.43 - 0.006), (w * 0.045, 0.13, 0.012), back, 0.003, (tilt, 0, 0))
    b.box((w * 0.36, -0.038, z - h * 0.43), (0.03, 0.012, 0.014), "CodeGreen", 0.003)
    for i in range(3):
        b.lathe([(0.009, 0), (0.009, 0.012), (0.006, 0.014)], back, (-w * 0.36 + i * 0.035, -0.034, z - h * 0.43), 10, (90, 0, 0))


def keyboard(b, y, w, body, key, alt, d=0.16, rows=5, cols=14, z=0):
    b.box((0, y, z + 0.018), (w, d, 0.03), body, 0.01, (4, 0, 0), seg=3)
    kw = (w - 0.03) / cols
    for r in range(rows):
        kz = z + 0.037 + (rows / 2 - r) * 0.0022
        ky = y + d / 2 - 0.022 - r * (d - 0.03) / rows
        if r == rows - 1:
            b.box((-0.02, ky, kz), (w * 0.42, (d - 0.045) / rows, 0.013), key, 0.003)
            for s in (-1, 1):
                b.box((s * w * 0.36 - 0.01, ky, kz), (w * 0.2, (d - 0.045) / rows, 0.013), alt, 0.003)
            continue
        for c in range(cols):
            b.box((-w / 2 + 0.015 + (c + 0.5) * kw, ky, kz), (kw * 0.82, (d - 0.045) / rows, 0.013), alt if c in (0, cols - 1) or r == 0 and c % 5 == 0 else key, 0.003)


def mouse(b, x, y, m, dark, pad=None):
    if pad:
        b.box((x, y, 0.003), (0.22, 0.2, 0.006), pad, 0.002)
    b.pad((x, y, 0.02), (0.062, 0.105, 0.042), m, 2.6, cuts=4)
    b.box((x, y + 0.028, 0.038), (0.006, 0.03, 0.01), dark, 0.002)


def mug(b, x, y, m, z=0):
    b.lathe([(0.03, 0), (0.036, 0.006), (0.036, 0.085), (0.03, 0.085), (0.029, 0.07), (0, 0.07)], m, (x, y, z), 16)
    b.tube([(x + 0.034, y, z + 0.07), (x + 0.062, y, z + 0.062), (x + 0.062, y, z + 0.03), (x + 0.034, y, z + 0.02)], 0.006, m, 6, 3)


def old_pc():
    """Hepsi bir arada bej bilgisayar: ekran ve klavye tek govde (Software Inc.'in 1980 bilgisayari gibi)."""
    b = S("OldPC")
    b.box((0, 0.13, 0.05), (0.46, 0.42, 0.1), "Beige", 0.025, seg=4)
    crt(b, 0.29, 0.46, 0.38)
    for i in range(2):                                                               # disket suruculeri
        b.box((0.1, -0.082, 0.062 - i * 0.034), (0.2, 0.012, 0.022), "BeigeDark", 0.004)
        b.box((0.1, -0.09, 0.062 - i * 0.034), (0.15, 0.006, 0.005), "Black", 0)
    b.box((-0.15, -0.084, 0.045), (0.07, 0.01, 0.05), "Salmon", 0.004)
    b.box((0, -0.25, 0.028), (0.48, 0.23, 0.044), "Beige", 0.018, (5, 0, 0), seg=4)
    for r in range(5):
        for c in range(12):
            if r == 4 and 2 < c < 9:
                continue
            b.box((-0.198 + c * 0.036, -0.172 - r * 0.036, 0.058 - r * 0.0032), (0.029, 0.029, 0.018), "BeigeDark" if c in (0, 11) or r == 0 else "White", 0.005)
    b.box((-0.005, -0.316, 0.045), (0.21, 0.029, 0.018), "White", 0.005)
    for r, w in enumerate((0.2, 0.13, 0.22, 0.16)):
        b.box((-0.13 + w / 2, -0.052 - r * 0.002, 0.39 - r * 0.04), (w, 0.004, 0.013), "CodeGreen", 0)
    for i, m in enumerate(("Teal", "Black", "Magenta", "Beige")):
        b.box((-0.38, -0.08, 0.006 + i * 0.011), (0.13, 0.13, 0.009), m, 0.002, (0, 0, i * 11 - 8))
    b.box((-0.375, -0.07, 0.046), (0.07, 0.05, 0.002), "White", 0, (0, 0, 25))
    mug(b, 0.42, -0.02, "Salmon")
    return b.done()


def nineties_pc():
    """Yatay kasa ustunde gri tuplu ekran, ayri klavye ve top fare."""
    b = S("NinetiesPC")
    b.box((0, 0.12, 0.07), (0.5, 0.44, 0.13), "ShelfFrame", 0.016, seg=3)
    b.box((0, -0.105, 0.07), (0.47, 0.014, 0.11), "TopWhite", 0.006)
    b.box((0.12, -0.115, 0.092), (0.19, 0.01, 0.034), "Steel", 0.004)                # CD
    b.box((0.12, -0.121, 0.092), (0.15, 0.004, 0.004), "Black", 0)
    b.box((0.12, -0.115, 0.05), (0.14, 0.01, 0.022), "Steel", 0.004)
    b.box((0.12, -0.121, 0.05), (0.1, 0.004, 0.005), "Black", 0)
    b.lathe([(0.018, 0), (0.018, 0.01), (0.012, 0.014)], "Steel", (-0.19, -0.11, 0.088), 14, (90, 0, 0))
    b.box((-0.135, -0.114, 0.088), (0.022, 0.006, 0.008), "CodeGreen", 0)
    for i in range(8):
        b.box((-0.2 + i * 0.022, -0.113, 0.042), (0.009, 0.006, 0.034), "Steel", 0.002)
    b.lathe([(0.15, 0.135), (0.13, 0.155), (0.09, 0.175)], "Steel", (0, 0.1, 0), 20)
    crt(b, 0.41, 0.5, 0.42, "TopWhite", "Steel")
    b.box((0, -0.058, 0.43), (0.36, 0.006, 0.25), "SkyD", 0.004, (-4, 0, 0))          # masaustu
    b.box((-0.03, -0.063, 0.44), (0.22, 0.005, 0.15), "White", 0.003, (-4, 0, 0))
    b.box((-0.03, -0.067, 0.505), (0.22, 0.004, 0.02), "BookBlue", 0, (-4, 0, 0))
    for k, w in enumerate((0.15, 0.1, 0.13)):
        b.box((-0.12 + w / 2, -0.066, 0.475 - k * 0.028), (w, 0.004, 0.01), ("Magenta", "Teal", "Gold")[k], 0, (-4, 0, 0))
    b.box((0, -0.06, 0.313), (0.36, 0.005, 0.016), "Steel", 0, (-4, 0, 0))
    keyboard(b, -0.25, 0.46, "TopWhite", "White", "Steel")
    mouse(b, 0.36, -0.25, "TopWhite", "Steel", "BookBlue")
    b.tube([(0.36, -0.19, 0.015), (0.34, -0.1, 0.008), (0.27, -0.03, 0.02)], 0.004, "Steel", 6, 4)
    for s in (-1, 1):                                                                # hoparlor
        b.box((s * 0.38, 0.06, 0.12), (0.11, 0.12, 0.23), "TopWhite", 0.02, (0, 0, -s * 14), seg=3)
        b.lathe([(0.036, 0), (0.034, 0.01), (0.012, 0.004)], "GraphiteD", (s * 0.38 - s * 0.016, -0.002, 0.15), 18, (90, 0, -s * 14))
        b.lathe([(0.02, 0), (0.018, 0.008), (0.006, 0.003)], "GraphiteD", (s * 0.38 - s * 0.016, -0.002, 0.075), 14, (90, 0, -s * 14))
    return b.done()


def laptop():
    b = S("Laptop")
    b.box((0, -0.18, 0.016), (0.42, 0.29, 0.022), "Steel", 0.01, seg=3)
    b.box((0, -0.14, 0.0275), (0.37, 0.14, 0.003), "GraphiteD", 0.001)
    for r in range(5):
        for c in range(13):
            if r == 4 and 3 < c < 9:
                continue
            b.box((-0.168 + c * 0.028, -0.085 - r * 0.027, 0.031), (0.022, 0.021, 0.006), "Graphite", 0.002)
    b.box((0, -0.193, 0.031), (0.134, 0.021, 0.006), "Graphite", 0.002)
    b.box((0, -0.268, 0.028), (0.13, 0.075, 0.003), "Chrome", 0.001)
    b.tube([(-0.17, -0.03, 0.03), (0.17, -0.03, 0.03)], 0.011, "GraphiteD", 10)
    b.box((0, 0.025, 0.175), (0.42, 0.014, 0.29), "Steel", 0.007, (-20, 0, 0), seg=3)
    b.box((0, 0.0165, 0.178), (0.4, 0.004, 0.265), "GraphiteD", 0.001, (-20, 0, 0))
    b.box((0, 0.0135, 0.18), (0.38, 0.004, 0.235), "ScreenBlue", 0, (-20, 0, 0))
    for k, (w, m) in enumerate(((0.1, "LedPink"), (0.17, "White"), (0.13, "CodeGreen"), (0.19, "White"), (0.08, "Gold"), (0.15, "White"))):
        z = 0.262 - k * 0.032
        b.box((-0.16 + w / 2 + (k % 3) * 0.02, 0.009 + (z - 0.18) * 0.364, z), (w, 0.003, 0.011), m, 0, (-20, 0, 0))
    b.ring((0, 0.036, 0.18), 0.03, 0.003, "LedPink", 3, (70, 0, 0))
    mouse(b, 0.32, -0.2, "GraphiteD", "LedPink", "Graphite")
    mug(b, -0.36, -0.05, "Teal")
    b.box((0.4, 0.06, 0.02), (0.2, 0.15, 0.032), "Magenta", 0.004, (0, 0, 12))         # defterler
    b.box((0.4, 0.06, 0.048), (0.18, 0.14, 0.022), "Gold", 0.004, (0, 0, -6))
    b.tube([(0.33, 0.03, 0.065), (0.46, 0.09, 0.065)], 0.005, "Black", 6)
    return b.done()


def pc():
    """Modern: kavisli genis ekran, yan ekran, isikli kasa (yerde), kulaklik."""
    b = S("PC")
    def curve(w, h, z, y0, bow):
        return lambda u, v: ((u - 0.5) * w, y0 - bow * (2 * u - 1) ** 2, z + (v - 0.5) * h)
    b.sheet(curve(0.74, 0.35, 0.34, 0.16, 0.05), "GraphiteD", 12, 1, 0.026)
    b.sheet(curve(0.71, 0.315, 0.345, 0.146, 0.047), "ScreenBlue", 12, 1, 0.006)
    b.box((-0.2, 0.132, 0.36), (0.22, 0.004, 0.25), "GraphiteD", 0, (0, 0, 7))
    for k in range(8):
        w, m = ((0.09, "LedPink"), (0.15, "White"), (0.12, "CodeGreen"), (0.17, "White"), (0.07, "Gold"), (0.14, "White"), (0.1, "CodeGreen"), (0.16, "White"))[k]
        b.box((-0.295 + w / 2 + (k % 3) * 0.014, 0.127, 0.465 - k * 0.028), (w, 0.004, 0.009), m, 0, (0, 0, 7))
    b.box((0.13, 0.135, 0.37), (0.34, 0.004, 0.21), "SkyD", 0, (0, 0, -3))              # oyun penceresi
    b.box((0.13, 0.131, 0.295), (0.34, 0.004, 0.06), "Green", 0, (0, 0, -3))
    for x, h, m in ((0.02, 0.09, "Magenta"), (0.1, 0.05, "Gold"), (0.2, 0.12, "Magenta"), (0.26, 0.06, "Teal")):
        b.box((x, 0.127, 0.325 + h / 2), (0.04, 0.004, h), m, 0, (0, 0, -3))
    b.box((0, 0.2, 0.26), (0.06, 0.03, 0.3), "Graphite", 0.012, seg=3)
    b.box((0, 0.17, 0.012), (0.28, 0.2, 0.02), "Graphite", 0.009, seg=3)
    b.box((0, 0.176, 0.024), (0.2, 0.004, 0.004), "LedPink", 0)
    b.box((0.53, 0.09, 0.3), (0.24, 0.02, 0.4), "GraphiteD", 0.008, (0, 0, -24), seg=2)  # dikey yan ekran
    b.box((0.526, 0.0785, 0.3), (0.215, 0.004, 0.37), "ScreenBlue", 0, (0, 0, -24))
    for k in range(6):
        b.box((0.522, 0.075, 0.44 - k * 0.055), (0.17 - (k % 3) * 0.04, 0.004, 0.03), ("Magenta", "Teal", "White", "Gold", "White", "Teal")[k], 0, (0, 0, -24))
    b.box((0.54, 0.12, 0.05), (0.05, 0.03, 0.1), "Graphite", 0.008)
    b.box((0.54, 0.12, 0.008), (0.18, 0.14, 0.014), "Graphite", 0.006)
    b.box((0.02, -0.24, 0.003), (0.78, 0.26, 0.006), "Plum", 0.002)
    keyboard(b, -0.23, 0.42, "GraphiteD", "Graphite", "LedPink", 0.15, z=0.004)
    mouse(b, 0.31, -0.24, "GraphiteD", "LedPink")
    mug(b, -0.5, -0.12, "White")
    b.tube([(-0.56, 0.12, 0), (-0.56, 0.12, 0.24)], 0.008, "Graphite", 8)             # kulaklik askisi
    b.lathe([(0.055, 0), (0.05, 0.012), (0.01, 0.016)], "Graphite", (-0.56, 0.12, 0), 18)
    b.tube([(-0.645, 0.12, 0.13), (-0.64, 0.12, 0.21), (-0.56, 0.12, 0.262), (-0.48, 0.12, 0.21), (-0.475, 0.12, 0.13)], 0.011, "Magenta", 8, 4)
    for s in (-1, 1):
        b.pad((-0.56 + s * 0.082, 0.12, 0.115), (0.04, 0.08, 0.09), "GraphiteD", 2.6, cuts=3)
    x, y, z = -0.46, 0.08, -0.75                                                     # kasa, masanin altinda
    b.box((x, y, z + 0.24), (0.21, 0.42, 0.44), "GraphiteD", 0.016, seg=3)
    b.box((x, y - 0.214, z + 0.24), (0.16, 0.006, 0.4), "Black", 0.002)
    for i in range(3):
        b.ring((x, y - 0.219, z + 0.115 + i * 0.125), 0.05, 0.005, ("LedPink", "HoloLine", "LedPink")[i], 18, (90, 0, 0))
        for k in range(3):
            b.box((x, y - 0.218, z + 0.115 + i * 0.125), (0.08, 0.003, 0.012), "Graphite", 0, (0, k * 60, 0))
    b.box((x - 0.107, y, z + 0.25), (0.004, 0.34, 0.34), "Crt", 0.001)
    b.box((x - 0.111, y + 0.03, z + 0.2), (0.004, 0.22, 0.03), "LedPink", 0)
    b.box((x - 0.111, y + 0.06, z + 0.32), (0.004, 0.08, 0.08), "HoloLine", 0)
    for u in (-1, 1):
        for w in (-1, 1):
            b.box((x + u * 0.075, y + w * 0.16, z + 0.01), (0.03, 0.05, 0.02), "Black", 0.003)
    return b.done()


def holo_pc():
    """Yaydan yukselen kavisli saydam ekran, donen kup, isikli klavye."""
    b = S("HoloPC")
    b.sheet(lambda u, v: (0.56 * math.sin(mix(-0.95, 0.95, u)), -0.33 + 0.56 * math.cos(mix(-0.95, 0.95, u)), 0.02 + 0.03 * v), "TopWhite", 24, 1, 0.07)
    b.sheet(lambda u, v: (0.56 * math.sin(mix(-0.92, 0.92, u)), -0.33 + 0.56 * math.cos(mix(-0.92, 0.92, u)), 0.056 + 0.006 * v), "HoloLine", 24, 1, 0.02)
    P = lambda a, z, r=0.55: (r * math.sin(a), -0.33 + r * math.cos(a), z)
    b.sheet(lambda u, v: P(mix(-0.9, 0.9, u), mix(0.1, 0.5, v)), "Holo", 24, 1, 0.004)
    for z in (0.1, 0.5):
        b.tube([P(mix(-0.9, 0.9, i / 12), z) for i in range(13)], 0.004, "HoloLine", 6, 1)
    for s in (-1, 1):
        b.tube([P(s * 0.9, 0.1), P(s * 0.9, 0.5)], 0.004, "HoloLine", 6)
    def bar(a, z, w, h, m):
        b.sheet(lambda u, v: P(a + (u - 0.5) * w, z + (v - 0.5) * h, 0.543), m, 4, 1, 0.003)
    for k in range(7):
        bar(-0.62 + (k % 3) * 0.05, 0.45 - k * 0.045, (0.36, 0.22, 0.3, 0.42, 0.18, 0.34, 0.26)[k], 0.014, ("LedPink", "HoloLine", "CodeGreen")[k % 3])
    for k, h in enumerate((0.07, 0.12, 0.09, 0.17, 0.21, 0.26)):
        bar(0.42 + k * 0.075, 0.14 + h / 2, 0.05, h, ("HoloLine", "CodeGreen", "LedPink")[k % 3])
    bar(0.6, 0.465, 0.4, 0.012, "HoloLine")
    for i in range(3):                                                               # kure
        b.ring((0, 0.1, 0.3), 0.085, 0.0035, "HoloLine", 28, (90 if i else 0, 0, i * 60))
    b.ball((0, 0.1, 0.3), (0.07, 0.07, 0.07), "LedPink", 2)
    b.lathe([(0.05, 0), (0.045, 0.02), (0.02, 0.03)], "Steel", (0, 0.1, 0), 20)
    b.lathe([(0.018, 0.028), (0.075, 0.21)], "Holo", (0, 0.1, 0), 20)
    b.box((-0.03, -0.24, 0.008), (0.44, 0.15, 0.014), "TopWhite", 0.006, seg=3)
    for r in range(4):
        for c in range(12):
            b.box((-0.212 + c * 0.033, -0.187 - r * 0.035, 0.018), (0.026, 0.026, 0.005), "HoloLine" if (r + c) % 5 == 0 else "Holo", 0.001)
    mouse(b, 0.29, -0.24, "TopWhite", "HoloLine")
    return b.done()


def star_base(b, metal, wheel, r=0.29):
    for i in range(5):
        a = math.radians(90 + i * 72)
        cx, cy = math.cos(a), math.sin(a)
        b.tube([(0.02 * cx, 0.02 * cy, 0.125), (r * 0.55 * cx, r * 0.55 * cy, 0.112), (r * cx, r * cy, 0.082)], 0.026, metal, 8, 3, 0.016)
        b.lathe([(0.012, 0), (0.03, 0.004), (0.03, 0.022), (0.012, 0.026)], wheel, (r * cx - 0.013 * cy, r * cy + 0.013 * cx, 0.031), 14, (90, 0, 90 + i * 72 + 90))
        b.lathe([(0.012, 0), (0.03, 0.004), (0.03, 0.022), (0.012, 0.026)], wheel, (r * cx + 0.03 * cy * -1, r * cy + 0.03 * cx, 0.031), 14, (90, 0, 90 + i * 72 + 90))
    b.lathe([(0.045, 0.09), (0.045, 0.15), (0.034, 0.16), (0.034, 0.3), (0.022, 0.305), (0.022, 0.42)], metal, seg=16)


def cheap_chair():
    """Tek parca kirmizi plastik kabuk, ince metal ayak."""
    b = S("CheapChair")
    prof = [(0.235, 0.455), (0.215, 0.49), (0.12, 0.497), (0, 0.49), (-0.12, 0.492), (-0.19, 0.525), (-0.225, 0.61), (-0.245, 0.72), (-0.265, 0.83), (-0.285, 0.93), (-0.3, 0.97)]
    def f(u, v):
        k = v * (len(prof) - 1)
        i = min(int(k), len(prof) - 2)
        y, z = mix(prof[i][0], prof[i + 1][0], k - i), mix(prof[i][1], prof[i + 1][1], k - i)
        x = 2 * u - 1
        w = 0.235 * (1 - 0.1 * max(0, v - 0.55)) * (1 - 0.35 * max(0, (v - 0.86) / 0.14) ** 2) * (1 - 0.18 * max(0, (0.12 - v) / 0.12) ** 2)
        side = abs(x) ** 3
        return (x * w, y + side * 0.075 * min(1, max(0, (v - 0.4) * 3)), z + side * 0.05 * (1 - min(1, max(0, (v - 0.42) * 4))))
    b.sheet(f, "ShellRed", 14, 26, 0.018)
    b.box((0, -0.262, 0.86), (0.13, 0.016, 0.03), "ShellRedB", 0.007, (10, 0, 0), seg=3)  # tutma yeri
    b.pad((0, 0.02, 0.505), (0.36, 0.34, 0.03), "ShellRedB", 5)
    for s in (-1, 1):
        b.tube([(s * 0.235, 0.24, 0.012), (s * 0.19, 0.17, 0.42), (s * 0.17, 0.1, 0.468), (s * 0.17, -0.1, 0.468), (s * 0.19, -0.16, 0.42), (s * 0.24, -0.25, 0.012)], 0.012, "Chrome", 10, 5)
        for y in (0.24, -0.25):
            b.lathe([(0.018, 0), (0.018, 0.02), (0.013, 0.035)], "Black", (s * 0.236, y, 0), 10)
    for y in (0.1, -0.1):
        b.tube([(-0.17, y, 0.468), (0.17, y, 0.468)], 0.01, "Chrome", 8)
    b.tube([(-0.213, 0.2, 0.2), (0.213, 0.2, 0.2)], 0.007, "Chrome", 8)
    return b.done()


def chair():
    """Ofis sandalyesi: kumas minder, kavisli sirt, kolcak, tekerlek."""
    b = S("Chair")
    star_base(b, "GraphiteD", "Black")
    b.box((0, 0, 0.43), (0.26, 0.26, 0.035), "GraphiteD", 0.012)
    b.pad((0, 0.01, 0.478), (0.5, 0.48, 0.085), "Fabric", 4.5)
    b.pad((0, 0.01, 0.45), (0.48, 0.46, 0.05), "GraphiteD", 6)
    b.tube([(0, -0.1, 0.42), (0, -0.25, 0.44), (0, -0.3, 0.55), (0, -0.29, 0.72)], 0.022, "GraphiteD", 10, 5)
    b.pad((0, -0.27, 0.8), (0.46, 0.07, 0.48), "Fabric", 4.2, (7, 0, 0), bend=0.045)
    b.pad((0, -0.305, 0.8), (0.42, 0.045, 0.42), "GraphiteD", 5, (7, 0, 0), bend=0.045)
    b.pad((0, -0.232, 0.7), (0.36, 0.05, 0.16), "FabricD", 3.5, (7, 0, 0), bend=0.03)
    for s in (-1, 1):
        b.tube([(s * 0.13, 0.0, 0.43), (s * 0.27, 0.0, 0.44), (s * 0.29, 0.0, 0.52), (s * 0.29, -0.01, 0.675)], 0.014, "GraphiteD", 8, 4)
        b.pad((s * 0.29, 0.0, 0.69), (0.075, 0.27, 0.035), "Graphite", 4, cuts=4)
    b.tube([(0.12, 0.08, 0.425), (0.27, 0.1, 0.415)], 0.007, "Steel", 6)
    return b.done()


def ergo_chair():
    """File sirtli, bel destekli, baslikli."""
    b = S("ErgoChair")
    star_base(b, "Chrome", "Black", 0.31)
    b.box((0, 0, 0.43), (0.28, 0.3, 0.04), "Graphite", 0.014)
    b.pad((0, 0.02, 0.48), (0.52, 0.5, 0.075), "GraphiteD", 4.5)
    b.pad((0, 0.02, 0.5), (0.42, 0.4, 0.05), "Mesh", 4)
    back = lambda u, v, w=0.25: ((2 * u - 1) * w * (1 - 0.25 * (2 * v - 1) ** 4) * (0.86 + 0.14 * v), -0.255 - 0.09 * v + 0.05 * math.sin(v * math.pi) + 0.07 * (2 * u - 1) ** 2, 0.58 + 0.52 * v)
    b.sheet(back, "Mesh", 12, 14, 0.008)
    n = 14
    rim = [back(0, i / n) for i in range(n + 1)] + [back(i / 8, 1) for i in range(1, 8)] + [back(1, 1 - i / n) for i in range(n + 1)] + [back(1 - i / 8, 0) for i in range(1, 9)]
    b.tube(rim, 0.015, "Chrome", 8, 1)
    for k in range(1, 9):                                                            # file cizgileri
        b.tube([tuple(Vector(back(i / 8, k / 9.5)) + Vector((0, 0.006, 0))) for i in range(9)], 0.0035, "GraphiteD", 5, 1)
    b.pad((0, -0.25, 0.72), (0.4, 0.05, 0.13), "Mint", 3.2, (4, 0, 0), bend=0.06)
    b.tube([(0, -0.08, 0.42), (0, -0.28, 0.45), (0, -0.35, 0.62), (0, -0.375, 0.9), (0, -0.4, 1.16)], 0.024, "Chrome", 10, 5, 0.016)
    b.pad((0, -0.345, 1.23), (0.31, 0.07, 0.15), "Mesh", 3.6, (12, 0, 0), bend=0.04)
    b.pad((0, -0.372, 1.23), (0.29, 0.04, 0.13), "GraphiteD", 4, (12, 0, 0), bend=0.04)
    for s in (-1, 1):
        b.tube([(s * 0.12, -0.02, 0.43), (s * 0.29, -0.03, 0.45), (s * 0.31, -0.03, 0.56), (s * 0.31, -0.02, 0.68)], 0.019, "Chrome", 10, 4)
        b.pad((s * 0.31, 0.02, 0.695), (0.095, 0.27, 0.04), "GraphiteD", 3.6, cuts=4)
    b.tube([(0.12, 0.1, 0.425), (0.29, 0.13, 0.41)], 0.008, "Mint", 6)
    return b.done()


def exec_chair():
    """Yonetici koltugu: kapitone deri, kanatli bas, parlak ayak."""
    b = S("ExecChair")
    star_base(b, "Chrome", "Black", 0.32)
    b.box((0, 0, 0.42), (0.36, 0.36, 0.035), "Black", 0.012)
    b.pad((0, 0.02, 0.475), (0.58, 0.54, 0.12), "Leather", 4.5)
    for s in (-1, 1):
        b.pad((s * 0.125, 0.03, 0.515), (0.25, 0.44, 0.07), "LeatherB", 3.6)
    b.pad((0, -0.3, 0.87), (0.6, 0.12, 0.8), "Leather", 4.5, (7, 0, 0), bend=0.05)
    for k in range(3):
        for s in (-1, 1):
            b.pad((s * 0.118, -0.225 - k * 0.022, 0.63 + k * 0.165), (0.235, 0.075, 0.17), "LeatherB", 3.2, (7, 0, s * -8), cuts=4)
            b.ball((s * 0.12, -0.185 - k * 0.022, 0.715 + k * 0.165), (0.018, 0.014, 0.018), "Gold", 2)
    b.pad((0, -0.295, 1.17), (0.42, 0.11, 0.2), "LeatherB", 3.4, (7, 0, 0), bend=0.05)
    for s in (-1, 1):
        b.pad((s * 0.265, -0.255, 1.14), (0.09, 0.16, 0.26), "Leather", 3.4, (7, 0, s * 22), cuts=4)
        b.tube([(s * 0.3, 0.2, 0.44), (s * 0.335, 0.21, 0.6), (s * 0.33, 0.14, 0.685), (s * 0.325, -0.16, 0.69), (s * 0.3, -0.27, 0.62)], 0.018, "Chrome", 10, 5)
        b.pad((s * 0.33, 0.01, 0.712), (0.1, 0.36, 0.06), "Leather", 3.6, cuts=4)
    return b.done()


def old_desk():
    """Baslangic masasi: cam tahta ve dort ayak, yipranmis."""
    b = S("OldDesk")
    b.box((0, 0, 0.73), (1.4, 0.7, 0.04), "Pine", 0.01, seg=3)
    for k in range(3):
        b.box((0, -0.175 + k * 0.175, 0.7505), (1.38, 0.004, 0.002), "PineDark", 0)
    for x in (-1, 1):
        b.box((x * 0.62, 0, 0.665), (0.03, 0.56, 0.09), "PineDark", 0.004)
        for y in (-1, 1):
            b.box((x * 0.63, y * 0.29, 0.355), (0.07, 0.07, 0.71), "Pine", 0.012, taper=1.0, seg=3)
            b.box((x * 0.63, y * 0.29, 0.012), (0.075, 0.075, 0.024), "PineDark", 0.004)
    for y in (-1, 1):
        b.box((0, y * 0.29, 0.665), (1.2, 0.03, 0.09), "PineDark", 0.004)
    b.box((0, 0.29, 0.22), (1.2, 0.03, 0.06), "PineDark", 0.004)
    b.box((0.34, -0.3, 0.665), (0.42, 0.03, 0.1), "Pine", 0.006, seg=2)                 # cekmece
    b.ball((0.34, -0.325, 0.665), (0.03, 0.03, 0.03), "Black", 2)
    b.lathe([(0.045, 0), (0.05, 0.004), (0.046, 0.0045), (0.041, 0.004)], "PineDark", (0.56, -0.18, 0.75), 20)   # bardak izi
    b.box((-0.58, 0.24, 0.79), (0.16, 0.2, 0.05), "Clay", 0.006, (0, 0, 8))           # eski kitaplar
    b.box((-0.58, 0.24, 0.835), (0.15, 0.19, 0.036), "BookGreen", 0.006, (0, 0, -5))
    b.box((-0.56, 0.14, 0.79), (0.13, 0.004, 0.036), "White", 0, (0, 0, 8))
    return b.done()


def t_legs(b, m, x=0.58):
    for s in (-1, 1):
        b.box((s * x, 0.03, 0.03), (0.075, 0.66, 0.045), m, 0.016, seg=4)
        b.box((s * x, 0.03, 0.29), (0.1, 0.075, 0.5), m, 0.018, seg=4)
        b.box((s * x, 0.03, 0.6), (0.072, 0.052, 0.2), "Chrome", 0.01, seg=3)
        b.box((s * x, 0.03, 0.695), (0.06, 0.58, 0.03), m, 0.008, seg=2)
        for y in (-0.27, 0.33):
            b.lathe([(0.02, 0), (0.02, 0.012)], "Black", (s * x, y, 0), 12)


def desk():
    """Calisma masasi: koyu ust, beyaz T ayak, cekmeceli dolap (Software Inc.'in koyu masasi gibi)."""
    b = S("Desk")
    b.box((0, 0, 0.73), (1.42, 0.72, 0.04), "TopDark", 0.012, seg=3)
    b.box((0, 0, 0.707), (1.4, 0.7, 0.012), "LegWhite", 0.003)
    t_legs(b, "LegWhite")
    b.box((0, 0.22, 0.6), (1.06, 0.018, 0.17), "LegWhite", 0.006)
    b.box((0.3, 0.04, 0.32), (0.36, 0.5, 0.54), "LegWhite", 0.014, seg=3)
    for k, (z, h) in enumerate(((0.52, 0.12), (0.385, 0.12), (0.19, 0.24))):
        b.box((0.3, -0.216, z), (0.33, 0.016, h - 0.012), "TopWhite", 0.007, seg=2)
        b.tube([(0.24, -0.226, z + h * 0.2), (0.245, -0.244, z + h * 0.2), (0.355, -0.244, z + h * 0.2), (0.36, -0.226, z + h * 0.2)], 0.006, "Steel", 8, 2)
    b.lathe([(0.01, 0), (0.01, 0.006)], "Steel", (0.44, -0.222, 0.55), 12, (90, 0, 0))
    for x in (0.16, 0.44):
        for y in (-0.15, 0.22):
            b.lathe([(0.012, 0), (0.024, 0.003), (0.024, 0.017), (0.012, 0.02)], "Black", (x, y + 0.01, 0.024), 12, (90, 0, 0))
    b.lathe([(0.04, 0.75), (0.043, 0.754), (0.028, 0.755)], "Black", (0.45, 0.28, 0), 18)      # kablo deligi
    b.lathe([(0.04, 0.75), (0.044, 0.8), (0.04, 0.84), (0.036, 0.84), (0.034, 0.77)], "Magenta", (0.6, 0.2, 0), 16)
    for i, m in enumerate(("Gold", "Black", "Teal")):
        a = i * 2.1
        b.tube([(0.6, 0.2, 0.76), (0.6 + 0.035 * math.cos(a), 0.2 + 0.035 * math.sin(a), 0.91)], 0.005, m, 6)
    return b.done()


def modern_desk():
    """Beyaz, yuvarlak koseli ayarli masa; mor pano, kollu lamba, bonsai."""
    b = S("ModernDesk")
    b.box((0, 0, 0.73), (1.48, 0.76, 0.04), "TopWhite", 0.018, seg=4)
    b.box((0, -0.379, 0.722), (1.36, 0.006, 0.01), "LedPink", 0.002)
    b.box((0, 0.05, 0.695), (1.16, 0.1, 0.04), "Graphite", 0.01)
    t_legs(b, "Graphite", 0.6)
    b.box((0, 0.372, 0.86), (1.4, 0.03, 0.36), "Plum", 0.014, seg=4)                  # akustik pano
    for x in (-0.5, 0.5):
        b.box((x, 0.372, 0.7), (0.05, 0.05, 0.12), "Chrome", 0.008)
    for i, (x, z, m) in enumerate(((-0.25, 0.95, "Gold"), (-0.12, 0.98, "Teal"), (-0.18, 0.87, "Salmon"), (0.3, 0.96, "Gold"), (0.42, 0.9, "White"))):
        b.box((x, 0.353, z), (0.085, 0.006, 0.085), m, 0.001, (0, (i * 7) % 11 - 5, 0))
    b.box((0.36, 0.02, 0.6), (0.36, 0.46, 0.17), "TopWhite", 0.018, seg=4)
    b.box((0.36, -0.215, 0.6), (0.32, 0.012, 0.13), "ShelfFrame", 0.005)
    b.box((0.36, -0.223, 0.645), (0.14, 0.008, 0.012), "Graphite", 0.003)
    b.box((-0.5, -0.375, 0.7), (0.13, 0.03, 0.02), "Black", 0.005)
    b.lathe([(0.07, 0.75), (0.068, 0.765), (0.02, 0.775)], "GraphiteD", (0.64, 0.25, 0), 20)      # lamba
    b.tube([(0.64, 0.25, 0.77), (0.68, 0.29, 1.02)], 0.009, "Chrome", 8)
    b.ball((0.68, 0.29, 1.02), (0.034, 0.034, 0.034), "GraphiteD", 2)
    b.tube([(0.68, 0.29, 1.02), (0.55, 0.14, 1.2)], 0.009, "Chrome", 8)
    b.ball((0.55, 0.14, 1.2), (0.034, 0.034, 0.034), "GraphiteD", 2)
    b.lathe([(0.022, 0.06), (0.03, 0.045), (0.075, -0.03), (0.07, -0.032), (0.025, 0.03)], "GraphiteD", (0.52, 0.1, 1.17), 20, (28, -18, 0))
    b.ball((0.512, 0.093, 1.15), (0.05, 0.05, 0.05), "Shade", 2)
    b.box((-0.62, 0.22, 0.775), (0.19, 0.13, 0.05), "GraphiteD", 0.01, seg=3)          # bonsai
    b.box((-0.62, 0.22, 0.802), (0.165, 0.105, 0.012), "GreenDark", 0.004)
    b.tube([(-0.62, 0.22, 0.8), (-0.6, 0.22, 0.86), (-0.635, 0.21, 0.92), (-0.62, 0.22, 0.97)], 0.014, "Trunk", 8, 4, 0.007)
    for x, y, z, s in ((0, 0, 0.99, 0.2), (-0.075, 0.01, 0.95, 0.13), (0.08, -0.01, 0.96, 0.14)):
        b.pad((-0.62 + x, 0.22 + y, z), (s, s * 0.85, s * 0.45), "Green", 2.3, cuts=4)
    return b.done()


def floor_lamp():
    """Uc ayakli ahsap lamba, silindir abajur."""
    b = S("FloorLamp")
    for i in range(3):
        a = math.radians(30 + i * 120)
        b.tube([(0.24 * math.cos(a), 0.24 * math.sin(a), 0.0), (0.025 * math.cos(a), 0.025 * math.sin(a), 1.18)], 0.013, "ShelfWood", 10, r2=0.017)
        b.lathe([(0.018, 0), (0.016, 0.02)], "Gold", (0.24 * math.cos(a), 0.24 * math.sin(a), 0), 12)
    b.lathe([(0.05, 1.13), (0.055, 1.15), (0.055, 1.19), (0.02, 1.21), (0.015, 1.3)], "Gold", seg=20)
    b.lathe([(0.2, 1.27), (0.21, 1.275), (0.2, 1.62), (0.19, 1.625), (0.03, 1.6)], "Shade", seg=32)
    for z, r in ((1.275, 0.213), (1.615, 0.203)):
        b.lathe([(r, z - 0.008), (r + 0.004, z), (r, z + 0.008)], "Gold", seg=32)
    b.ball((0, 0, 1.635), (0.03, 0.03, 0.035), "Gold", 2)
    b.tube([(0.1, 0, 1.28), (0.1, 0, 1.1)], 0.003, "Black", 5)
    b.ball((0.1, 0, 1.095), (0.022, 0.022, 0.03), "Gold", 2)
    return b.done()


def snake_plant():
    """Pasa kilici: kivrimli, acik kenarli yapraklar, yuvarlak saksi."""
    b = S("SnakePlant")
    b.lathe([(0.1, 0), (0.15, 0.02), (0.2, 0.11), (0.21, 0.2), (0.185, 0.3), (0.16, 0.335), (0.145, 0.335), (0.15, 0.3), (0, 0.3)], "Pot", seg=32)
    b.lathe([(0.15, 0.3), (0.1, 0.318), (0, 0.322)], "Soil", seg=20)
    b.lathe([(0.203, 0.14), (0.212, 0.15), (0.2125, 0.17), (0.204, 0.18)], "Gold", seg=32)
    r = random.Random(4)
    for i in range(13):
        a = i * 2.4
        d = 0.03 + 0.075 * (i / 13)
        h, lean, tw, w = r.uniform(0.5, 0.92) * (1.1 - i * 0.02), r.uniform(0.06, 0.2), r.uniform(-0.7, 0.7), r.uniform(0.06, 0.08)
        def f(u, v, k=1.0, a=a, d=d, h=h, lean=lean, tw=tw, w=w):
            ww = w * k * (0.75 + 0.6 * v - 1.35 * max(0, v - 0.45) ** 1.4 / 0.433) if v < 1 else 0.001
            t = a + math.pi / 2 + tw * v
            x = 2 * u - 1
            o = d + lean * v * v
            return (o * math.cos(a) + x * max(ww, 0.001) * math.cos(t), o * math.sin(a) + x * max(ww, 0.001) * math.sin(t), 0.3 + h * v)
        b.sheet(lambda u, v: f(u, v), "SnakeL", 2, 9, 0.007)
        b.sheet(lambda u, v: f(u, v * 0.96, 0.74), "Snake" if i % 3 else "SnakeD", 2, 9, 0.013)
    return b.done()


def couch():
    """Uc kisilik kanepe: sisik minderler, yuvarlak kollar, biye, kirlent."""
    b = S("Couch")
    b.box((0, 0, 0.21), (1.9, 0.82, 0.18), "SofaYD", 0.035, seg=4)
    for s in (-1, 1):
        b.pad((s * 0.9, -0.01, 0.4), (0.2, 0.86, 0.5), "SofaY", 4.5)
        for y in (-0.3, 0.3):
            b.lathe([(0.018, 0), (0.028, 0.13)], "ShelfWood", (s * 0.82, y, 0), 12)
    b.pad((0, 0.35, 0.55), (1.72, 0.2, 0.6), "SofaY", 6)
    for i in range(3):
        x = (i - 1) * 0.545
        b.pad((x, -0.07, 0.375), (0.54, 0.66, 0.2), "SofaY", 4.2)
        b.pad((x, 0.22, 0.62), (0.53, 0.2, 0.44), "SofaY", 3.6, (-10, 0, 0))
        b.box((x, -0.395, 0.375), (0.46, 0.006, 0.01), "SofaYD", 0.002)
    b.pad((-0.62, 0.05, 0.62), (0.4, 0.15, 0.38), "Plum", 2.9, (-20, 12, 14))
    b.pad((0.6, 0.05, 0.6), (0.36, 0.14, 0.34), "Teal", 2.9, (-20, -14, -12))
    b.pad((0.38, 0.03, 0.57), (0.32, 0.13, 0.3), "Salmon", 2.9, (-24, 8, 4))
    b.sheet(lambda u, v: (-0.9 + 0.13 * math.sin((u - 0.5) * 3), -0.36 + 0.42 * v, 0.665 - 0.3 * (2 * abs(u - 0.5)) ** 3), "Teal", 10, 6, 0.012)   # battaniye
    return b.done()


def bookshelf():
    """Acik cerceve, kademeli koyu raflar, farkli boy kitap, kupa, saksi, konsol."""
    b = S("Bookshelf")
    W, H, D = 0.94, 1.72, 0.38
    for s in (-1, 1):
        b.box((s * (W / 2 - 0.0275), 0, H / 2), (0.055, D, H), "ShelfFrame", 0.012, seg=3)
    b.box((0, 0, 0.045), (W, D - 0.02, 0.09), "ShelfFrame", 0.01)
    b.box((0, 0, H - 0.03), (W + 0.02, D + 0.02, 0.06), "ShelfFrame", 0.014, seg=3)
    b.box((0, D / 2 - 0.015, H / 2), (W - 0.06, 0.015, H - 0.06), "ShelfWood", 0)
    levels = (0.09, 0.5, 0.88, 1.27)
    for z in levels[1:]:
        b.box((0, 0.01, z - 0.015), (W - 0.1, D - 0.05, 0.03), "ShelfWood", 0.004)
    for x, z in ((-0.12, 0.09), (0.17, 0.5), (-0.2, 0.88), (0.2, 1.27)):
        i = levels.index(z)
        h = (levels[i + 1] if i < 3 else H - 0.06) - z - 0.03
        b.box((x, 0.01, z + h / 2), (0.028, D - 0.05, h), "ShelfWood", 0.003)
    rnd = random.Random(12)
    cols = ("Magenta", "Teal", "Gold", "BookBlue", "Red", "Salmon", "BookGreen", "Plum", "White", "Clay")

    def books(x0, x1, z, hmax):
        x = x0
        while x < x1 - 0.035:
            w, h, dp = rnd.uniform(0.026, 0.05), hmax * rnd.uniform(0.68, 1), rnd.uniform(0.19, 0.25)
            last = x + w * 2.4 > x1
            m = rnd.choice(cols)
            c = (x + w / 2 + (0.022 if last else 0), -0.17 + dp / 2, z + h / 2)
            rot = (0, 13 if last else 0, 0)
            b.box(c, (w, dp, h), m, 0.007, rot, seg=2)
            if not last:
                for q in (0.78, 0.7):
                    b.box((c[0], c[1] - dp / 2 - 0.0005, z + h * q), (w * 0.86, 0.004, 0.008), "Gold" if m != "Gold" else "White", 0)
            x += w + 0.002
    books(-0.4, -0.16, 0.09, 0.3)
    books(-0.4, 0.13, 0.5, 0.29)
    books(-0.16, 0.22, 0.88, 0.3)
    books(0.24, 0.4, 1.27, 0.29)
    b.box((0.16, -0.01, 0.2), (0.42, 0.28, 0.22), "PineDark", 0.02, seg=3)             # kutu
    b.box((0.16, -0.01, 0.315), (0.44, 0.3, 0.04), "Pine", 0.012, seg=3)
    b.box((0.16, -0.155, 0.22), (0.12, 0.008, 0.06), "White", 0.003)
    b.lathe([(0.05, 0), (0.05, 0.03), (0.016, 0.04), (0.014, 0.08), (0.03, 0.1), (0.06, 0.15), (0.066, 0.2), (0.058, 0.2), (0.05, 0.15)], "Gold", (0.3, -0.03, 0.5), 22)
    for s in (-1, 1):
        b.tube([(0.3 + s * 0.058, -0.03, 0.69), (0.3 + s * 0.1, -0.03, 0.68), (0.3 + s * 0.09, -0.03, 0.63), (0.3 + s * 0.04, -0.03, 0.62)], 0.007, "Gold", 6, 4)
    b.pad((-0.31, -0.03, 0.965), (0.19, 0.19, 0.17), "Teal", 2.2)                      # vazo
    b.lathe([(0.035, 1.03), (0.03, 1.07), (0.045, 1.09), (0.035, 1.09)], "Teal", (-0.31, -0.03, 0), 18)
    b.box((-0.16, -0.03, 1.3), (0.34, 0.2, 0.06), "GraphiteD", 0.016, seg=3)           # konsol
    b.box((-0.16, -0.132, 1.3), (0.26, 0.004, 0.006), "LedPink", 0)
    b.pad((-0.1, -0.06, 1.355), (0.15, 0.09, 0.045), "Magenta", 2.6)
    for s in (-1, 1):
        b.pad((-0.1 + s * 0.062, -0.09, 1.348), (0.045, 0.09, 0.04), "Magenta", 2.4, cuts=3)
    b.lathe([(0.05, 0), (0.075, 0.12), (0.066, 0.125), (0.06, 0.1), (0, 0.1)], "Clay", (-0.28, 0, H), 18)
    for i in range(14):
        a = i * 2.4
        L, up = 0.15 + 0.05 * (i % 3), 0.2 - 0.012 * i
        b.sheet(lambda u, v: (-0.28 + (L * v) * math.cos(a) - (u - 0.5) * 0.055 * math.sin(v * 2.9 + 0.2) * math.sin(a), (L * v) * math.sin(a) * 0.85 + (u - 0.5) * 0.055 * math.sin(v * 2.9 + 0.2) * math.cos(a),
                              H + 0.1 + up * math.sin(v * 2.2)), ("Green", "GreenDark")[i % 2], 2, 6, 0.005)
    b.box((0.25, 0, H + 0.05), (0.26, 0.24, 0.09), "Magenta", 0.008, (0, 0, 9), seg=2)
    b.box((0.25, 0, H + 0.115), (0.22, 0.2, 0.04), "TopWhite", 0.008, (0, 0, -6), seg=2)
    return b.done()


def water_cooler():
    b = S("WaterCooler")
    b.box((0, 0, 0.48), (0.32, 0.32, 0.94), "TopWhite", 0.03, seg=4)
    b.box((0, -0.158, 0.72), (0.25, 0.016, 0.3), "Graphite", 0.012, seg=3)
    b.box((0, -0.16, 0.3), (0.25, 0.012, 0.42), "ShelfFrame", 0.012, seg=3)
    b.box((0.09, -0.168, 0.36), (0.016, 0.012, 0.12), "Steel", 0.004)
    b.box((0, -0.195, 0.585), (0.2, 0.09, 0.025), "Steel", 0.008, seg=2)
    for s, m in ((-1, "Can2"), (1, "Can1")):
        b.tube([(s * 0.055, -0.16, 0.8), (s * 0.055, -0.2, 0.8), (s * 0.055, -0.21, 0.765)], 0.011, "Chrome", 8, 3)
        b.box((s * 0.055, -0.2, 0.822), (0.035, 0.05, 0.016), m, 0.005)
    b.lathe([(0.1, 0.95), (0.1, 0.975), (0.06, 0.98)], "Steel", seg=24)
    b.lathe([(0.045, 0.96), (0.055, 1.0), (0.13, 1.05), (0.14, 1.1), (0.133, 1.13), (0.14, 1.16), (0.14, 1.24), (0.133, 1.27), (0.14, 1.3), (0.135, 1.36), (0.1, 1.385), (0, 1.39)], "Water", seg=28)
    b.lathe([(0.042, 0), (0.05, 0.34), (0.044, 0.345)], "White", (0.195, -0.06, 0.5), 16)     # bardaklik
    for x in (-1, 1):
        for y in (-1, 1):
            b.lathe([(0.02, 0), (0.02, 0.02)], "Black", (x * 0.12, y * 0.12, 0), 10)
    return b.done()


def server_rack():
    """Sunucu dolabi: iki kolon isikli kart, delikli yan kapak, kablolar."""
    b = S("ServerRack")
    W, D, H = 0.9, 0.86, 1.85
    b.box((0, 0.02, H / 2 + 0.02), (W, D, H), "Graphite", 0.022, seg=3)
    b.box((0, 0.02, 0.03), (W - 0.06, D - 0.06, 0.06), "Black", 0.004)
    b.box((0, -D / 2 + 0.022, H / 2 + 0.03), (W - 0.07, 0.02, H - 0.13), "GraphiteD", 0.004)
    for s in (-1, 1):
        cx = s * 0.205
        for i in range(13):
            z = 0.19 + i * 0.128
            b.box((cx, -D / 2 + 0.004, z), (0.37, 0.028, 0.104), "BookBlue" if (i * 3 + s) % 5 else "Graphite", 0.008, seg=2)
            b.box((cx - 0.02, -D / 2 - 0.0115, z - 0.026), (0.27, 0.004, 0.008), "RackBlue", 0)
            for k in range(6):
                b.box((cx - 0.13 + k * 0.03, -D / 2 - 0.0115, z + 0.016), (0.016, 0.004, 0.044), "GraphiteD", 0)
            for k in range(3):
                b.box((cx + 0.09 + k * 0.024, -D / 2 - 0.0125, z + 0.024), (0.011, 0.005, 0.011), ("CodeGreen", "LedPink", "Gold", "CodeGreen")[(i * 7 + k * 3 + s) % 4], 0)
            b.tube([(cx + 0.166, -D / 2 - 0.008, z + 0.03), (cx + 0.166, -D / 2 - 0.028, z + 0.025), (cx + 0.166, -D / 2 - 0.028, z - 0.025), (cx + 0.166, -D / 2 - 0.008, z - 0.03)], 0.005, "Chrome", 6, 2)
    b.box((0, -D / 2 - 0.006, H / 2 + 0.03), (0.022, 0.03, H - 0.13), "Steel", 0.006)
    for s in (-1, 1):
        for r in range(9):
            for c in range(6):
                for z0 in (0.55, 1.25):
                    b.box((s * (W / 2 + 0.001), -0.13 + c * 0.055 + (r % 2) * 0.0275, z0 - 0.2 + r * 0.05), (0.004, 0.034, 0.03), "Black", 0)
    b.box((0, 0.02, H + 0.035), (0.6, 0.5, 0.035), "GraphiteD", 0.01)
    for x in (-0.15, 0.15):
        b.ring((x, 0.02, H + 0.056), 0.11, 0.008, "Steel", 24)
        for k in range(4):
            b.box((x, 0.02, H + 0.056), (0.2, 0.03, 0.006), "Steel", 0.002, (0, 0, k * 45))
    for i, m in enumerate(("Can1", "Can3", "RackBlue")):
        b.tube([(-0.36 + i * 0.03, 0.3, H + 0.03), (-0.36 + i * 0.03, 0.34, H + 0.1), (-0.32 + i * 0.03, 0.42, H + 0.06), (-0.3 + i * 0.03, 0.46, 0.9), (-0.3 + i * 0.03, 0.47, 0.1)], 0.01, m, 6, 5)
    return b.done()


def vending():
    """Otomat: camli dolap, sira sira kutu ve paket, tus takimi."""
    b = S("VendingMachine")
    W, D, H = 0.94, 0.78, 1.82
    b.box((0, 0.03, H / 2 + 0.02), (W, D, H), "GraphiteD", 0.03, seg=4)
    b.box((0, -0.345, H / 2 + 0.02), (W - 0.03, 0.04, H - 0.04), "Can1", 0.02, seg=3)
    b.box((-0.11, -0.362, 1.05), (0.64, 0.02, 1.2), "GlowW", 0.006)
    b.box((-0.11, -0.366, 1.05), (0.6, 0.02, 1.16), "Graphite", 0.004)
    r = random.Random(3)
    for row in range(5):
        z = 0.52 + row * 0.225
        b.box((-0.11, -0.385, z - 0.012), (0.6, 0.045, 0.016), "Chrome", 0.004)
        for c in range(6):
            x, m = -0.36 + c * 0.1, ("Can1", "Can2", "Can3", "Mint", "Magenta", "White")[(row * 2 + c // 2) % 6]
            if row < 3:
                b.lathe([(0.024, 0), (0.031, 0.008), (0.031, 0.105), (0.024, 0.118), (0, 0.116)], m, (x, -0.392, z), 14)
                b.lathe([(0.0316, 0.045), (0.0316, 0.07)], "White", (x, -0.392, z), 14)
            else:
                b.pad((x, -0.392, z + 0.066), (0.078, 0.04, 0.13), m, 3.2, cuts=3)
                b.box((x, -0.413, z + 0.066), (0.045, 0.004, 0.036), "White", 0.001)
            b.box((x, -0.408, z - 0.013), (0.04, 0.004, 0.012), "Black", 0)
    b.box((0, -0.36, 1.735), (0.86, 0.03, 0.13), "GlowW", 0.012, seg=2)
    b.text("SNACK", (0, -0.378, 1.735), 0.11, "Can1", 0.012)
    b.box((0.335, -0.368, 1.12), (0.17, 0.018, 0.42), "GraphiteD", 0.01, seg=2)
    b.box((0.335, -0.38, 1.27), (0.12, 0.006, 0.05), "CodeGreen", 0.002)
    for i in range(12):
        b.box((0.297 + (i % 3) * 0.038, -0.38, 1.18 - (i // 3) * 0.04), (0.028, 0.01, 0.028), "Chrome", 0.004)
    b.box((0.335, -0.38, 0.97), (0.09, 0.008, 0.016), "Gold", 0.002)
    b.box((-0.11, -0.368, 0.27), (0.6, 0.018, 0.2), "Black", 0.012, seg=2)
    b.box((-0.11, -0.38, 0.29), (0.52, 0.012, 0.13), "Graphite", 0.01, (6, 0, 0), seg=2)
    for x in (-0.38, 0.38):
        for y in (-0.25, 0.32):
            b.lathe([(0.03, 0), (0.03, 0.03)], "Black", (x, y, 0), 12)
    return b.done()


def arcade():
    """Atari makinesi: kesik yan profil, isikli tabela, kol ve tuslar."""
    b = S("Arcade")
    side = [(-0.32, 0.0), (0.36, 0.0), (0.36, 1.78), (-0.3, 1.78), (-0.34, 1.56), (-0.18, 1.5), (-0.06, 1.12), (-0.38, 0.96), (-0.38, 0.86), (-0.32, 0.8)]
    for s in (-1, 1):
        for (w, g, m) in ((0.04, 1.0, "ArcP"), (0.046, 0.0, "LedPink")):
            t = bmesh.new()
            if g:
                a = [t.verts.new((s * 0.37 - w / 2, y, z)) for y, z in side]
                c = [t.verts.new((s * 0.37 + w / 2, y, z)) for y, z in side]
                t.faces.new(a)
                t.faces.new(c[::-1])
                for i in range(len(a)):
                    t.faces.new((a[i], a[(i + 1) % len(a)], c[(i + 1) % len(a)], c[i]))
                bmesh.ops.triangulate(t, faces=[f for f in t.faces if len(f.verts) > 4])
                b._bm(t, m)
            else:
                t.free()
        b.tube([(s * 0.37, y - 0.004, z) for y, z in side[3:]], 0.011, "Gold", 6, 1)
        b.box((s * 0.393, 0.08, 0.55), (0.006, 0.4, 0.09), "LedPink", 0.002, (28, 0, 0))
        b.box((s * 0.393, 0.08, 0.72), (0.006, 0.4, 0.05), "Teal", 0.002, (28, 0, 0))
        b.ring((s * 0.394, 0.12, 1.3), 0.12, 0.012, "Gold", 3, (90, 0, 90))
    b.box((0, 0.04, 0.42), (0.71, 0.62, 0.8), "GraphiteD", 0.01)
    b.box((0, 0.2, 1.2), (0.71, 0.3, 1.1), "GraphiteD", 0.01)
    b.box((0, -0.06, 1.66), (0.7, 0.46, 0.22), "GraphiteD", 0.01)
    b.box((0, -0.305, 1.665), (0.66, 0.02, 0.17), "GlowW", 0.006, (10, 0, 0))
    b.text("START", (0, -0.325, 1.668), 0.15, "Magenta", 0.014)
    b.box((0, -0.07, 1.3), (0.66, 0.05, 0.46), "Black", 0.01, (-18, 0, 0))
    b.pad((0, -0.092, 1.305), (0.54, 0.05, 0.38), "ScreenBlue", 7, (-18, 0, 0))
    grid = ("..X.....X..", "...X...X...", "..XXXXXXX..", ".XX.XXX.XX.", "XXXXXXXXXXX", "X.XXXXXXX.X", "X.X.....X.X", "...XX.XX...")
    for r, line in enumerate(grid):
        for c, ch in enumerate(line):
            if ch == "X":
                z = 1.42 - r * 0.028
                b.box(((c - 5) * 0.028, -0.122 + (z - 1.305) * 0.325, z), (0.026, 0.006, 0.026), "CodeGreen", 0, (-18, 0, 0))
    b.box((0.0, -0.165, 1.16), (0.05, 0.006, 0.018), "LedPink", 0, (-18, 0, 0))
    b.box((0, -0.2, 0.985), (0.7, 0.33, 0.05), "ArcP", 0.012, (26, 0, 0), seg=3)
    b.box((0, -0.36, 0.88), (0.7, 0.04, 0.13), "ArcP", 0.012, seg=3)
    b.tube([(-0.2, -0.22, 1.0), (-0.2, -0.24, 1.09)], 0.009, "Chrome", 8)
    b.ball((-0.2, -0.243, 1.105), (0.052, 0.052, 0.052), "Can1", 2)
    b.lathe([(0.035, 0), (0.03, 0.01)], "Black", (-0.2, -0.22, 1.0), 16, (26, 0, 0))
    for i in range(6):
        x, y = 0.02 + (i % 3) * 0.085, -0.17 - (i // 3) * 0.08
        b.lathe([(0.028, 0), (0.028, 0.012), (0.02, 0.018), (0.02, 0.026), (0.012, 0.03)], ("Can3", "Can2", "Mint", "Can1", "Magenta", "White")[i], (x, y, 1.027 + (y + 0.2) * 0.49), 16, (26, 0, 0))
    b.box((0, -0.28, 0.45), (0.42, 0.02, 0.46), "Graphite", 0.01, seg=2)
    for s in (-1, 1):
        b.box((s * 0.09, -0.292, 0.54), (0.1, 0.012, 0.13), "Black", 0.006)
        b.box((s * 0.09, -0.3, 0.56), (0.012, 0.006, 0.045), "LedPink", 0.002)
    return b.done()


BUILD.update({"OldPC": old_pc, "NinetiesPC": nineties_pc, "Laptop": laptop, "PC": pc, "HoloPC": holo_pc,
              "CheapChair": cheap_chair, "Chair": chair, "ErgoChair": ergo_chair, "ExecChair": exec_chair,
              "OldDesk": old_desk, "Desk": desk, "ModernDesk": modern_desk,
              "FloorLamp": floor_lamp, "SnakePlant": snake_plant, "Couch": couch, "Bookshelf": bookshelf,
              "WaterCooler": water_cooler, "ServerRack": server_rack, "VendingMachine": vending, "Arcade": arcade})
SHOP = ["OldPC", "NinetiesPC", "Laptop", "PC", "HoloPC", "CheapChair", "Chair", "ErgoChair", "ExecChair", "OldDesk", "Desk", "ModernDesk",
        "FloorLamp", "SnakePlant", "Couch", "Bookshelf", "WaterCooler", "ServerRack", "VendingMachine", "Arcade"]
