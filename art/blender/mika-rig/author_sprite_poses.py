"""Reconstruct the original sprite keys, then build interpolated review clips."""
import math
from pathlib import Path

import bpy
from mathutils import Quaternion, Vector

OUT = Path(__file__).resolve().parent
FEET = ("Front.L", "Front.R", "Hind.L", "Hind.R")
# Body height, pelvis/chest tilt, head yaw, tail base bend, and four paw
# offsets (forward, up). Positive body tilt raises the front of the cat.
KEYS = {
    0: (-.026, 0, 0, 0, -1.38, ((.034,0),(-.021,0),(.043,0),(-.039,0))),
    1: (-.026, 0, 0, 0, -1.16, ((.034,0),(-.021,0),(.043,0),(-.039,0))),
    2: (-.027, 0, 0, -.13, -1.49, ((.034,0),(-.021,0),(.043,0),(-.039,0))),
    3: (-.026, 0, 0, .05, -1.36, ((.034,0),(-.021,0),(.043,0),(-.039,0))),
    4: (-.029, -.04, -.08, 0, -1.10, ((.121,.005),(-.030,0),(-.139,.038),(-.091,.062))),
    5: (-.054, -.31, .03, 0, -1.32, ((-.075,.027),(-.020,0),(.105,.015),(.067,.037))),
    6: (-.058, -.18, .30, 0, -1.50, ((.024,.105),(.01,.077),(.046,0),(-.02,.008))),
    7: (.008, -.11, -.18, 0, -1.12, ((.144,.076),(.112,.092),(-.145,.070),(-.116,.092))),
    8: (-.028, 0, .03, -1.23, -1.40, ((.034,0),(-.021,0),(.043,0),(-.039,0))),
    9: (-.031, .03, 0, .02, -1.39, ((.064,.025),(0,0),(0,0),(-.01,0))),
    10: (-.038, .51, .12, 0, -1.32, ((.026,.208),(.057,.183),(.028,0),(.067,.008))),
    11: (-.037, -.30, .02, 0, -1.26, ((.096,.012),(.078,.022),(.013,.11),(.026,.091))),
    12: (-.053, -.22, .04, 0, -1.33, ((.083,0),(.049,0),(.067,0),(.009,0))),
    13: (-.033, .01, .03, 0, -1.38, ((.037,0),(.021,0),(.015,0),(0,0))),
    14: (-.026, 0, 0, 0, -1.34, ((.034,0),(-.021,0),(.043,0),(-.039,0))),
    15: (-.025, .01, .02, 0, -1.02, ((.034,0),(-.021,0),(.043,0),(-.039,0))),
    16: (-.045, .08, .10, 0, -1.35, ((.015,.104),(.006,.088),(.055,.052),(.035,.067))),
    17: (-.036, .32, .13, 0, -1.34, ((.050,.185),(.035,.166),(.016,.034),(.034,.049))),
    18: (-.040, -.08, .12, 0, -1.25, ((.077,.027),(.059,.039),(.047,.087),(.057,.065))),
    19: (-.036, -.16, .08, 0, -1.26, ((.092,.006),(.078,.019),(.050,.052),(.035,.061))),
    20: (-.043, -.16, .06, 0, -1.36, ((.068,0),(.032,0),(.058,0),(-.006,0))),
}
SEQUENCES = {
    "SpriteIdle": (0,1,2,3,14,15,0),
    "SpriteRun": (4,5,6,7,4),
    "SpriteTurn": (8,9),
    "SpriteFlight": (10,17,16,18,11,19),
    "SpriteLanding": (12,20,13,0),
}


# Paw pitch is independent of lift. A trailing hind paw points down while
# a reaching forepaw opens towards the next contact.
PAW_PITCH = {
    4: (0, 0, .78, .67),
    5: (.45, 0, .23, .33),
    6: (.94, .81, 0, .18),
    7: (.12, .16, .92, .78),
    10: (1.15, 1.06, 0, .14),
    11: (.14, .18, .70, .62),
    16: (.88, .80, .60, .54),
    17: (1.08, .98, .56, .52),
    18: (.20, .23, .66, .55),
    19: (.08, .13, .51, .44),
}


# As the body extends, the bend travels away from the tail base.
TAIL_CURL = {
    2: (-.11,.06,.20,.13),
    4: (-.04,.08,.16,.10),
    5: (-.11,.01,.17,.14),
    6: (-.15,-.08,.04,.14),
    7: (-.14,-.16,-.05,.03),
    10: (-.08,.15,.26,.13),
    11: (-.14,-.12,.06,.13),
    15: (.04,.09,.15,.18),
    16: (-.12,-.05,.07,.15),
    17: (-.08,.12,.23,.14),
    18: (-.17,-.11,.06,.14),
    19: (-.15,-.09,.08,.14),
}


def apply_key(rig, index, soles):
    height, pitch, chest, yaw, tail, paws = KEYS[index]
    bones = rig.pose.bones
    for bone in bones:
        bone.location = (0,0,0)
        bone.rotation_quaternion = (1,0,0,0)
        bone.scale = (1,1,1)

    def move(name, xyz):
        bone = bones[name]
        bone.location = bone.bone.matrix_local.to_3x3().inverted() @ Vector(xyz)

    def turn(name, angle, axis=(0,1,0)):
        bone = bones[name]
        local = bone.bone.matrix_local.to_3x3().inverted() @ Vector(axis)
        bone.rotation_quaternion @= Quaternion(local, angle)

    move("Pelvis", (0,0,height))
    turn("Pelvis", -pitch)
    turn("Spine", -chest*.65)
    turn("Chest", -chest*.35)
    turn("Neck", -.25, (0,0,1))
    turn("Head", -.85+yaw, (0,0,1))
    turn("Head", pitch*.3)
    turn("Tail.1", tail+pitch)
    curl = TAIL_CURL.get(index, (.04,.22,.30,.17))
    for segment, bend in enumerate(curl, 2):
        turn(f"Tail.{segment}", bend)
    for foot, (x,z), angle in zip(FEET, paws, PAW_PITCH.get(index, (0,0,0,0))):
        move("CTRL_"+foot, (x,0,z+soles[foot]))
        turn("CTRL_"+foot, angle)

    bpy.context.view_layer.update()
    # Keep contact keys on the floor. If a straight leg cannot reach its
    # planted target, yield at the pelvis before clamping airborne targets.
    drop = 0.0
    for foot, (_, lift) in zip(FEET, paws):
        if lift != 0:
            continue
        upper, lower, ctrl = (bones[foot+".Upper"], bones[foot+".Lower"], bones["CTRL_"+foot])
        reach = .989*(upper.bone.length+lower.bone.length)
        delta = upper.head - ctrl.head
        vertical = math.sqrt(max(0, reach**2 - delta.xy.length_squared))
        drop = max(drop, delta.z-vertical)
    if drop > 0:
        move("Pelvis", (0,0,height-drop))
        bpy.context.view_layer.update()

    for foot in FEET:
        upper, lower, ctrl = (bones[foot+".Upper"], bones[foot+".Lower"], bones["CTRL_"+foot])
        reach = .989*(upper.bone.length+lower.bone.length)
        vector = ctrl.head-upper.head
        if vector.length > reach:
            target = upper.head + vector.normalized()*reach
            move(ctrl.name, target-ctrl.bone.head_local)


def write_action(rig, name, frames, soles, interpolation):
    rig.animation_data.action = None
    for track in list(rig.animation_data.nla_tracks):
        if track.name == name:
            rig.animation_data.nla_tracks.remove(track)
    old = bpy.data.actions.get(name)
    if old:
        bpy.data.actions.remove(old)
    action = bpy.data.actions.new(name)
    action.use_fake_user = True
    rig.animation_data.action = action
    for frame, index in frames:
        apply_key(rig, index, soles)
        for bone in rig.pose.bones:
            if bone.bone.use_deform or bone.name.startswith("CTRL_"):
                bone.keyframe_insert("location", frame=frame, group=bone.name)
                bone.keyframe_insert("rotation_quaternion", frame=frame, group=bone.name)
    for layer in action.layers:
        for strip in layer.strips:
            for bag in strip.channelbags:
                for curve in bag.fcurves:
                    for key in curve.keyframe_points:
                        key.interpolation = interpolation
                        if interpolation == "BEZIER":
                            key.handle_left_type = key.handle_right_type = "AUTO_CLAMPED"
    return action


if __name__ == "__main__":
    import json
    import sys

    bpy.ops.wm.open_mainfile(filepath=str(OUT/"mika-rig.blend"))
    rig = bpy.data.objects["Mika_Rig"]
    scene = bpy.context.scene
    report = json.loads((OUT/"rig-report.json").read_text())
    # First preserve each original drawing as its own indexed pose.
    write_action(rig, "SpriteReferenceKeys", [(1+i,i) for i in KEYS],
                 report["sole_offsets"], "CONSTANT")
    # Review the isolated keys before generating the in-between sequences.
    if "--interpolate" in sys.argv:
        for name, sequence in SEQUENCES.items():
            step = 3 if name == "SpriteRun" else 4
            write_action(rig, name, [(1+i*step,key) for i,key in enumerate(sequence)],
                         report["sole_offsets"], "BEZIER")
    report["actions"]["SpriteReferenceKeys"] = 20
    if "--interpolate" in sys.argv:
        report["actions"].update({
            name: (len(sequence)-1)*(3 if name == "SpriteRun" else 4)
            for name,sequence in SEQUENCES.items()
        })
    (OUT/"rig-report.json").write_text(json.dumps(report, indent=2)+"\n")
    rig.animation_data.action = bpy.data.actions["SpriteReferenceKeys"]
    scene.frame_start, scene.frame_end = 1, 21
    scene.frame_set(1)
    bpy.ops.wm.save_as_mainfile(filepath=str(OUT/"mika-rig.blend"))
