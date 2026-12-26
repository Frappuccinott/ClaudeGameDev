# StartGate ofisi: butun modelleri uretir, odaya yerlestirir.
# Eksen: Blender (x, y, z) = Unity (x, z, y). Calisan +Y'ye (arka duvara) bakar.
import bpy, bmesh, math, os, random
from mathutils import Matrix, Vector, Euler

SCENE = "StartGate"
ROOT = globals().get("SG_ROOT") or os.path.dirname(os.path.abspath(__file__))
LOGO = os.path.join(ROOT, "startgate-logo.svg")


def lin(c):
    return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4


MATS = {
    # ad: (hex, roughness, emission, alpha)
    "WallYellow": ("E3AE3A", 0.9, 0, 1), "WallWhite": ("D8D3CB", 0.9, 0, 1),
    "Black": ("1B1A20", 0.7, 0, 1), "DarkGrey": ("3A3842", 0.8, 0, 1),
    "Grey": ("7C7A85", 0.8, 0, 1), "LightGrey": ("B9B7BD", 0.7, 0, 1),
    "White": ("ECEAE6", 0.7, 0, 1), "Curtain": ("66636E", 1, 0, 1),
    "WoodA": ("B98350", 0.8, 0, 1), "WoodB": ("AE7947", 0.8, 0, 1),
    "WoodC": ("C38D59", 0.8, 0, 1), "DeskTop": ("D9A46A", 0.7, 0, 1),
    "Glass": ("9CC3CF", 0.2, 0, 0.28),
    "LedPink": ("FF3FC8", 0.5, 3, 1), "LedWhite": ("FFF4DC", 0.5, 3, 1),
    "ScreenBlue": ("4FA8E8", 0.5, 1.2, 1), "ScreenDark": ("26304A", 0.5, 0.3, 1),
    "CodeGreen": ("6FE08A", 0.5, 1.5, 1), "Purple": ("6A3A8C", 0.9, 0, 1),
    "Magenta": ("B02A7A", 0.9, 0, 1), "Red": ("C4364A", 0.8, 0, 1),
    "Green": ("4E8A46", 0.9, 0, 1), "GreenDark": ("3B6E3A", 0.9, 0, 1),
    "Pot": ("E8E3DA", 0.8, 0, 1), "Coffee": ("4A2C1C", 0.8, 0, 1),
    "Skin": ("E0A583", 0.9, 0, 1), "Hair": ("3A2620", 1, 0, 1),
    "Pants": ("2F3850", 0.9, 0, 1), "Shoes": ("201E24", 0.9, 0, 1),
    "Teal": ("1C7F95", 1, 0, 1), "Salmon": ("D98A76", 0.95, 0, 1), "SalmonDark": ("B96C5B", 0.95, 0, 1),
    "Mesh": ("4A4A55", 0.9, 0, 1), "Carpet": ("8A5F63", 1, 0, 1), "CarpetB": ("7C5459", 1, 0, 1),
    "MossA": ("5E8C2E", 1, 0, 1), "MossB": ("76A53A", 1, 0, 1), "MossC": ("47712A", 1, 0, 1),
    "LogoWhite": ("FFFFFF", 0.5, 1.1, 1), "Plum": ("7B2A82", 0.9, 0, 1), "Tribune": ("E0AE6C", 0.7, 0, 1),
    "TribuneDark": ("C28E50", 0.8, 0, 1), "BoothWall": ("8FB9C9", 0.9, 0.25, 1), "Gold": ("E8B62C", 0.6, 0, 1),
    "Lips": ("B9705C", 0.9, 0, 1), "HairB": ("7A4526", 1, 0, 1), "Sole": ("E8E6E2", 0.9, 0, 1),
    "Shirt": ("3F7FD0", 0.9, 0, 1),
    "ShirtFounder": ("F2C230", 0.9, 0, 1), "ShirtDesigner": ("E667A8", 0.9, 0, 1),
}


def mat(name):
    full = "Shirt" if name == "Shirt" else "SG_" + name    # kod "Shirt" adini ariyor
    m = bpy.data.materials.get(full) or bpy.data.materials.new(full)
    hx, rough, em, alpha = MATS[name]
    col = [lin(int(hx[i:i + 2], 16) / 255) for i in (0, 2, 4)]
    m.use_nodes = True
    b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    b.inputs["Base Color"].default_value = (*col, 1)
    b.inputs["Roughness"].default_value = rough
    b.inputs["Alpha"].default_value = alpha
    b.inputs["Emission Color"].default_value = (*col, 1)
    b.inputs["Emission Strength"].default_value = em
    m.diffuse_color = (*col, alpha)
    return m


class B:
    """Ilkel sekilleri tek mesh'te toplar."""

    def __init__(self, name):
        self.name, self.bm, self.slots = name, bmesh.new(), []

    def _add(self, tmp, m, mx):
        if m not in self.slots:
            self.slots.append(m)
        tmp.transform(mx)
        for f in tmp.faces:
            f.material_index = self.slots.index(m)
            f.smooth = False
        me = bpy.data.meshes.new("_tmp")
        tmp.to_mesh(me)
        tmp.free()
        self.bm.from_mesh(me)
        bpy.data.meshes.remove(me)

    def box(self, c, s, m, bev=0.012, rot=(0, 0, 0), taper=1.0):
        t = bmesh.new()
        bmesh.ops.create_cube(t, size=1)
        for v in t.verts:
            k = taper if v.co.z > 0 else 1
            v.co = Vector((v.co.x * s[0] * k, v.co.y * s[1] * k, v.co.z * s[2]))
        if bev:
            bmesh.ops.bevel(t, geom=t.edges[:], offset=min(bev, min(s) * 0.4), segments=1, affect="EDGES")
        self._add(t, m, Matrix.Translation(c) @ Euler([math.radians(a) for a in rot]).to_matrix().to_4x4())
        return self

    def limb(self, a, b, r1, r2, m, seg=8):
        a, b = Vector(a), Vector(b)
        d = b - a
        t = bmesh.new()
        bmesh.ops.create_cone(t, cap_ends=True, segments=seg, radius1=r1, radius2=r2, depth=d.length)
        self._add(t, m, Matrix.Translation((a + b) / 2) @ d.to_track_quat("Z", "Y").to_matrix().to_4x4())
        return self

    def ball(self, c, s, m, sub=1):
        t = bmesh.new()
        bmesh.ops.create_icosphere(t, subdivisions=sub, radius=0.5)
        self._add(t, m, Matrix.Translation(c) @ Matrix.Diagonal((*s, 1)))
        return self

    def text(self, txt, c, size, m, depth=0.03):
        cu = bpy.data.curves.new("_t", "FONT")
        cu.body, cu.size, cu.extrude = txt, size, depth / 2
        cu.align_x, cu.align_y, cu.resolution_u = "CENTER", "CENTER", 2
        ob = bpy.data.objects.new("_t", cu)
        bpy.data.scenes[SCENE].collection.objects.link(ob)
        dg = bpy.context.evaluated_depsgraph_get()
        me = bpy.data.meshes.new_from_object(ob.evaluated_get(dg))
        t = bmesh.new()
        t.from_mesh(me)
        bpy.data.objects.remove(ob)
        bpy.data.curves.remove(cu)
        bpy.data.meshes.remove(me)
        self._add(t, m, Matrix.Translation(c) @ Matrix.Rotation(math.radians(90), 4, "X"))
        return self

    def ring(self, c, r, t, m, seg=20, rot=(0, 0, 0), flat=1.0):
        """Kare kesitli halka; seg=3 ucgen, seg=4 kare verir."""
        b = bmesh.new()
        rows = []
        for i in range(seg):
            a = math.radians(90) + 2 * math.pi * i / seg + (math.pi / 4 if seg == 4 else 0)
            rows.append([b.verts.new(((r + dr) * math.cos(a), (r + dr) * math.sin(a), dz * flat))
                         for dr, dz in ((-t, -t), (t, -t), (t, t), (-t, t))])
        for i in range(seg):
            p, q = rows[i], rows[(i + 1) % seg]
            for k in range(4):
                b.faces.new((p[k], q[k], q[(k + 1) % 4], p[(k + 1) % 4]))
        bmesh.ops.recalc_face_normals(b, faces=b.faces[:])
        self._add(b, m, Matrix.Translation(c) @ Euler([math.radians(a) for a in rot]).to_matrix().to_4x4())
        return self

    def leaf(self, a, b, w, m):
        a, b = Vector(a), Vector(b)
        side = (b - a).cross(Vector((0, 0, 1)))
        side = (side.normalized() if side.length > 1e-4 else Vector((1, 0, 0))) * w
        mid = a.lerp(b, 0.5) + Vector((0, 0, w * 0.6))
        t = bmesh.new()
        v = [t.verts.new(p) for p in (a, mid + side, b, mid - side)]
        lo = [t.verts.new(p - Vector((0, 0, 0.012))) for p in (a, mid + side, b, mid - side)]
        t.faces.new(v)
        t.faces.new(lo[::-1])
        for i in range(4):
            j = (i + 1) % 4
            t.faces.new((v[j], v[i], lo[i], lo[j]))
        bmesh.ops.recalc_face_normals(t, faces=t.faces[:])
        self._add(t, m, Matrix())
        return self

    def logo(self, c, width, depth, m, accent=None):
        """Resmi StartGate logosunun harfleri (SVG'deki ilk yol slogan, atlanir)."""
        sc = bpy.data.scenes[SCENE]
        before = set(bpy.data.objects)
        colls = set(bpy.data.collections)
        bpy.ops.import_curve.svg(filepath=LOGO)
        obs = sorted((o for o in bpy.data.objects if o not in before), key=lambda o: o.name)
        dg = bpy.context.evaluated_depsgraph_get()
        parts = []
        for o in obs:
            o.data.resolution_u = 3
        bpy.context.view_layer.update()
        dg = bpy.context.evaluated_depsgraph_get()
        for o in obs:
            if len(o.data.splines) > 12:
                continue
            me = bpy.data.meshes.new_from_object(o.evaluated_get(dg))
            me.transform(o.matrix_world)
            parts.append(me)
        xs = [v.co.x for p in parts for v in p.vertices]
        ys = [v.co.y for p in parts for v in p.vertices]
        k = width / (max(xs) - min(xs))
        cx, cy = (max(xs) + min(xs)) / 2, (max(ys) + min(ys)) / 2
        for p in parts:
            t = bmesh.new()
            t.from_mesh(p)
            for v in t.verts:
                v.co = Vector(((v.co.x - cx) * k, (v.co.y - cy) * k, 0))
            bmesh.ops.remove_doubles(t, verts=t.verts[:], dist=0.0005)
            r = bmesh.ops.extrude_face_region(t, geom=t.faces[:])
            for v in [g for g in r["geom"] if isinstance(g, bmesh.types.BMVert)]:
                v.co.z += depth
            bmesh.ops.recalc_face_normals(t, faces=t.faces[:])
            small = max(v.co.x for v in p.vertices) - min(v.co.x for v in p.vertices) < (max(xs) - min(xs)) * 0.05
            self._add(t, accent if accent and small else m, Matrix.Translation(c) @ Matrix.Rotation(math.radians(90), 4, "X"))
            bpy.data.meshes.remove(p)
        for o in obs:
            bpy.data.objects.remove(o)
        for co in [x for x in bpy.data.collections if x not in colls]:
            bpy.data.collections.remove(co)
        return self

    def done(self):
        old = bpy.data.meshes.get(self.name)
        if old:
            old.name = self.name + "_old"
        me = bpy.data.meshes.new(self.name)
        self.bm.to_mesh(me)
        self.bm.free()
        for s in self.slots:
            me.materials.append(mat(s))
        return me


def room():
    b = B("Room")
    b.box((0, 0, -0.12), (8.4, 8.4, 0.2), "Black", 0)
    n = 0
    for i in range(16):                                   # ahsap zemin
        x, y, k = -3.75 + i * 0.5, -4.0, i
        first = 1.0 + (i % 3) * 0.5
        while y < 3.999:
            L = min(first if y == -4.0 else 2.0, 4.0 - y)
            b.box((x, y + L / 2, -0.01), (0.49, L - 0.01, 0.02), ("WoodA", "WoodB", "WoodC")[(k * 2 + n) % 3], 0)
            y += L
            n += 1
    # arka duvar: sari + pembe LED + beyaz LED
    b.box((-0.1, 4.1, 1.4), (8.2, 0.2, 2.8), "WallYellow", 0)
    b.box((0, 3.985, 0.07), (8.0, 0.03, 0.07), "LedPink", 0)
    b.box((0, 3.985, 2.6), (8.0, 0.03, 0.05), "LedWhite", 0)
    # sol duvar: siyah cerceveli cam cephe + perde
    b.box((-4.1, 0, 2.62), (0.2, 8.0, 0.36), "WallWhite", 0)
    b.box((-4.1, 0, 0.06), (0.2, 8.0, 0.12), "Black", 0)
    b.box((-4.1, 0, 2.41), (0.14, 8.0, 0.08), "Black", 0)
    for i in range(6):
        b.box((-4.1, -4.0 + i * 1.6, 1.25), (0.14, 0.09, 2.4), "Black", 0)
    b.box((-4.1, 0, 1.25), (0.03, 7.96, 2.3), "Glass", 0)
    for y0, cnt in ((-3.9, 12), (0.9, 24)):
        for i in range(cnt):
            b.box((-3.95 + (i % 2) * 0.04, y0 + i * 0.125, 1.24), (0.07, 0.12, 2.2), "Curtain", 0.02)
    b.limb((-3.97, -0.95, 0.8), (-3.97, -0.95, 1.6), 0.02, 0.02, "Black", 6)
    b.limb((-4.0, -1.6, 1.5), (-3.97, -1.6, 1.5), 0.24, 0.24, "White", 16)
    b.box((-3.95, 0, 2.38), (0.06, 7.9, 0.04), "Black", 0)     # perde rayi
    b.limb((-4.1, -1.6, 1.5), (-3.985, -1.6, 1.5), 0.27, 0.27, "Black", 20)
    # arka duvar kaplama derzleri
    for i in range(1, 5):
        b.box((-4 + i * 1.6, 3.997, 1.35), (0.02, 0.01, 2.4), "Gold", 0)
    # toplanti alani halisi
    b.limb((2.6, 0.3, 0.0), (2.6, 0.3, 0.015), 1.42, 1.42, "Carpet", 28)
    b.limb((2.6, 0.3, 0.0), (2.6, 0.3, 0.02), 1.25, 1.25, "CarpetB", 28)
    # duvardaki StartGate sekilleri
    b.ring((1.6, 3.95, 2.3), 0.12, 0.014, "LedWhite", 3, (90, 0, 0))
    b.ring((2.2, 3.95, 2.28), 0.11, 0.014, "LedWhite", 20, (90, 0, 0))
    b.ring((2.8, 3.95, 2.28), 0.13, 0.014, "LedWhite", 4, (90, 0, 0))
    # priz ve isik anahtari
    b.box((3.4, 3.99, 1.2), (0.09, 0.02, 0.09), "White", 0.004)
    # kesik on ve sag duvar
    b.box((0, -4.1, 0.05), (8.4, 0.2, 0.22), "WallYellow", 0)
    for y0, y1 in ((-4.0, -3.5), (-2.3, 4.0)):              # sag: koridora bakan camli cephe (kesik), kapi boslugu
        L, c = y1 - y0, (y0 + y1) / 2
        b.box((4.12, c, 0.06), (0.14, L, 0.12), "Black", 0)
        b.box((4.12, c, 0.56), (0.03, L, 0.9), "Glass", 0)
        b.box((4.12, c, 1.03), (0.12, L, 0.06), "Black", 0)
        k = max(1, round(L / 1.3))
        for i in range(k + 1):
            b.box((4.12, y0 + 0.04 + i * (L - 0.08) / k, 0.54), (0.12, 0.08, 1.02), "Black", 0)
    b.box((4.0, -2.05, 0.56), (0.05, 1.1, 0.92), "Glass", 0)
    b.box((4.0, -2.58, 0.56), (0.08, 0.06, 0.98), "Black", 0)
    # kalin siyah duvar ustleri
    b.box((0, 4.1, 2.83), (8.4, 0.24, 0.07), "Black", 0)
    b.box((-4.1, -0.1, 2.83), (0.24, 8.2, 0.07), "Black", 0)
    b.box((0, -4.1, 0.18), (8.4, 0.24, 0.05), "Black", 0)
    return b.done()


def desk():
    b = B("Desk")
    b.box((0, 0, 0.725), (1.4, 0.7, 0.05), "DeskTop", 0.008)
    b.box((0, 0, 0.695), (1.36, 0.66, 0.015), "TribuneDark", 0)
    for x in (-0.64, 0.64):                                    # metal ayaklar
        for y in (-0.29, 0.29):
            b.box((x, y, 0.35), (0.05, 0.05, 0.68), "Black", 0.006)
        b.box((x, 0, 0.03), (0.05, 0.62, 0.04), "Black", 0.006)
        b.box((x, 0, 0.66), (0.05, 0.62, 0.04), "Black", 0.006)
    b.box((0, 0.3, 0.5), (1.2, 0.02, 0.32), "Mesh", 0.004)
    b.box((0, 0.2, 0.62), (0.9, 0.14, 0.02), "Black", 0)       # kablo tavasi
    b.limb((-0.2, 0.22, 0.61), (-0.55, 0.26, 0.05), 0.012, 0.012, "Black", 6)
    b.box((0.44, 0.0, 0.33), (0.32, 0.52, 0.5), "White", 0.012)  # keson
    for i, z in enumerate((0.17, 0.33, 0.49)):
        b.box((0.44, -0.268, z), (0.29, 0.018, 0.14), "LightGrey", 0.005)
        b.box((0.44, -0.282, z + 0.04), (0.1, 0.012, 0.014), "Black", 0)
    for x in (0.32, 0.56):
        for y in (-0.2, 0.2):
            b.ball((x, y, 0.045), (0.05, 0.05, 0.07), "Black")
    b.box((-0.42, 0.02, 0.24), (0.2, 0.44, 0.42), "Black", 0.012)  # kasa
    b.box((-0.42, -0.205, 0.26), (0.03, 0.01, 0.3), "LedPink", 0)
    b.limb((-0.42, -0.2, 0.41), (-0.42, -0.21, 0.41), 0.012, 0.012, "ScreenBlue", 8)
    b.limb((0.5, 0.22, 0.735), (0.5, 0.22, 0.755), 0.035, 0.035, "Black", 10)
    return b.done()


def chair():
    b = B("Chair")
    for i in range(5):
        a = math.radians(90 + i * 72)
        cx, cy = math.cos(a), math.sin(a)
        b.limb((0.03 * cx, 0.03 * cy, 0.115), (0.27 * cx, 0.27 * cy, 0.075), 0.03, 0.018, "Black", 6)
        for k in (-0.018, 0.018):                              # cift teker
            px, py = 0.275 * cx - k * cy, 0.275 * cy + k * cx
            b.limb((px + 0.01 * cy, py - 0.01 * cx, 0.033), (px - 0.01 * cy, py + 0.01 * cx, 0.033), 0.033, 0.033, "DarkGrey", 8)
    b.limb((0, 0, 0.08), (0, 0, 0.24), 0.04, 0.034, "Black", 10)
    b.limb((0, 0, 0.24), (0, 0, 0.42), 0.02, 0.02, "LightGrey", 10)
    b.box((0, -0.02, 0.415), (0.24, 0.26, 0.04), "Black", 0.01)
    b.limb((0.1, 0, 0.41), (0.26, 0.03, 0.4), 0.01, 0.01, "Black", 6)
    b.box((0, 0.01, 0.455), (0.48, 0.48, 0.05), "SalmonDark", 0.02)
    b.box((0, 0.01, 0.485), (0.47, 0.47, 0.05), "Salmon", 0.024)
    # sirt: siyah cerceve + file
    b.box((0, -0.2, 0.43), (0.09, 0.2, 0.035), "Black", 0.01)
    b.limb((0, -0.29, 0.42), (0, -0.3, 0.72), 0.03, 0.022, "Black", 8)
    for x in (-0.215, 0.215):
        b.limb((x, -0.245, 0.53), (x * 0.92, -0.29, 0.94), 0.018, 0.016, "Black", 6)
    b.limb((-0.215, -0.245, 0.53), (0.215, -0.245, 0.53), 0.018, 0.018, "Black", 6)
    b.limb((-0.2, -0.29, 0.94), (0.2, -0.29, 0.94), 0.018, 0.018, "Black", 6)
    b.box((0, -0.268, 0.735), (0.4, 0.01, 0.4), "Mesh", 0, (6, 0, 0))
    for i in range(5):
        b.box((0, -0.257 - i * 0.008, 0.6 + i * 0.07), (0.4, 0.006, 0.008), "Grey", 0, (6, 0, 0))
    b.box((0, -0.247, 0.63), (0.3, 0.03, 0.09), "Black", 0.012, (6, 0, 0))   # bel destegi
    b.limb((0, -0.3, 0.9), (0, -0.29, 1.03), 0.014, 0.014, "Black", 6)       # baslik
    b.box((0, -0.275, 1.06), (0.27, 0.06, 0.12), "Salmon", 0.025, (-8, 0, 0))
    for x in (-0.28, 0.28):
        b.box((x * 0.95, -0.05, 0.43), (0.08, 0.05, 0.025), "Black", 0.006)
        b.box((x, -0.06, 0.54), (0.03, 0.05, 0.22), "Black", 0.008)
        b.box((x, -0.01, 0.665), (0.075, 0.25, 0.03), "DarkGrey", 0.012)
    return b.done()


def pc():
    b = B("PC")
    b.box((0.02, -0.12, 0.003), (0.92, 0.34, 0.006), "DarkGrey", 0)              # masa pedi
    b.box((0, 0.17, 0.012), (0.24, 0.15, 0.016), "Black", 0.005)
    b.limb((0, 0.19, 0.015), (0, 0.19, 0.3), 0.018, 0.018, "Grey", 8)
    b.box((0, 0.17, 0.3), (0.12, 0.04, 0.1), "Black", 0.01)
    b.box((0, 0.14, 0.33), (0.68, 0.028, 0.39), "Black", 0.008)
    b.box((0, 0.124, 0.336), (0.65, 0.008, 0.355), "ScreenDark", 0)
    # kod editoru: kenar cubugu, sekmeler, satirlar
    y = 0.1185
    b.box((-0.295, y, 0.33), (0.05, 0.004, 0.33), "Plum", 0)
    for i in range(5):
        b.box((-0.295, y - 0.003, 0.46 - i * 0.05), (0.02, 0.003, 0.02), "LightGrey", 0)
    b.box((-0.15, y, 0.49), (0.2, 0.004, 0.022), "LedPink", 0)
    b.box((0.05, y, 0.49), (0.16, 0.004, 0.022), "DarkGrey", 0)
    rnd = random.Random(4)
    for i in range(11):
        x = -0.25 + 0.025 * rnd.choice((0, 1, 1, 2, 3))
        for _ in range(rnd.choice((1, 2, 2, 3))):
            w = rnd.uniform(0.04, 0.11)
            if x + w > 0.12:
                break
            b.box((x + w / 2, y, 0.455 - i * 0.026), (w, 0.004, 0.011), rnd.choice(("CodeGreen", "ScreenBlue", "LedPink", "LightGrey")), 0)
            x += w + 0.014
    b.box((0.225, y, 0.38), (0.17, 0.004, 0.16), "ScreenBlue", 0)                # oyun on izlemesi
    b.box((0.225, y - 0.003, 0.325), (0.17, 0.003, 0.05), "CodeGreen", 0)
    b.box((0.2, y - 0.004, 0.36), (0.025, 0.003, 0.03), "Red", 0)
    b.box((0.225, y, 0.235), (0.17, 0.004, 0.1), "DarkGrey", 0)
    # mekanik klavye
    b.box((-0.06, -0.12, 0.018), (0.42, 0.15, 0.022), "Black", 0.006)
    for r in range(4):
        for c in range(12):
            col = "Salmon" if (r, c) in ((0, 0), (1, 11), (2, 11)) else "LightGrey" if 0 < c < 11 else "Teal"
            if r == 3 and 3 <= c <= 7:
                continue
            b.box((-0.06 - 0.187 + c * 0.034, -0.07 - r * 0.033, 0.034), (0.028, 0.027, 0.012), col, 0.003)
    b.box((-0.077, -0.169, 0.034), (0.16, 0.027, 0.012), "LightGrey", 0.003)
    b.box((0.26, -0.12, 0.022), (0.062, 0.105, 0.032), "Black", 0.013)           # fare
    b.box((0.26, -0.095, 0.039), (0.008, 0.025, 0.006), "LedPink", 0)
    # kupa, not kagidi, figur
    b.limb((-0.44, -0.02, 0.0), (-0.44, -0.02, 0.09), 0.034, 0.038, "White", 12)
    b.limb((-0.44, -0.02, 0.088), (-0.44, -0.02, 0.092), 0.032, 0.032, "Coffee", 12)
    b.ring((-0.485, -0.02, 0.05), 0.022, 0.006, "White", 10, (90, 0, 0))
    b.box((0.48, 0.0, 0.006), (0.09, 0.09, 0.012), "Gold", 0, (0, 0, 12))
    b.box((0.5, 0.18, 0.02), (0.07, 0.07, 0.04), "Black", 0.006)
    b.box((0.5, 0.18, 0.075), (0.035, 0.03, 0.07), "Teal", 0.008)
    b.box((0.5, 0.18, 0.13), (0.045, 0.04, 0.042), "Salmon", 0.01)
    return b.done()


def meeting_table():
    b = B("MeetingTable")
    b.limb((0, 0, 0.7), (0, 0, 0.75), 0.83, 0.85, "DeskTop", 32)
    b.limb((0, 0, 0.685), (0, 0, 0.7), 0.79, 0.83, "TribuneDark", 32)
    b.limb((0, 0, 0.05), (0, 0, 0.69), 0.07, 0.07, "Black", 12)
    for i in range(4):
        a = math.radians(45 + 90 * i)
        c, s_ = math.cos(a), math.sin(a)
        b.limb((0, 0, 0.06), (0.5 * c, 0.5 * s_, 0.03), 0.04, 0.025, "Black", 8)
        b.limb((0, 0, 0.55), (0.55 * c, 0.55 * s_, 0.685), 0.025, 0.02, "Black", 8)
    b.box((0, 0, 0.754), (0.26, 0.13, 0.012), "Black", 0.003)                    # priz kutusu
    for x in (-0.07, 0.0, 0.07):
        b.box((x, 0, 0.762), (0.045, 0.06, 0.004), "Grey", 0)
    for x, y, r in ((-0.52, 0.05, 80), (0.3, -0.48, 20)):                        # laptoplar
        q = Matrix.Rotation(math.radians(r), 4, "Z")
        p = lambda v: tuple(q @ Vector(v) + Vector((x, y, 0)))
        b.box(p((0, 0, 0.758)), (0.3, 0.2, 0.014), "LightGrey", 0.004, (0, 0, r))
        b.box(p((0, 0.02, 0.767)), (0.26, 0.09, 0.004), "DarkGrey", 0, (0, 0, r))
        b.box(p((0, 0.125, 0.855)), (0.3, 0.01, 0.2), "LightGrey", 0.003, (-14, 0, r))
        b.box(p((0, 0.118, 0.855)), (0.28, 0.006, 0.18), "ScreenBlue", 0, (-14, 0, r))
    for x, y, r, m in ((0.45, 0.3, 30, "White"), (-0.1, 0.52, -8, "White"), (-0.3, -0.48, 40, "Gold")):
        b.box((x, y, 0.755), (0.2, 0.27, 0.008), m, 0, (0, 0, r))
        for k in range(4):
            v = Matrix.Rotation(math.radians(r), 4, "Z") @ Vector((0, 0.09 - k * 0.05, 0))
            b.box((x + v.x, y + v.y, 0.7605), (0.14, 0.008, 0.002), "Grey", 0, (0, 0, r))
    for x, y, m in ((0.62, 0.0, "Plum"), (0.15, 0.62, "White")):
        b.limb((x, y, 0.75), (x, y, 0.84), 0.032, 0.038, m, 12)
        b.limb((x, y, 0.838), (x, y, 0.843), 0.032, 0.032, "Coffee", 12)
    return b.done()


def screen():
    b = B("Screen")
    b.box((0, 0.02, 0.5), (1.8, 0.05, 1.0), "Black", 0.012)
    b.box((0, -0.01, 0.51), (1.73, 0.01, 0.92), "ScreenDark", 0)
    b.box((0, -0.017, 0.83), (1.73, 0.008, 0.28), "Plum", 0)
    b.logo((-0.42, -0.022, 0.83), 0.72, 0.008, "LogoWhite")
    b.text("DEMO DAY", (0.5, -0.026, 0.83), 0.14, "Gold", 0.01)
    for i, h in enumerate((0.1, 0.16, 0.14, 0.25, 0.36, 0.46)):                  # buyume grafigi
        b.box((-0.72 + i * 0.14, -0.018, 0.12 + h / 2), (0.09, 0.008, h), "ScreenBlue" if i < 5 else "LedPink", 0)
    b.box((-0.37, -0.018, 0.1), (0.86, 0.008, 0.01), "LightGrey", 0)
    for i in range(3):                                                           # juri kartlari
        x = 0.27 + i * 0.24
        b.box((x, -0.018, 0.42), (0.2, 0.008, 0.38), "DarkGrey", 0)
        b.box((x, -0.024, 0.5), (0.1, 0.006, 0.1), ("Salmon", "Skin", "WoodA")[i], 0)
        for k in range(3):
            b.box((x - 0.05 + k * 0.05, -0.024, 0.34), (0.032, 0.006, 0.032), "Gold", 0, (0, 45, 0))
    b.box((0.5, -0.018, 0.14), (0.62, 0.008, 0.07), "CodeGreen", 0)
    b.box((0, -0.03, -0.06), (1.1, 0.07, 0.07), "Black", 0.015)                   # ses cubugu
    return b.done()


def coffee():
    b = B("CoffeeMachine")
    b.box((0, 0, 0.45), (0.6, 0.5, 0.84), "White", 0.01)
    b.box((0, 0.02, 0.025), (0.54, 0.42, 0.05), "Black", 0)
    b.box((0, 0, 0.885), (0.62, 0.52, 0.04), "DeskTop", 0.008)
    for s in (-1, 1):
        b.box((s * 0.146, -0.254, 0.45), (0.28, 0.014, 0.78), "Pot", 0.005)
        b.box((s * 0.03, -0.268, 0.62), (0.014, 0.016, 0.18), "Black", 0.003)
    x = -0.09
    b.box((x, 0.12, 1.14), (0.36, 0.2, 0.47), "Black", 0.02)                      # govde
    b.box((x, -0.02, 1.3), (0.36, 0.26, 0.15), "Red", 0.02)
    b.box((x, 0.0, 0.925), (0.36, 0.26, 0.04), "Black", 0.01)
    b.box((x, -0.04, 0.948), (0.28, 0.16, 0.01), "Grey", 0)
    for k in range(6):
        b.box((x - 0.11 + k * 0.044, -0.04, 0.955), (0.012, 0.15, 0.006), "Black", 0)
    for s in (-0.07, 0.07):
        b.limb((x + s, -0.05, 1.225), (x + s, -0.05, 1.18), 0.03, 0.026, "LightGrey", 10)
        b.limb((x + s, -0.06, 1.195), (x + s, -0.2, 1.19), 0.012, 0.016, "Black", 8)
        b.limb((x + s, -0.05, 0.955), (x + s, -0.05, 1.03), 0.028, 0.036, "White", 12)
        b.limb((x + s, -0.05, 1.027), (x + s, -0.05, 1.033), 0.031, 0.031, "Coffee", 12)
    b.box((x, -0.153, 1.315), (0.12, 0.008, 0.06), "ScreenBlue", 0)
    for k, m in enumerate(("CodeGreen", "Gold", "LightGrey")):
        b.limb((x + 0.09 + k * 0.03, -0.15, 1.31), (x + 0.09 + k * 0.03, -0.158, 1.31), 0.01, 0.01, m, 8)
    b.limb((x + 0.2, 0.0, 1.22), (x + 0.2, -0.05, 1.0), 0.008, 0.008, "LightGrey", 6)
    b.limb((x, 0.12, 1.375), (x, 0.12, 1.5), 0.07, 0.11, "Mesh", 14)              # cekirdek haznesi
    b.limb((x, 0.12, 1.485), (x, 0.12, 1.505), 0.1, 0.1, "Coffee", 14)
    for i in range(3):                                                           # bardak yigini
        for k in range(3 - i % 2):
            b.limb((0.21, -0.12 + i * 0.12, 0.905 + k * 0.045), (0.21, -0.12 + i * 0.12, 0.985 + k * 0.045), 0.026, 0.036, ("Plum", "White", "Gold")[i], 12)
    return b.done()


def sign():
    """Yosun duvar uzerinde isikli StartGate logosu."""
    b = B("Sign")
    W, H = 3.0, 0.72
    b.box((0, 0.0, H / 2), (W, 0.06, H), "Black", 0)
    b.box((0, -0.03, H / 2), (W - 0.06, 0.04, H - 0.06), "MossC", 0)
    rnd = random.Random(7)
    for i in range(30):
        for k in range(7):
            x = -W / 2 + 0.08 + i * (W - 0.16) / 29 + rnd.uniform(-0.03, 0.03)
            z = 0.08 + k * (H - 0.16) / 6 + rnd.uniform(-0.03, 0.03)
            d = rnd.uniform(0.1, 0.17)
            b.ball((x, -0.05, z), (d, d * 0.55, d), rnd.choice(("MossA", "MossA", "MossB", "MossC")))
    b.logo((0, -0.1, H / 2), 2.55, 0.07, "LogoWhite")
    return b.done()


def plant():
    b = B("Plant")
    b.limb((0, 0, 0), (0, 0, 0.36), 0.14, 0.19, "Pot", 14)
    b.ring((0, 0, 0.35), 0.185, 0.015, "White", 14)
    b.limb((0, 0, 0.34), (0, 0, 0.35), 0.17, 0.17, "Coffee", 14)
    rnd = random.Random(3)
    for i in range(26):
        a = i * 2.4
        t = i / 25
        r = 0.36 - 0.2 * t + rnd.uniform(-0.03, 0.03)
        z0, z1 = 0.36 + 0.35 * t, 0.62 + 0.68 * t + rnd.uniform(-0.05, 0.05)
        mid = (0.35 * r * math.cos(a), 0.35 * r * math.sin(a), (z0 + z1) / 2 + 0.08)
        b.limb((0.03 * math.cos(a), 0.03 * math.sin(a), z0), mid, 0.009, 0.006, "GreenDark", 5)
        b.leaf(mid, (r * math.cos(a), r * math.sin(a), z1), 0.07 + 0.02 * rnd.random(), ("Green", "GreenDark", "MossB")[i % 3])
    return b.done()


def whiteboard():
    b = B("Whiteboard")
    b.box((0, 0.01, 0.5), (1.6, 0.04, 1.0), "Grey", 0.01)
    b.box((0, -0.015, 0.5), (1.5, 0.01, 0.9), "White", 0)
    b.box((0, -0.05, 0.02), (1.0, 0.08, 0.02), "Grey", 0)
    for i, (x, z, m) in enumerate(((-0.5, 0.72, "WallYellow"), (-0.3, 0.72, "Magenta"), (-0.5, 0.52, "ScreenBlue"),
                                   (-0.3, 0.52, "WallYellow"), (-0.5, 0.32, "Magenta"))):
        b.box((x, -0.024, z), (0.15, 0.006, 0.15), m, 0)
    b.box((0.3, -0.022, 0.74), (0.6, 0.004, 0.025), "Black", 0)
    b.box((0.2, -0.022, 0.62), (0.4, 0.004, 0.025), "Red", 0)
    b.box((0.27, -0.022, 0.5), (0.54, 0.004, 0.025), "Black", 0)
    return b.done()


def tribune():
    """StartGate tribunu: iki basamakli ahsap oturma."""
    b = B("Tribune")
    b.box((0, -0.28, 0.2), (2.6, 0.54, 0.4), "Tribune", 0.008)
    b.box((0, 0.27, 0.4), (2.6, 0.56, 0.8), "Tribune", 0.008)
    b.box((0, -0.29, 0.405), (2.6, 0.56, 0.025), "TribuneDark", 0.005)
    b.box((0, 0.26, 0.805), (2.6, 0.58, 0.025), "TribuneDark", 0.005)
    for x in (-0.65, 0.65):
        b.box((x, -0.553, 0.2), (0.008, 0.004, 0.39), "TribuneDark", 0)
        b.box((x, -0.013, 0.6), (0.008, 0.004, 0.38), "TribuneDark", 0)
    b.box((0, -0.555, 0.03), (2.6, 0.01, 0.025), "LedWhite", 0)
    b.text("TRUST THE PROCESS", (0, -0.553, 0.21), 0.17, "White", 0.01)
    b.text("IMAGINE BIGGER", (0, -0.013, 0.6), 0.17, "White", 0.01)
    for x, y, z, m in ((-0.95, -0.3, 0.418, "Magenta"), (-0.4, -0.3, 0.418, "Teal"), (0.9, -0.3, 0.418, "Gold"),
                       (-0.7, 0.24, 0.818, "Gold"), (0.5, 0.24, 0.818, "Magenta")):
        b.box((x, y, z + 0.035), (0.38, 0.36, 0.07), m, 0.025, (0, 0, x * 9))
    for x, z in ((0.3, 0.418), (-0.1, 0.818)):                                    # ayakli mini masa
        y = -0.42 if z < 0.5 else 0.12
        b.limb((x, y, z), (x, y, z + 0.34), 0.012, 0.012, "Black", 8)
        b.limb((x, y, z), (x, y, z + 0.012), 0.07, 0.07, "Black", 14)
        b.limb((x, y, z + 0.34), (x, y, z + 0.36), 0.13, 0.13, "Black", 16)
    return b.done()


def booth():
    """Telefon kabini: siyah yuvarlak govde, icten isikli."""
    b = B("PhoneBooth")
    b.box((0, 0.42, 1.08), (1.0, 0.06, 2.1), "Black", 0.02)
    for s in (-1, 1):
        b.box((s * 0.47, 0, 1.08), (0.07, 0.9, 1.9), "Black", 0.02)
        b.box((s * 0.43, 0.0, 1.08), (0.01, 0.8, 1.86), "BoothWall", 0)
    b.box((0, 0, 2.07), (1.0, 0.9, 0.1), "Black", 0.045)
    b.box((0, 0, 0.09), (1.0, 0.9, 0.12), "Black", 0.045)
    b.box((0, 0.385, 1.08), (0.86, 0.01, 1.86), "BoothWall", 0)
    for s in (-1, 1):                                                            # on cerceve
        b.box((s * 0.43, -0.44, 1.08), (0.11, 0.05, 1.9), "Black", 0.015)
        for z in (0.2, 1.96):
            b.box((s * 0.36, -0.44, z), (0.12, 0.045, 0.12), "Black", 0, (0, 45, 0))
    b.box((0, -0.44, 2.02), (0.9, 0.05, 0.12), "Black", 0.015)
    b.box((0, -0.44, 0.16), (0.9, 0.05, 0.16), "Black", 0.015)
    b.box((0, -0.435, 1.09), (0.76, 0.012, 1.74), "Glass", 0)
    b.box((-0.33, -0.475, 1.1), (0.02, 0.03, 0.28), "LightGrey", 0.004)
    b.limb((0, 0, 2.02), (0, 0, 2.005), 0.13, 0.13, "LedWhite", 16)
    b.box((0.05, 0.16, 0.42), (0.7, 0.42, 0.09), "Salmon", 0.025)
    b.box((0.05, 0.18, 0.26), (0.66, 0.36, 0.24), "Black", 0.01)
    b.box((0, 0.355, 0.75), (0.76, 0.05, 0.5), "Salmon", 0.02)
    for i in range(5):
        b.box((-0.3 + i * 0.15, 0.328, 0.75), (0.012, 0.01, 0.46), "SalmonDark", 0)
    b.box((-0.3, -0.05, 0.95), (0.24, 0.5, 0.035), "Black", 0.008)
    b.ring((0.0, 0.375, 1.45), 0.13, 0.014, "LedPink", 4, (90, 0, 0))             # oyun sembolu
    b.box((0.2, -0.455, 0.36), (0.26, 0.012, 0.2), "Black", 0)
    b.text("01", (0.2, -0.465, 0.36), 0.2, "White", 0.008)
    return b.done()


BUILD = dict(Room=room, Desk=desk, Chair=chair, PC=pc, MeetingTable=meeting_table, Screen=screen,
             CoffeeMachine=coffee, Sign=sign, Plant=plant, Whiteboard=whiteboard, Tribune=tribune, PhoneBooth=booth)

# (model, konum, z ekseninde derece)
DESKS = [(-3.0, -1.6), (-1.4, -1.6), (0.2, -1.6), (-3.0, 1.4), (-1.4, 1.4), (0.2, 1.4)]
LAYOUT = [("Room", (0, 0, 0), 0)]
for _i, (_x, _y) in enumerate(DESKS):
    LAYOUT += [("Desk", (_x, _y, 0), 0), ("PC", (_x, _y, 0.75), 0), ("Chair", (_x, _y - 0.7, 0), 0)]
TABLE = (2.6, 0.3)
LAYOUT.append(("MeetingTable", (*TABLE, 0), 0))
for _k in range(6):                                            # 6 sandalye, masaya donuk
    _a = 30 + 60 * _k
    LAYOUT.append(("Chair", (round(TABLE[0] + 1.03 * math.cos(math.radians(_a)), 2),
                             round(TABLE[1] + 1.03 * math.sin(math.radians(_a)), 2), 0), _a + 90))
LAYOUT += [("Sign", (-0.95, 3.93, 1.75), 0), ("Tribune", (-0.95, 3.4, 0), 0), ("Screen", (2.2, 3.92, 1.0), 0),
           ("CoffeeMachine", (-3.5, 3.7, 0), 0), ("Plant", (-2.75, 3.65, 0), 0), ("PhoneBooth", (-3.45, -3.4, 0), 90),
           ("Plant", (3.55, 3.55, 0), 0)]


def build():
    sc = bpy.data.scenes.get(SCENE) or bpy.data.scenes.new(SCENE)
    if bpy.context.window:
        bpy.context.window.scene = sc
    for o in list(sc.collection.all_objects):
        bpy.data.objects.remove(o, do_unlink=True)
    meshes = {n: f() for n, f in BUILD.items()}
    for me in [m for m in bpy.data.meshes if "_old" in m.name and m.users == 0]:
        bpy.data.meshes.remove(me)
    cnt = {}
    for n, loc, rz in LAYOUT:
        cnt[n] = cnt.get(n, 0) + 1
        o = bpy.data.objects.new(f"{n}.{cnt[n]:02d}", meshes[n])
        o.location, o.rotation_euler.z = loc, math.radians(rz)
        sc.collection.objects.link(o)
    sun = bpy.data.lights.new("Sun", "SUN")
    sun.energy, sun.angle, sun.color = 3.0, 0.15, (1, 0.95, 0.88)
    so = bpy.data.objects.new("Sun", sun)
    so.rotation_euler = [math.radians(a) for a in (42, 12, 35)]
    sc.collection.objects.link(so)
    w = bpy.data.worlds.get("SG_World") or bpy.data.worlds.new("SG_World")
    w.use_nodes = True
    bg = next(n for n in w.node_tree.nodes if n.type == "BACKGROUND")
    bg.inputs[0].default_value, bg.inputs[1].default_value = (0.32, 0.30, 0.42, 1), 0.9
    sc.world = w
    cam = bpy.data.cameras.new("Cam")
    cam.lens = 50
    co = bpy.data.objects.new("Cam", cam)
    co.location = (11.2, -13.4, 12.2)
    co.rotation_euler = (Vector((0, -0.1, 0.4)) - co.location).to_track_quat("-Z", "Y").to_euler()
    sc.collection.objects.link(co)
    sc.camera = co
    sc.render.resolution_x, sc.render.resolution_y = 1600, 1000
    sc.view_settings.view_transform = "Standard"
    for n, me in meshes.items():
        me.calc_loop_triangles()
        xs = [[v.co[i] for v in me.vertices] for i in range(3)]
        print(n, "tris", len(me.loop_triangles), "size", [round(max(a) - min(a), 2) for a in xs], "zmin", round(min(xs[2]), 3))


def export(folder):
    """Her modeli orijinde, tek tek FBX yapar. Blender (x,y,z) -> Unity (x,z,y)."""
    import os
    os.makedirs(folder, exist_ok=True)
    sc = bpy.data.scenes[SCENE]
    for n in BUILD:
        old = bpy.data.objects.get(n)
        if old:
            bpy.data.objects.remove(old)
        me = bpy.data.meshes[n].copy()
        me.transform(Matrix.Rotation(math.pi, 4, "Z"))   # Unity'de sifir donusle +Z'ye baksin
        o = bpy.data.objects.new(n, me)
        sc.collection.objects.link(o)
        for x in sc.objects:
            x.select_set(False)
        o.select_set(True)
        bpy.context.view_layer.objects.active = o
        bpy.ops.export_scene.fbx(filepath=os.path.join(folder, n + ".fbx"), use_selection=True, object_types={"MESH"},
                                 axis_forward="-Z", axis_up="Y", bake_space_transform=True,
                                 apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", bake_anim=False)
        bpy.data.objects.remove(o)
        bpy.data.meshes.remove(me)
