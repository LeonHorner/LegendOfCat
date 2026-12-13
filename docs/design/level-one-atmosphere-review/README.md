# Golden River finish screen

`finish-records.jpg` shows the Golden River finish menu with saved records, as described in [Level 1 atmosphere](../level-one-atmosphere.md). It is an actual Windows development-player screenshot at 1280×720. The preview starts a few course units before the real exit and walks through it, so the sub-second time belongs to this focused preview and is not a measured player run. On the first completion both records are new. The menu offers Play again and Main menu; a checkpoint retry is not offered after the finish.

Reproduce with the pinned Unity `BuildGame.BuildPreview` method, then launch the development executable with:

```text
-screen-fullscreen 0 --preview-view level-one-complete --preview-width 1280 --preview-height 720 --preview-capture <absolute-output.png>
```

The preview stores its records in the separate preview data directory (`LeonHorner/LegendOfCat Preview`). Delete `campaign-progress.json` there to capture a first completion again.
