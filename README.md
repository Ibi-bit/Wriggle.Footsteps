# Wriggle.Footsteps

Footstep sounds for 2D games, played through [Wriggle.Sound](https://github.com/Ibi-bit/Wriggle.Sound), which it needs.

[![Video: walking and running across four floor materials, and another character heard through a wall](media/footsteps.png)](media/footsteps.mp4)

▶ [Watch with sound](media/footsteps.mp4): walking and running across four floor materials, and another character heard through a wall.

In the Raylib scene template, build with `-p:UseWriggleSound=true -p:UseWriggleFootsteps=true`. Elsewhere, add both repositories as Git submodules next to each other and reference `Wriggle.Footsteps.csproj`.

Modelled on [Presence Footsteps](https://github.com/Sollace/Presence-Footsteps): steps fire on distance covered, with walk and run takes, a scuff on stopping or turning back, a double hit on landing and a little random pitch and volume.

```csharp
using Wriggle.FootstepSounds;

// OnEnter
_floors = _sound.LoadFootsteps(Path.Combine(AppContext.BaseDirectory, "Content/audio/footsteps"));
_mine   = new Footsteps(_floors);
_theirs = new Footsteps(_floors);   // one per character

// Update (positions and movement in tiles)
_sound.UpdateOwnFootsteps(_mine, dt, player.Moved, "wood", airborne: player.InAir, sneaking: player.Sneaking);
_sound.UpdateFootsteps(_theirs, dt, npc.TilePosition, npc.Moved, "concrete");
```

Recordings for `concrete`, `grass`, `gravel`, `lino`, `marble`, `rug`, `squeakywood` and `wood` are included and copied to `Content/audio/footsteps/` in your build output. They are from Presence Footsteps, included with permission, under PolyForm Shield 1.0.0 (see [`footsteps/LICENSE.md`](footsteps/LICENSE.md)); keep that file with them if you redistribute them.

To add your own, a floor material is a folder of audio files, named by event:

```
Content/audio/footsteps/
  wood/   wood_walk1.ogg  wood_walk2.ogg  wood_run1.ogg  wood_wander1.ogg ...
  gravel/ gravel_walk1.ogg ...  gravel_land1.ogg ...
```

Only `_walk` is required. `_run`, `_wander` (scuff) and `_land` are optional.
