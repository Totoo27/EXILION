namespace EXILION;

using Microsoft.Xna.Framework.Audio;
public static class SFX
{
    
    private static bool enabled = true;
    public static bool IsEnabled => enabled;

    public static void Play(SoundEffect? sound, float pitch = 0f)
    {
        if (sound == null) return;
        if(!Assets.AudioAvaible) return;
        if(!enabled) return;

        sound?.Play(1f, pitch, 0f);
    }

    public static void toggle()
    {
        if(!Assets.AudioAvaible) return;
        enabled = !enabled;
    }

}
