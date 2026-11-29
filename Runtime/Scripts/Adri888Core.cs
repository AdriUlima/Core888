namespace Adri888
{
    using Audio;

    public static class Adri888Core
    {
#pragma warning disable IDE1006 // Estilos de nombres
        public static CoreCore core { get; private set; }
        public static GameManager gameManager { get; private set; }
        public static InputManager inputManager { get; private set; }
        public static CoreAudioManager audioManager { get; private set; }
        public static UIManager uiManager { get; private set; }
        public static PrefsManager prefsManager { get; private set; }
#pragma warning restore IDE1006 // Estilos de nombres

        public static bool Init(CoreCore c, GameManager gm, InputManager im, CoreAudioManager am, UIManager um, PrefsManager pm)
        {
            if (core != null) return false;
            core = c;
            gameManager = gm;
            inputManager = im;
            audioManager = am;
            uiManager = um;
            prefsManager = pm;
            return true;
        }
    }

    public static class Adri888Core_Core<Core>
        where Core : CoreCore
    {
        public static Core core { get; private set; }
    }
    public static class Adri888Core_Audio<AudioManager>
        where AudioManager : CoreAudioManager
    {
        public static AudioManager audioManager { get; private set; }
    }
}