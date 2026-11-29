using UnityEngine;

namespace Adri888.Audio
{
    public abstract class AudioBackend : MonoBehaviour
    {
        public abstract void Initialize();
        public abstract void StopBGM(bool allowFadeOut = false);

        public abstract void SetMasterVolume(float value);
        public abstract void SetMusicVolume(float value);
        public abstract void SetSfxVolume(float value);
    }

    public abstract class AudioBackend<TSound,TParameter> : AudioBackend
    {
        public abstract void PlayBGM(TSound sound);
        public abstract void PlaySfx(TSound sound, Vector3 position);

        public abstract TParameter ResolveParameter(string name);
        public abstract void SetParameter(TParameter parameter, float value);
    }
}