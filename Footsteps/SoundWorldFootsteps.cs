using System.Numerics;
using Wriggle.Sound;

namespace Wriggle.FootstepSounds;

public static class SoundWorldFootsteps
{
    /// <summary>Loads a folder of floor materials (see the README). Do this once, while the level loads.</summary>
    public static FootstepLibrary LoadFootsteps(this SoundWorld sound, string folder) => new(folder, sound.Solver);

    /// <summary>Plays the listener's own footsteps. Call every frame with that character's <see cref="Footsteps"/>.</summary>
    /// <param name="moved">Tiles actually covered this frame.</param>
    public static void UpdateOwnFootsteps(this SoundWorld sound, Footsteps steps, float dt, Vector2 moved, string material,
        bool airborne = false, bool sneaking = false, float volumeDb = 0f)
    {
        float level = MathF.Pow(10f, volumeDb / 20f);
        steps.Update(dt, moved * WavePhysics.TileMeters, material, airborne, sneaking,
            (clip, gain, rate, _) => sound.PlayAtListener(clip, gain * level, rate));
    }

    /// <summary>Plays another character's footsteps where they are standing. One <see cref="Footsteps"/> per character.</summary>
    /// <param name="moved">Tiles actually covered this frame.</param>
    public static void UpdateFootsteps(this SoundWorld sound, Footsteps steps, float dt, Vector2 position, Vector2 moved, string material,
        bool airborne = false, bool sneaking = false, float volumeDb = 0f)
    {
        float level = MathF.Pow(10f, volumeDb / 20f);
        steps.Update(dt, moved * WavePhysics.TileMeters, material, airborne, sneaking,
            (clip, gain, rate, _) => sound.PlayRaw(clip, position, gain * level, rate));
    }
}
