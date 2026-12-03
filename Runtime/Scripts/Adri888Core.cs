namespace Adri888
{
    using Audio; using Gameplay;

    public static class Adri888Core
    {
#pragma warning disable IDE1006 // Estilos de nombres
        public static Core8 core { get; private set; }
        public static GameManager8 gameManager { get; private set; }
        public static InputManager inputManager { get; private set; }
        public static AudioManager8 audioManager { get; private set; }
        public static UIManager uiManager { get; private set; }
        public static PrefsManager prefsManager { get; private set; }
#pragma warning restore IDE1006 // Estilos de nombres

        public static bool Init(Core8 c, GameManager8 gm, InputManager im, AudioManager8 am, UIManager um, PrefsManager pm)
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
        where Core : Core8
    {
        public static Core core { get; private set; }
    }
    public static class Adri888Core_Audio<AudioManager>
        where AudioManager : AudioManager8
    {
        public static AudioManager audioManager { get; private set; }
    }
}