"""Render orthographic, unlit 2D review images from the open rig."""
import bpy
from mathutils import Vector
from pathlib import Path
out=Path('/tmp/mika-flat-review')
out.mkdir(exist_ok=True)
scene=bpy.context.scene
scene.render.engine='CYCLES'
scene.cycles.samples=4
scene.render.film_transparent=True
scene.render.image_settings.color_mode='RGBA'
scene.view_settings.view_transform='Standard'
scene.render.resolution_x=362
scene.render.resolution_y=272
scene.render.resolution_percentage=100
rig=bpy.data.objects['Mika_Rig']
rig.animation_data.action=bpy.data.actions['SpriteReferenceKeys']
skin=bpy.data.objects['Mika_Skin']
for ob in scene.objects:
    if ob.type=='MESH' and ob!=skin: ob.hide_render=True
tree=skin.data.materials[0].node_tree
base=next(n for n in tree.nodes if n.type=='BSDF_PRINCIPLED')
emission=tree.nodes.new('ShaderNodeEmission')
tree.links.new(base.inputs['Base Color'].links[0].from_socket,emission.inputs['Color'])
tree.links.new(emission.outputs[0],next(n for n in tree.nodes if n.type=='OUTPUT_MATERIAL').inputs['Surface'])
camera=scene.camera
camera.location=(-.07,-2,.24)
camera.rotation_euler=(Vector((-.07,0,.24))-camera.location).to_track_quat('-Z','Y').to_euler()
camera.data.ortho_scale=.82
for index in range(21):
    scene.frame_set(index+1)
    scene.render.filepath=str(out/f'{index:02}.png')
    bpy.ops.render.render(write_still=True)

# Include every interpolated display frame for inspecting motion between keys.
for name in ("SpriteIdle", "SpriteRun", "SpriteTurn", "SpriteFlight", "SpriteLanding"):
    action = bpy.data.actions.get(name)
    if action is None:
        continue
    rig.animation_data.action = action
    for frame in range(1, round(action.frame_range[1]) + 1):
        scene.frame_set(frame)
        scene.render.filepath = str(out / f"{name}-{frame:02}.png")
        bpy.ops.render.render(write_still=True)
