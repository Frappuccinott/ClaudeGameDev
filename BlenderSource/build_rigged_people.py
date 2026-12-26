"""
Kemikli karakterler ve animasyonlar: Rig_M_Hoodie.fbx ... ve Anim_M.fbx, Anim_F.fbx.
Giydirme build_quaternius_people.py'den gelir. Animasyonlar Quaternius Universal Animation Library [Standard] (CC0).
Type (klavyede yazma) burada elle yapilir.
Calistirma: blender -b --python build_rigged_people.py -- <kit klasoru> <.../Models/People> <UAL1_Standard.fbx>
"""
import bpy, os, sys, math
from mathutils import Matrix, Vector, Quaternion

HERE = os.path.dirname(os.path.abspath(__file__))
UAL = sys.argv[sys.argv.index("--") + 3]
src = open(os.path.join(HERE, "build_quaternius_people.py"), encoding="utf-8").read()
exec(compile(src[:src.index('T = K + "/Base')], "people", "exec"), globals())
sc.render.fps = 30
TURN = Matrix.Rotation(math.pi, 4, "Z")               # oyunda +Z'ye baksin
CLIPS = {"Idle": "Idle_Loop", "Talk": "Idle_Talking_Loop", "Walk": "Walk_Loop", "Sit": "Sitting_Idle_Loop", "SitTalk": "Sitting_Talking_Loop"}


def slim_rest(co, sex, top, sh):
    """slim() ile ayni incelik, ama kollar yana acikken boylari kisalmaz."""
    if sex == "F": return co
    t = min(1, max(0, (top + .03 - co.z) / .10))
    a = abs(co.x)
    x = min(a, sh) * (1 - .15 * t) + max(a - sh, 0)
    return Vector((math.copysign(x, co.x), co.y * (1 - .08 * t), co.z))


def export(obs, name, kinds, anim):
    for x in bpy.context.selected_objects: x.select_set(False)
    for o in obs: o.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, name + ".fbx"), use_selection=True, object_types=kinds, axis_forward="-Z", axis_up="Y",
                             apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="OFF", add_leaf_bones=False, bake_anim=anim,
                             bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True, bake_anim_simplify_factor=.3)
    print("FBX", name)


ual = next(o for o in imp_abs(UAL) if o.type == "ARMATURE") if "imp_abs" in globals() else None
if ual is None:
    old = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=UAL)
    ual = next(o for o in bpy.data.objects if o not in old and o.type == "ARMATURE")
SRC = {k: next(a for a in bpy.data.actions if a.name.split("|")[-1] == v) for k, v in CLIPS.items()}


def use(arm, act):
    arm.animation_data_create()
    arm.animation_data.action = act
    if act and act.slots: arm.animation_data.action_slot = act.slots[0]


LAST = {}                                             # kemigin bir onceki anahtari


def key(arm, f):
    for b in arm.pose.bones:
        b.rotation_mode = "QUATERNION"
        q = b.rotation_quaternion.copy()                # isaret ters donerse ara karelerde kol firlar
        if f > 0 and b.name in LAST: q.make_compatible(LAST[b.name])
        LAST[b.name] = q; b.rotation_quaternion = q
        b.keyframe_insert("rotation_quaternion", frame=f)
    arm.pose.bones["pelvis"].keyframe_insert("location", frame=f)


def sit_legs(arm):
    for s, g in (("l", -1), ("r", 1)):
        aim(arm, "thigh_" + s, (-g * .10, -1, 0)); aim(arm, "calf_" + s, (0, .02, -1))


def seat(arm):
    """Kalcayi sandalyeye indirir: eski oturan modelle ayni yukseklik."""
    pb = arm.pose.bones["pelvis"]
    m = pb.matrix.copy()
    m.translation = arm.data.bones["pelvis"].matrix_local.translation - Vector((0, 0, SIT_DROP))
    pb.matrix = m
    bpy.context.view_layer.update()


def bake_clips(arm, sex):
    order = [b.name for b in arm.data.bones if b.name in ual.data.bones]   # ust kemik once
    k = arm.data.bones["pelvis"].head_local.z / ual.data.bones["pelvis"].head_local.z
    flip = (arm.matrix_world.inverted() @ TURN @ ual.matrix_world).to_quaternion()
    made = []
    for name, act in SRC.items():
        use(ual, act)
        new = bpy.data.actions.new(f"{name}"); new.use_fake_user = True
        use(arm, None); arm.animation_data.action = new
        a, b = (int(x) for x in act.frame_range)
        frames = sorted(set(range(a, b + 1, 2)) | {b})
        for f in frames:
            sc.frame_set(f)
            for pb in arm.pose.bones: pb.matrix_basis = Matrix()
            world = {}
            for n in order:
                ub, tb = ual.pose.bones[n], arm.data.bones[n]
                d = ub.matrix.to_quaternion() @ ual.data.bones[n].matrix_local.to_quaternion().inverted()
                q = (flip @ d @ flip.inverted()) @ tb.matrix_local.to_quaternion()
                world[n] = q
                p = tb.parent
                pr = world.get(p.name, p.matrix_local.to_quaternion()) if p else Quaternion()
                rest = (p.matrix_local.to_quaternion().inverted() if p else Quaternion()) @ tb.matrix_local.to_quaternion()
                arm.pose.bones[n].rotation_mode = "QUATERNION"
                arm.pose.bones[n].rotation_quaternion = rest.inverted() @ pr.inverted() @ q
            if name.startswith("Sit"):
                bpy.context.view_layer.update(); seat(arm); sit_legs(arm)
            else:
                move = flip @ (ual.pose.bones["pelvis"].head - ual.data.bones["pelvis"].head_local) * k
                tb = arm.data.bones["pelvis"]
                arm.pose.bones["pelvis"].location = tb.matrix_local.to_quaternion().inverted() @ Vector((move.x, 0 if name == "Walk" else move.y, move.z))
            key(arm, f - a)
        made.append(new)
    # Type: eller klavyede, bilek ve parmaklar sirayla iner kalkar, bas ekranda gezer
    new = bpy.data.actions.new("Type"); new.use_fake_user = True
    arm.animation_data.action = new
    N = 60
    for f in range(0, N + 1, 2):
        w = 2 * math.pi * f / N
        for pb in arm.pose.bones: pb.matrix_basis = Matrix()
        bpy.context.view_layer.update(); seat(arm); sit_legs(arm)
        for s, g, ph in (("l", -1, 0), ("r", 1, math.pi)):
            tap = math.sin(w * 5 + ph)
            aim(arm, "upperarm_" + s, (-g * .16, -.42, -1))
            aim(arm, "lowerarm_" + s, (g * (.12 + .05 * math.sin(w * 2 + ph)), -1, .06 + .05 * tap))
            for i, fin in enumerate(("index", "middle", "ring", "pinky")):
                pb = arm.pose.bones.get(f"{fin}_01_{s}")
                if pb: pb.rotation_quaternion = Quaternion((1, 0, 0), .22 + .22 * math.sin(w * 6 + ph + i * 1.7))
        h = arm.pose.bones["Head"]; h.rotation_mode = "QUATERNION"
        bpy.context.view_layer.update()
        rot = Matrix.Rotation(.10 * math.sin(w), 3, "Z") @ Matrix.Rotation(.10 + .03 * math.sin(w * 2), 3, "X")
        m = h.matrix.copy(); m2 = (rot @ m.to_3x3()).to_4x4(); m2.translation = m.translation; h.matrix = m2
        key(arm, f)
    made.append(new)
    return made


all_made = {}
for sex, full in (("M", "Male"), ("F", "Female")):
    for outfit in ("Hoodie", "Tee", "Blazer"):
        obs = imp(f"Base Characters/Unity/Superhero_{full}_FullBody.fbx")
        arm = next(o for o in obs if o.type == "ARMATURE")
        W = arm.matrix_world
        top, sh = (W @ arm.data.bones["neck_01"].head_local).z, abs((W @ arm.data.bones["upperarm_l"].head_local).x)
        meshes = [o for o in obs if o.type == "MESH"]
        for o in meshes:
            if "uper" in o.name:
                dress(o, arm, outfit)
                bpy.context.view_layer.objects.active = o
                for m in ("s", "d", "d2"): bpy.ops.object.modifier_apply(modifier=m)
                body = o
            else:
                for i, m in enumerate(o.data.materials): o.data.materials[i] = mat("SG_Hair" if "Hair" in m.name else "SG_Eyes")
                mw = o.matrix_world.copy(); o.parent = None; o.matrix_world = Matrix(); o.data.transform(mw)
        for o in meshes:
            for v in o.data.vertices: v.co = TURN @ slim_rest(v.co, sex, top, sh)
            o.modifiers.clear()
        arm.matrix_world = TURN @ W
        for x in bpy.context.selected_objects: x.select_set(False)
        for o in meshes: o.select_set(True)
        bpy.context.view_layer.objects.active = body
        bpy.ops.object.join()
        body.name = body.data.name = "Body"
        body.parent = arm
        body.matrix_parent_inverse = arm.matrix_world.inverted()
        body.modifiers.new("a", "ARMATURE").object = arm
        arm.name = "Rig"
        arm.animation_data_clear()
        for b in arm.pose.bones: b.matrix_basis = Matrix()
        export([arm, body], f"Rig_{sex}_{outfit}", {"ARMATURE", "MESH"}, False)
        if outfit == "Hoodie":
            made = bake_clips(arm, sex)
            keep = [a for a in bpy.data.actions if a not in made]
            if os.environ.get("SHOT"):                  # kontrol resmi
                sc.render.engine = "BLENDER_WORKBENCH"; sc.render.resolution_x = sc.render.resolution_y = 420
                cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam
                cam.location = (3, -3.2, 1.5); cam.rotation_euler = (math.radians(82), 0, math.radians(43))
                sc.display.shading.color_type = "MATERIAL"
                for o in bpy.data.objects: o.hide_render = o not in (arm, body, cam)
                for a in made:
                    arm.animation_data.action = a
                    sc.frame_set(10); sc.render.filepath = os.path.join(os.environ["SHOT"], f"{sex}_{a.name}.png"); bpy.ops.render.render(write_still=True)
            for a in list(bpy.data.actions):
                if a not in made and a not in SRC.values(): bpy.data.actions.remove(a)
            # sadece yeni klipler yazilsin: kaynaklari gecici dosyaya degil, isim listesine al
            export_only = made
            hold = {n: a for n, a in SRC.items()}
            for a in hold.values(): a.id_root if hasattr(a, "id_root") else None
            arm.animation_data.action = None
            tr = arm.animation_data.nla_tracks
            for a in made:
                t = tr.new(); t.name = a.name; t.strips.new(a.name, 0, a)
            for x in bpy.context.selected_objects: x.select_set(False)
            arm.select_set(True); bpy.context.view_layer.objects.active = arm
            for b in arm.pose.bones: b.matrix_basis = Matrix()
            bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, f"Anim_{sex}.fbx"), use_selection=True, object_types={"ARMATURE"}, axis_forward="-Z", axis_up="Y",
                                     apply_scale_options="FBX_SCALE_ALL", add_leaf_bones=False, bake_anim=True, bake_anim_use_all_actions=False,
                                     bake_anim_use_nla_strips=True, bake_anim_force_startend_keying=True, bake_anim_simplify_factor=.3)
            print("FBX Anim", sex, [a.name for a in made])
            arm.animation_data_clear()
            for a in made: bpy.data.actions.remove(a)
        arm.name = "Done"
