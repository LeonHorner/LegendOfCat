# Menu preview inspection

Captured from the actual Unity 6000.3.27f1 Windows preview on 2026-10-23.
These are rendered game views, not concept images. All example versions and release
notes are explicitly simulated; no update was installed or release published.

These PR #31 captures predate movement integration. The build exploration entry
now leads to **Movement lab (prototype) > Enter movement lab**; the historical
`play.png` remains evidence of the earlier menu-only build. See the
[movement prototype](../movement-prototype.md) for the current flow and integration review.

| Capture | Inspection |
|---|---|
| Menu | Painted backdrop, readable panel and honest build exploration entry at 1280 x 720 |
| Settings | Shared settings navigation and unavailable language option |
| Build exploration | Explicitly states that gameplay is not available |
| Update dialog | Download/restart consent, initial Later focus and modal scrim |
| Checking | Busy state disables duplicate requests |
| Available | Explicit download action and simulated release history |
| Downloading | Text percentage and restrained progress bar at 47% |
| Ready | Restart-to-install state; production retains automatic apply after consent |
| Current | No available update; release history remains accessible |
| Failure | Retry and installed-version reassurance |
| Warning | Original settings preservation warning before page content |
| Unsupported | Update action disabled without assuming a desktop executable |
| Portrait | 390 x 844, wrapped title and readable controls |
| Small window with cutout | 640 x 480, simulated 50-pixel side and 25-pixel vertical insets; scrollable content |
| Portrait dialog | Consent and Later remain accessible at 390 x 844 |
| Keyboard focus | Native interactive capture: arrow-key focus and automatic scroll reveal |
| Resizable window | Native maximize/restore inspection after enabling desktop window resizing |
| Initial menu | Native interactive capture before a simulated update was offered |

Interactive inspection also verified keyboard activation with Enter and ordinary
mouse navigation. The final matrix was produced by Preview tools / Capture view
matrix; see [Development](../../development.md#painted-menu-inspection) to reproduce.
The two native captures include window chrome; matrix images are game framebuffer
captures. Preview-only tools, simulation data and the development watermark are not
part of production builds. The source background and generation prompt are recorded
in [ASSETS.md](../../../ASSETS.md#painted-menu-backdrop).

No mobile build, store integration, gameplay, release installation or N-to-N+1
update support is established by these visual inspections. Automated behavioral
checks and both production platform builds run only in final Prepare merge validation.
