# Scene and character art update

This branch adds the approved mountain environment and rigged mammoth/squirrel models to Cora's project. It keeps the original gameplay scripts and original scene available. This is an art-review build; it is not a completed gameplay integration.

## Open in Unity

Use Unity **6000.6.10f1** and let the project import its packages and assets.

- Updated scene: `Assets/Scenes/Cora_SunsetDescent_ArtSample.unity`
- Original scene: `Assets/Scenes/MammothAdventure.unity`
- Menu shortcut: **Mammoth > Art Review > Open Updated Scene**

The updated scene contains the approved character models and rig data. Its saved viewpoint is an art-review composition. The inherited gameplay controller still needs to be adapted and tested against the reshaped and extended route; pressing Play is not a substitute for the environment walkthrough.

## What changed

- Reshaped uphill and downhill terrain, with layered mountains, ice, snow, trees, rocks and transitions into the meadow.
- Added an enclosed ice-cave slide and a meadow oasis with meltwater, floating ice and wildlife.
- Refined lighting and fog: the uphill road haze is less luminous, the entrance has a restrained warm rim, and the visible sun appears only near the final meadow.
- Replaced the mammoth and squirrel art with the approved rigged models, including the smaller squirrel rider, matte colors and ivory tusks. Rig/pose data is included; integrated gameplay animation testing remains pending.

## Visual review

The images below compare matching route stages using the same lens and route-relative camera offsets. The new terrain has different heights, bends and length, so these are not identical world-space camera coordinates. The cave is marked as a new environment. Character images are statically positioned gameplay-view previews, not evidence of completed input or collision testing.

| Image | Review focus |
| --- | --- |
| [01 Uphill](images/01_uphill.jpg) | Terrain, ice/snow detail, atmosphere |
| [02 Summit / entrance](images/02_summit.jpg) | New entrance, rock layers, local warm light |
| [03 New ice cave](images/03_cave.jpg) | Added enclosed passage and slide |
| [04 Downhill](images/04_downhill.jpg) | Route descent, forest depth, snow-to-meadow transition |
| [05 Destination](images/05_destination.jpg) | Original camp versus new meadow oasis |
| [06 Uphill game view](images/06_game_uphill.jpg) | Approved duo scale and obstacle visibility |
| [07 Downhill game view](images/07_game_downhill.jpg) | Route readability with characters |
| [08 Character detail](images/08_characters.jpg) | Models, rider proportions and colors |

![Uphill comparison](images/01_uphill.jpg)
![Character detail](images/08_characters.jpg)

## Reproduce the environment review

- **Mammoth > Art Review > Render Route Screenshots** renders 20 sample positions to `ArtReview/Generated/`.
- **Mammoth > Art Review > Record Environment Walkthrough** creates a 2:25, 1280×720, 24 fps environment-only video in that folder. Install FFmpeg and make it available on `PATH`, or set `COLEX_FFMPEG_PATH` to its executable before launching Unity.
- Rendering opens the scene and makes temporary camera/visibility changes. Reopen the saved scene afterward; do not save the temporary capture state.

## Still to do

- Adapt and test movement and follow-camera behavior on the updated terrain.
- Test the camera/gesture input setup, controls, jumps, grabs, collisions, rewards and end-to-end game flow.
- Check the character animation/rig integration during actual play.
- Update the UI; this art pass does not redesign the original UI.

Unity cache folders, older art iterations, local helper scripts and personal absolute paths are not part of this handoff. The draft PR is for review and integration, not a request to merge an already play-tested release.
