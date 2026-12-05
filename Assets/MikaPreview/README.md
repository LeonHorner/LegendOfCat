# Mika in Level One

From the game menu, open Level One. In the Unity Editor, **Tools → Play Mika
in Level One** opens it directly for review.

The model uses the existing sprite presentation's ground anchor and follows
the controller's movement direction. Water recovery controls visibility
through the original sprite renderer. The model follows the same pose state as the sprite, including turns, takeoff,
the tucked apex, descent, pre-contact reach and landing. Turns use the Stop
clip with a short yaw change. Pre-contact reach uses the final Fall pose.

The editable rig and walk/idle authoring script are in
`art/blender/mika-rig/`. See ASSETS.md for provenance. Further animation
variants and transitions are tracked in issue #78.

`author_sprite_poses.py` stores the 21 reconstructed drawings in
`SpriteReferenceKeys`. After checking the discrete poses, run it with
`-- --interpolate` to author the idle, run, turn, flight and landing sequences.
Run `export_verify.py` and copy the resulting FBX into the Unity Resources
folder. The run samples the existing distance phase. Flight follows the
existing sprite pose decisions with a continuous phase between the keys.

For visual comparison, open the rig in Blender and run
`render_flat_review.py`. It renders the 21 source keys and the interpolated
display frames as transparent, orthographic, unlit images in
`/tmp/mika-flat-review`. Run `compare_flat_review.py output.jpg` to pair the
source drawings with the rendered keys. Inspect paw separation, silhouette,
and coat values in those 2D images before accepting a revision.
