"""Bake the original Mika sprite's sampled palette and restyle the rigged mesh."""
from pathlib import Path
from math import sin, sqrt
import bpy
import numpy as np
from mathutils import Vector

folder = Path(__file__).resolve().parent
bpy.ops.wm.open_mainfile(filepath=str(folder / "mika-rig.blend"))
skin = bpy.data.objects["Mika_Skin"]
rig = bpy.data.objects["Mika_Rig"]
if skin.get("sprite_palette_v2"):
    raise SystemExit("Start from the pre-redesign rig.")
reference = bpy.data.images.load(str(folder.parents[2] / "Assets/Game/Art/Mika/mika-movement-candidate.png"))
width, height = reference.size
pixels = np.empty(len(reference.pixels), dtype=np.float32)
reference.pixels.foreach_get(pixels)
reference_rgba = pixels.reshape(height, width, 4)[::-1]

def swatch(x, y):
    srgb = reference_rgba[y, x, :3]
    return np.where(srgb <= .04045, srgb / 12.92, ((srgb + .055) / 1.055)**2.4)
stripe, gold, cream, paw, ear = [swatch(*xy) for xy in
    [(170,140), (177,145), (273,149), (243,245), (269,79)]]

muzzle_cream = swatch(307, 108)
eyeliner = swatch(298, 91)
eye_rim = swatch(287, 99)
iris = swatch(290, 95)
pupil = swatch(295, 94)
glint = swatch(291, 93)
nose_color = swatch(314, 103)
ear_pink = swatch(267, 68)
face_gold = swatch(285, 89)
cheek_stripe = swatch(283, 108)
toe_shadow = swatch(305, 113)

def smooth(low, high, value):
    t = min(1, max(0, (value-low)/(high-low)))
    return t*t*(3-2*t)

groups = {g.index: g.name for g in skin.vertex_groups}
coat = skin.data.color_attributes.new(name="Sprite Coat", type="FLOAT_COLOR", domain="POINT")
detail = skin.data.color_attributes.new(name="Face Detail", type="FLOAT_COLOR", domain="POINT")
for vertex in skin.data.vertices:
    weights = {groups[g.group]: g.weight for g in vertex.groups}
    head = weights.get("Head", 0)
    ears = weights.get("Ear.L", 0) + weights.get("Ear.R", 0)
    tail = sum(w for name,w in weights.items() if name.startswith("Tail."))
    tail_t = sum(int(name[-1])*w for name,w in weights.items() if name.startswith("Tail."))
    legs = [(name,w) for name,w in weights.items() if name.startswith(("Front.", "Hind."))]
    leg = sum(w for _,w in legs)
    x,y,z = vertex.co
    band = sin(163*x + 20*z + .7*sin(75*z) + .35*sin(125*x + 180*z))
    front = sum(w for name,w in legs if name.startswith("Front."))
    hind = sum(w for name,w in legs if name.startswith("Hind."))
    # Foreleg bands sweep across the upper shins. Hind bands follow the
    # diagonal thigh and fade above the largely unmarked lower hock.
    fore_band = sin(120*z - 54*x + .45*sin(260*x))
    hind_band = sin(82*z + 116*x + .45*sin(250*z))
    leg_band = (fore_band*front + hind_band*hind)/max(.001, leg)
    pattern = band*(1-leg) + leg_band*leg
    orange = stripe + (gold-stripe)*smooth(-.42,.62,pattern)
    # Continue the cream bib around the front of the chest into the
    # throat. Its edge follows the shoulder rather than a side projection.
    bib = smooth(.069,.136,x) * smooth(.359,.286,z)
    bib *= 1 - smooth(.044,.085,abs(y)) * (1 - smooth(.109,.176,x))
    belly = smooth(.239,.174,z)*(1-leg)*(1-tail)
    belly *= 1 - .35*smooth(.050,.092,abs(y))*smooth(.164,.227,z)
    muzzle = smooth(.16,.68,head)*smooth(.362,.321,z)*smooth(.167,.222,x)
    # Define the ankles and toes in each paw's own rest-space coordinates.
    socks = front*smooth(.129,.043,z) + hind*smooth(.128,.046,z)
    toe_color = paw.copy()
    for name, weight in legs:
        if not name.endswith("Paw"):
            continue
        joint = rig.data.bones[name].head_local
        toe_x = x - joint.x
        toe_y = y - joint.y
        tip = smooth(.015,.036,toe_x)
        seam = (1-smooth(.0009,.003,abs(abs(toe_y)-.0075))) * tip
        sole = smooth(.021,.006,z)
        toe_color += (toe_shadow-paw)*weight*(.47*seam+.48*sole)
        # Round the pad behind the toe tips and leave a narrow ankle above it.
        pad = smooth(.045,.013,z)*smooth(-.008,.018,toe_x)
        vertex.co.y += .13*toe_y*pad*weight
        vertex.co.x += .003*tip*weight
    light = max(bib, belly, muzzle)
    back = smooth(.255,.321,z)*(1-head)*(1-ears)*(1-tail)*(1-leg)
    orange = orange*(1-.18*back) + stripe*.18*back
    color = orange*(1-light) + cream*light
    color = color*(1-socks)+toe_color*socks
    # Three pale rings follow the curved tail. The cap is solid orange.
    along_tail = tail_t/max(.001, tail) - 1
    ring = max(1-smooth(width, width+.19, abs(along_tail-center))
               for center,width in ((.65,.19), (1.85,.28), (3.12,.29)))
    tail_orange = swatch(53,108)
    tail_cream = swatch(63,112)
    tail_mix = smooth(.14,.85,tail)
    color = color*(1-tail_mix) + (tail_orange*(1-ring)+tail_cream*ring)*tail_mix
    # Register the flank against the rump, shoulder, back and belly.
    # The original back starts near (119, 135) and meets the neck at (233, 117).
    trunk_x = round(119 + (x + .20) * 365)
    trunk_y = round(119 + (.305 - z) * 465)
    trunk_weight = sum(weights.get(name, 0) for name in ("Pelvis", "Spine", "Chest", "Neck"))
    if (119 <= trunk_x <= 240 and 118 <= trunk_y <= 188
            and reference_rgba[trunk_y, trunk_x, 3] > .98):
        sampled = swatch(trunk_x, trunk_y)
        if max(sampled) > .30:
            flank = smooth(.20, .72, trunk_weight) * smooth(.028, .062, abs(y))
            flank *= smooth(118, 138, trunk_y) * smooth(188, 174, trunk_y)
            color = color*(1-flank) + sampled*flank
    # Paint markings in the head's diagonal bind-space frame so the two
    # cheek and eye masks wrap around the skull through the three-quarter view.
    forward = (x+y-.210)/sqrt(2)
    lateral = (x-y-.130)/sqrt(2)
    across = abs(lateral)
    head_mask = smooth(.12,.58,head+ears)*smooth(.290,.342,z)
    cheek_line = z - (.330 + .47*(across-.032) - .12*(forward-.046))
    cheek_bands = max(1-smooth(.002,.008,abs(cheek_line)),
                      .76*(1-smooth(.002,.007,abs(cheek_line+.014))))
    cheek_bands *= smooth(.009,.029,across)*smooth(.074,.057,across)
    crown_band = (1-smooth(.003,.009,abs(across-.018)))
    crown_band *= smooth(.369,.396,z)*smooth(.430,.404,z)
    stripe_amount = max(cheek_bands,crown_band)
    face = face_gold*(1-stripe_amount) + cheek_stripe*stripe_amount
    whisker_pad = smooth(.028,.056,forward)*smooth(.359,.332,z)
    whisker_pad *= smooth(.079,.041,across)
    face = face*(1-whisker_pad)+muzzle_cream*whisker_pad
    nose = smooth(.052,.065,forward)*smooth(.300,.313,z)*smooth(.336,.326,z)
    nose *= smooth(.020,.009,abs((x-y-.130)/sqrt(2)))
    face = face*(1-nose)+nose_color*nose
    ear_front = smooth(-.06,.49,(vertex.normal.x+vertex.normal.y)/sqrt(2))
    ear_inner = smooth(.395,.421,z)*smooth(.04,.48,ears)*ear_front
    face = face*(1-ear_inner) + ear_pink*ear_inner

    # A narrow painted lid and cream rim keep both eyes legible under flat light.
    # The inherited sculpt has a small left/right offset between sockets.
    eye_center = .035 if lateral >= 0 else .024
    eye_x = across-eye_center
    eye_z = z-.351
    lid_u = eye_x/.016
    lid_v = (eye_z-.16*eye_x)/.012
    lid = lid_u**2+lid_v**2
    eye_surface = smooth(.019,.038,forward)
    rim_mask = (1-smooth(1.0,1.52,lid))*eye_surface
    lid_mask = (1-smooth(.78,1.15,lid))*eye_surface
    face = face*(1-rim_mask)+eye_rim*rim_mask
    face = face*(1-lid_mask)+eyeliner*lid_mask

    iris_shape = ((eye_x+.001)/.010)**2+(eye_z/.010)**2
    iris_mask = (1-smooth(.60,.94,iris_shape))*eye_surface*lid_mask
    pupil_mask = (1-smooth(.47,1,((eye_x+.001)/.0046)**2+(eye_z/.0076)**2))*iris_mask
    glint_mask = (1-smooth(.18,1,((eye_x+.003)/.0027)**2+((eye_z-.004)/.0029)**2))*iris_mask
    face = face*(1-iris_mask)+iris*iris_mask
    face = face*(1-pupil_mask)+pupil*pupil_mask
    face = face*(1-glint_mask)+glint*glint_mask
    color = color*(1-head_mask) + face*head_mask

    # Broad painted shade gives cream and toes shape in Unity's unlit material.
    # Soft highlights and the fine-frequency fur bake remain independent.
    up = vertex.normal.z
    shade = 1 - .17*smooth(.05,-.85,up)
    inside = smooth(.002,.027,-vertex.normal.y*y)*smooth(.20,.045,z)*leg
    shade *= 1-.21*inside
    color *= shade
    coat.data[vertex.index].color = (*color,1)

    # Preserve fine source shading in the iris and the folded inner ear.
    retained_detail = .13*iris_mask + .22*ear_inner
    detail.data[vertex.index].color = (retained_detail,retained_detail,retained_detail,1)

    delta = vertex.co-rig.data.bones["Head"].head_local
    vertex.co += Vector((delta.x*.10,delta.y*.16,delta.z*.20))*min(1, head+ears)
    # The sprite's cheeks are full immediately behind its short muzzle.
    cheek = smooth(.13,.40,head)*smooth(.304,.345,z)*smooth(.391,.365,z)
    vertex.co.y += y*.09*cheek
    # The near eye should read as a rounded shape in profile as well as head-on.
    eye_shape = smooth(.155,.178,x) * smooth(.316,.343,z) * smooth(.402,.371,z)
    vertex.co.z += (z-.350)*.14*eye_shape
    vertex.co.y += y*.045*eye_shape
    vertex.co.z += .017*smooth(.20,.32,z)*(head+ears) + .018*ears*smooth(.37,.46,z)
    # Shorten the protruding muzzle and round the whisker pads.
    vertex.co.x -= .006*muzzle*smooth(.196,.245,x)
    vertex.co.y += y*.12*whisker_pad*head_mask
    vertex.co.z += .011*ears*smooth(.385,.430,z)
    vertex.co.x += .010*head*smooth(.344,.400,z)
    vertex.co.z += .018*belly
    for name,w in legs:
        bone = rig.data.bones.get(name)
        if bone and not name.endswith("Paw"):
            center = bone.head_local.lerp(bone.tail_local, smooth(bone.head_local.z,bone.tail_local.z,z))
            vertex.co.x += (center.x-x)*.13*w
            vertex.co.y += (center.y-y)*.17*w

skin["sprite_palette_v2"] = True
skin.data.update()
material = skin.data.materials[0]
nodes = material.node_tree.nodes
links = material.node_tree.links
base = next(n for n in nodes if n.type=="BSDF_PRINCIPLED")
output = next(n for n in nodes if n.type=="OUTPUT_MATERIAL")
old = base.inputs["Base Color"].links[0].from_socket
attrs = []
for name in ("Sprite Coat","Face Detail"):
    node = nodes.new("ShaderNodeVertexColor")
    node.layer_name = name
    attrs.append(node)
mix = nodes.new("ShaderNodeMixRGB")
links.new(attrs[1].outputs["Color"],mix.inputs[0])
links.new(attrs[0].outputs["Color"],mix.inputs[1])
# Lift the existing facial texture toward the warm sprite palette while
# retaining its iris, eyelid and fine fur variation.
face_color = nodes.new("ShaderNodeMixRGB")
face_color.blend_type = "SCREEN"
face_color.inputs[0].default_value = .18
face_color.inputs[2].default_value = (.45, .19, .06, 1)
links.new(old, face_color.inputs[1])
links.new(face_color.outputs[0], mix.inputs[2])
emission = nodes.new("ShaderNodeEmission")
# Recover the source coat's small-scale texture without importing its
# broad dark stripes into the sprite's orange and cream markings.
source = old.node.image
source_width, source_height = source.size
source_pixels = np.empty(source_width * source_height * 4, dtype=np.float32)
source.pixels.foreach_get(source_pixels)
source_rgba = source_pixels.reshape(source_height, source_width, 4)
srgb = source_rgba[:, :, :3]
linear = np.where(srgb <= .04045, srgb / 12.92, ((srgb + .055) / 1.055)**2.4)
luma = linear @ np.array([.2126, .7152, .0722], dtype=np.float32)
# Ignore empty UV pixels when estimating the local coat value.
valid = (luma > .004).astype(np.float32)
average = luma * valid
coverage = valid
for axis in (0, 1):
    average = sum(np.roll(average, offset, axis=axis) for offset in range(-6, 7)) / 13
    coverage = sum(np.roll(coverage, offset, axis=axis) for offset in range(-6, 7)) / 13
average /= np.maximum(coverage, .01)
factor = np.clip(1 + .38*(luma-average)/np.maximum(average, .05), .84, 1.16)
factor = np.where(valid > 0, factor, 1)
fur = bpy.data.images.new("Mika Fur Variation", source_width, source_height, float_buffer=True)
fur.colorspace_settings.name = "Non-Color"
fur_pixels = np.ones_like(source_rgba)
fur_pixels[:, :, :3] = (factor * .5)[:, :, None]
fur.pixels.foreach_set(fur_pixels.ravel())
fur.pack()
fur_node = nodes.new("ShaderNodeTexImage")
fur_node.image = fur
relief = nodes.new("ShaderNodeMath")
relief.operation = "MULTIPLY"
links.new(fur_node.outputs["Color"], relief.inputs[0])
relief.inputs[1].default_value = 2
textured = nodes.new("ShaderNodeMixRGB")
textured.blend_type = "MULTIPLY"
textured.inputs[0].default_value = 1
links.new(attrs[0].outputs["Color"], textured.inputs[1])
links.new(relief.outputs[0], textured.inputs[2])
links.new(textured.outputs[0], mix.inputs[1])
links.new(mix.outputs[0], emission.inputs["Color"])
links.new(emission.outputs[0],output.inputs["Surface"])
image = bpy.data.images.new("Mika_SpritePalette",2048,2048,alpha=True)
target = nodes.new("ShaderNodeTexImage")
target.image = image
nodes.active = target
bpy.ops.object.select_all(action="DESELECT")
skin.hide_set(False)
skin.select_set(True)
bpy.context.view_layer.objects.active = skin
scene = bpy.context.scene
scene.render.engine = "CYCLES"
scene.cycles.samples = 1
# Bake in bind pose to keep the UV projection independent of animation.
rig.data.pose_position = "REST"
bpy.ops.object.bake(type="EMIT", margin=12)
rig.data.pose_position = "POSE"
image.filepath_raw = str(folder/"mika-basecolor.png")
image.file_format = "PNG"
image.save()
image.pack()
links.new(base.outputs[0],output.inputs["Surface"])
links.new(target.outputs["Color"],base.inputs["Base Color"])
for node in nodes:
    if node.type == "NORMAL_MAP":
        node.inputs["Strength"].default_value = .18

bpy.ops.wm.save_as_mainfile(filepath=str(folder/"mika-rig.blend"))
