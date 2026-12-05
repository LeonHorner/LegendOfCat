"""Render flat turnarounds or two-angle clip frames from the open Mika rig.

Run Blender with the rig file and this script, then pass an output directory
and either "angles" or the exact action name after --.
"""
from math import cos, sin, tau
from pathlib import Path
import sys

import bpy
from mathutils import Vector

output, review = sys.argv[sys.argv.index("--") + 1:]
output = Path(output)
output.mkdir(parents=True, exist_ok=True)
scene = bpy.context.scene
rig = bpy.data.objects["Mika_Rig"]
skin = bpy.data.objects["Mika_Skin"]
scene.render.engine = "CYCLES"
scene.cycles.samples = 4
scene.cycles.use_denoising = False
scene.render.film_transparent = True
scene.render.resolution_percentage = 100
scene.view_settings.view_transform = "Standard"
camera = scene.camera
target = Vector((-.05, 0, .225))
camera.data.ortho_scale = .83

for obj in scene.objects:
    if obj.type == "MESH" and obj != skin:
        obj.hide_render = True

# Match the unlit game material using the baked base color.
material = skin.data.materials[0].node_tree
base = next(node for node in material.nodes if node.type == "BSDF_PRINCIPLED")
surface = next(node for node in material.nodes if node.type == "OUTPUT_MATERIAL")
emission = material.nodes.new("ShaderNodeEmission")
material.links.new(base.inputs["Base Color"].links[0].from_socket, emission.inputs["Color"])
material.links.new(emission.outputs[0], surface.inputs["Surface"])


def render(name, angle, elevation):
    camera.location = target + Vector((2*sin(angle), -2*cos(angle), elevation))
    camera.rotation_euler = (target-camera.location).to_track_quat("-Z", "Y").to_euler()
    scene.render.filepath = str(output / f"{name}.png")
    bpy.ops.render.render(write_still=True)


if review == "angles":
    rig.animation_data.action = bpy.data.actions["SpriteReferenceKeys"]
    scene.frame_set(1)
    scene.render.resolution_x, scene.render.resolution_y = 640, 400
    for step in range(16):
        render(f"flat-{step:02}", step*tau/16, .05)
else:
    action = bpy.data.actions[review]
    rig.animation_data.action = action
    scene.render.resolution_x, scene.render.resolution_y = 384, 288
    if review == "SpriteFlight":
        target.z = .285
        camera.data.ortho_scale = .98
    for frame in range(1, round(action.frame_range[1])+1):
        scene.frame_set(frame)
        render(f"{review}-{frame:02}", 0, 0)
        render(f"{review}-oblique-{frame:02}", tau/8, .20)
