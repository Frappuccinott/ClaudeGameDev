"""
Quaternius Universal Base Characters [Standard] (CC0, https://quaternius.com) karakterlerini giydirir ve
Assets/Resources/Models/People icine parca parca yazar. Adlar EmployeeFactory ile ayni: Body_M_Hoodie_Sit ...
Kit repoda yok, ucretsiz: https://quaternius.itch.io/universal-base-characters
Calistirma: blender -b --python build_quaternius_people.py -- <kit klasoru> <.../Models/People>
"""
import bpy, bmesh, sys, os, math
import numpy as np
from mathutils import Vector, Matrix

K, OUT = sys.argv[sys.argv.index("--") + 1:][:2]
os.makedirs(OUT, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
SIT_DROP = 0.42                       # oturunca govde ve bas bu kadar iner (EmployeeFactory.SitDrop)
SLOTS = ["SG_Skin", "Shirt", "SG_Pants", "SG_Jacket", "SG_Shoe"]
COLORS = {"SG_Skin": (.8, .6, .45), "Shirt": (.2, .45, .8), "SG_Pants": (.1, .12, .2), "SG_Jacket": (.12, .18, .35),
          "SG_Shoe": (.03, .03, .035), "SG_Hair": (.2, .1, .06), "SG_Eyes": (1, 1, 1), "SG_Dark": (.03, .03, .035)}


def mat(name):
    m = bpy.data.materials.get(name)
    if not m:
        m = bpy.data.materials.new(name)
        m.use_nodes = True
        b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
        b.inputs["Base Color"].default_value = COLORS[name] + (1,)
        b.inputs["Roughness"].default_value = .8
    return m


def imp(rel):
    old = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=os.path.join(K, rel))
    return [o for o in bpy.data.objects if o not in old]


def tint_texture(src, dst, size=512, normalize=True):
    """Ten dokusunu beyaza yaklastirir: oyunda ten rengiyle carpilinca dogru renk cikar, yuz ayrintisi kalir."""
    im = bpy.data.images.load(src)
    im.scale(size, size)
    a = np.empty(size * size * 4, np.float32)
    im.pixels.foreach_get(a)
    a = a.reshape(-1, 4)
    if normalize:
        lum = a[:, :3].mean(1)
        base = np.median(a[lum > np.percentile(lum, 35), :3], 0)
        a[:, :3] = np.clip(a[:, :3] / base * .95, 0, 1)
    a[:, 3] = 1
    out = bpy.data.images.new("t", size, size)
    out.pixels.foreach_set(a.ravel())
    out.filepath_raw = os.path.join(OUT, dst)
    out.file_format = "PNG"
    out.save()


def aim(arm, bone, d):
    bpy.context.view_layer.update()
    pb, W = arm.pose.bones[bone], arm.matrix_world
    h = W @ pb.head
    kids = [c for c in pb.children if c.name.split("_")[0] in ("lowerarm", "hand", "calf", "foot")]
    cur = (W @ (kids[0].head if kids else pb.tail)) - h
    q = cur.normalized().rotation_difference(Vector(d).normalized())
    pb.matrix = W.inverted() @ Matrix.Translation(h) @ q.to_matrix().to_4x4() @ Matrix.Translation(-h) @ W @ pb.matrix
    bpy.context.view_layer.update()


def dress(o, arm, outfit):
    """T pozunda duz cizgilerle keser (temiz kenar), bolgelere malzeme verir."""
    W = arm.matrix_world
    J = {b.name: W @ b.head_local for b in arm.data.bones}
    hem, ankle = J["pelvis"].z + .02, J["foot_l"].z + .05
    wrist, elbow = abs(J["hand_l"].x) - .03, abs(J["lowerarm_l"].x) - .06
    sleeve = elbow if outfit == "Tee" else wrist
    neck = J["neck_01"] + Vector((0, 0, .012))
    nn = Vector((0, .35, 1)).normalized()            # yaka onde alcak, arkada yuksek
    lap = lambda z: .02 + max(0, z - 1.05) * .10     # ceketin onundeki acik yaka

    me = o.data
    me.transform(o.matrix_world)
    o.parent = None
    o.matrix_world = Matrix()
    me.materials.clear()
    for n in SLOTS: me.materials.append(mat(n))
    bm = bmesh.new()
    bm.from_mesh(me)
    cuts = [((0, 0, hem), (0, 0, 1)), ((0, 0, ankle), (0, 0, 1)), (neck, nn),
            ((sleeve, 0, 0), (1, 0, 0)), ((-sleeve, 0, 0), (1, 0, 0))]
    if outfit == "Blazer":
        cuts += [((s * .02, 0, 1.05), (1, 0, -s * .10)) for s in (1, -1)]
    for co, no in cuts:
        bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=co, plane_no=no)
    d = bm.verts.layers.deform.verify()
    g = o.vertex_groups.new(name="cloth").index
    gs = o.vertex_groups.new(name="top").index
    for f in bm.faces:
        c = f.calc_center_median()
        if abs(c.x) > sleeve: z = 0
        elif (c - neck).dot(nn) > 0 and abs(c.x) < .13: z = 0
        elif c.z > hem: z = 3 if outfit == "Blazer" and not (c.y > -.02 and abs(c.x) < lap(c.z)) else 1
        elif c.z > ankle: z = 2
        else: z = 4
        f.material_index, f.smooth = z, True
        for v in f.verts:
            if z: v[d][g] = 1
            if z in (1, 3): v[d][gs] = 1
    for v in bm.verts:                                # yaka ve kol agzi teni ezmesin
        if any(f.material_index == 0 for f in v.link_faces) and gs in v[d]: v[d][gs] = .4
    bm.to_mesh(me)
    bm.free()
    for m in list(o.modifiers): o.modifiers.remove(m)
    s = o.modifiers.new("s", "SMOOTH"); s.factor, s.iterations, s.vertex_group = .5, 30, "cloth"
    m = o.modifiers.new("d", "DISPLACE"); m.strength, m.mid_level, m.vertex_group = .014, 0, "cloth"
    m = o.modifiers.new("d2", "DISPLACE"); m.strength, m.mid_level, m.vertex_group = .016, 0, "top"
    m = o.modifiers.new("a", "ARMATURE"); m.object = arm


def slim(co, sex, top):
    """Kasli govdeyi ofis calisanina yaklastirir. Boyun ustune dokunmaz."""
    if sex == "F": return co
    t = min(1, max(0, (top + .03 - co.z) / .10))
    co.x *= 1 - .15 * t
    co.y *= 1 - .08 * t
    return co


def bake(objs, name, sex, top, drop, origin=None):
    """Pozu mesh'e isler, onu -Y'ye cevirir (oyundaki +Z), FBX yazar."""
    dg = bpy.context.evaluated_depsgraph_get()
    bm = bmesh.new()
    mats = []
    for o in objs:
        ev = o.evaluated_get(dg)
        me = bpy.data.meshes.new_from_object(ev, depsgraph=dg)
        me.transform(o.matrix_world)
        idx = []
        for m in me.materials:
            if m.name not in mats: mats.append(m.name)
            idx.append(mats.index(m.name))
        n = len(bm.faces)
        bm.from_mesh(me)
        bm.faces.ensure_lookup_table()
        for f in bm.faces[n:]: f.material_index = idx[f.material_index] if idx else 0
    R = Matrix.Rotation(math.pi, 4, "Z")
    for v in bm.verts:
        v.co = R @ (slim(v.co, sex, top) - Vector((0, 0, drop)))
    out = bpy.data.meshes.new(name)
    bm.to_mesh(out)
    bm.free()
    used = sorted({p.material_index for p in out.polygons})
    for p in out.polygons: p.material_index = used.index(p.material_index)
    for i in used: out.materials.append(mat(mats[i]))
    ob = bpy.data.objects.new(name, out)
    sc.collection.objects.link(ob)
    for x in bpy.context.selected_objects: x.select_set(False)
    ob.select_set(True)
    bpy.context.view_layer.objects.active = ob
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, name + ".fbx"), use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y",
                             bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="OFF", bake_anim=False)
    print("PART", name, sum(len(p.vertices) - 2 for p in out.polygons), [m.name for m in out.materials], [round(v, 2) for v in ob.dimensions])
    sc.collection.objects.unlink(ob)


T = K + "/Base Characters/Textures/"
tint_texture(T + "T_Superhero_Male_Ligh.png", "Skin_M.png")
tint_texture(T + "T_Superhero_Female_Light_BaseColor.png", "Skin_F.png")
tint_texture(T + "T_Eye_Brown.png", "Eyes.png", 128, False)

HAIR = {"M": ("SimpleParted", "Buzzed", "Buns", "Beard"), "F": ("Long", "Buns", "BuzzedFemale", "SimpleParted")}
for sex, full in (("M", "Male"), ("F", "Female")):
    for outfit in ("Hoodie", "Tee", "Blazer"):
        obs = imp(f"Base Characters/Unity/Superhero_{full}_FullBody.fbx")
        arm = next(o for o in obs if o.type == "ARMATURE")
        top = (arm.matrix_world @ arm.data.bones["neck_01"].head_local).z
        meshes = [o for o in obs if o.type == "MESH"]
        for o in meshes:
            if "uper" in o.name: dress(o, arm, outfit)
            else:
                for i, m in enumerate(o.data.materials): o.data.materials[i] = mat("SG_Hair" if "Hair" in m.name else "SG_Eyes")
        for sit in (False, True):
            for b in arm.pose.bones: b.matrix_basis = Matrix()
            for s, g in (("l", -1), ("r", 1)):
                if sit:
                    aim(arm, "thigh_" + s, (g * .10, 1, 0)); aim(arm, "calf_" + s, (0, -.02, -1))
                    aim(arm, "upperarm_" + s, (g * .16, .42, -1)); aim(arm, "lowerarm_" + s, (-g * .12, 1, .05))
                else:
                    aim(arm, "upperarm_" + s, (g * .20, 0, -1)); aim(arm, "lowerarm_" + s, (g * .06, .15, -1))
            bake(meshes, f"Body_{sex}_{outfit}_{'Sit' if sit else 'Stand'}", sex, top, SIT_DROP if sit else 0)
        if outfit == "Hoodie":
            for b in arm.pose.bones: b.matrix_basis = Matrix()
            eyes = next(o for o in meshes if o.name.startswith("Eyes") )
            pts = [eyes.matrix_world @ v.co for v in eyes.data.vertices]
            head = [v.co for v in next(o for o in meshes if "uper" in o.name).data.vertices]
            r = [p for p in pts if p.x > 0]
            c = sum(r, Vector()) / len(r)
            front = max(p.y for p in pts)
            ear = [v for v in head if abs(v.z - c.z) < .03]
            w = max(abs(v.x) for v in ear)
            crown = max(v.z for v in head)
            # gozluk ve kulaklik bizden
            new = []
            for s in (1, -1):
                bpy.ops.mesh.primitive_torus_add(major_radius=.026, minor_radius=.0035, major_segments=16, minor_segments=5, location=(s * c.x, front + .018, c.z), rotation=(math.pi / 2, 0, 0)); new.append(bpy.context.object)
                cu = bpy.data.curves.new("arm", "CURVE"); cu.dimensions = "3D"; cu.bevel_depth = .003; cu.bevel_resolution = 0
                sp = cu.splines.new("POLY"); sp.points.add(1)
                sp.points[0].co = (s * (c.x + .027), front + .016, c.z + .006, 1); sp.points[1].co = (s * (w - .002), front - .085, c.z + .01, 1)
                arm_o = bpy.data.objects.new("arm", cu); sc.collection.objects.link(arm_o); new.append(arm_o)
            bpy.ops.mesh.primitive_cube_add(size=1, location=(0, front + .02, c.z + .004), scale=(c.x * 2 - .05, .005, .005)); new.append(bpy.context.object)
            for o in new: o.data.materials.append(mat("SG_Dark"))
            bpy.context.view_layer.update()
            bake(new, f"Extra_{sex}_Glasses", sex, top, 0)
            new = []
            ey = sum(v.y for v in ear if abs(v.x) > w - .01) / max(1, sum(abs(v.x) > w - .01 for v in ear))
            for s in (1, -1):
                bpy.ops.mesh.primitive_cylinder_add(radius=.038, depth=.03, vertices=16, location=(s * (w + .012), ey, c.z - .01), rotation=(0, math.pi / 2, 0)); new.append(bpy.context.object)
            R1, H = w + .018, crown + .035 - c.z
            cu = bpy.data.curves.new("band", "CURVE"); cu.dimensions = "3D"; cu.bevel_depth = .008; cu.bevel_resolution = 1
            sp = cu.splines.new("POLY"); sp.points.add(14)
            for i, p in enumerate(sp.points):
                an = math.pi * i / 14
                p.co = (math.cos(an) * R1, ey, c.z + math.sin(an) * H, 1)
            band = bpy.data.objects.new("band", cu); sc.collection.objects.link(band); new.append(band)
            for o in new: o.data.materials.append(mat("SG_Dark"))
            bpy.context.view_layer.update()
            bake(new, f"Extra_{sex}_Headphones", sex, top, 0)
            for h in HAIR[sex]:
                hs = [o for o in imp(f"Hairstyles/Rigged to Head Bone/FBX (Unity)/Hair_{h}.fbx") if o.type == "MESH"]
                for o in hs:
                    for m in list(o.modifiers): o.modifiers.remove(m)
                    for i in range(len(o.data.materials)): o.data.materials[i] = mat("SG_Hair")
                # kitte sac erkek basina gore: kadin basina tasi
                bpy.context.view_layer.update()
                harm = next((o for o in bpy.data.objects if o.type == "ARMATURE" and hs[0].parent == o), None)
                if harm and "Head" in harm.data.bones:
                    dv = (arm.matrix_world @ arm.data.bones["Head"].head_local) - (harm.matrix_world @ harm.data.bones["Head"].head_local)
                    for o in hs: o.matrix_world = Matrix.Translation(dv) @ o.matrix_world
                    print("HAIR", sex, h, [round(x, 3) for x in dv])
                bpy.context.view_layer.update()
                bake(hs, f"Extra_{sex}_Beard" if h == "Beard" else f"Hair_{sex}_{h}", sex, top, 0)
