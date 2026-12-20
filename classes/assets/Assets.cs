using System.Threading.Tasks;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Audio;
using EXILION.Scenes;

namespace EXILION;

public static class Assets
{
    public static Songs Songs { get; private set; }
    public static Fonts Fonts { get; private set; }
    public static Sprites Sprites { get; private set; }
    public static SoundEffects SoundEffects { get; private set; }
    public static bool AudioAvaible = true;
    public static async Task Load(ContentManager content)
    {
        
        Songs = new();
        Fonts = new();
        Sprites = new();
        SoundEffects = new();

        await Fonts.Load(content);

        try
        {

            await Songs.Load(content);
        }
        catch (NoAudioHardwareException)
        {
            AudioAvaible = false;
            MainLoader.forceCompleteTask();
        }
        
        try
        {

            await SoundEffects.Load(content);
        }
        catch (NoAudioHardwareException)
        {
            AudioAvaible = false;
            MainLoader.forceCompleteTask();
        }
        
        await Sprites.Load(content);

    }
}