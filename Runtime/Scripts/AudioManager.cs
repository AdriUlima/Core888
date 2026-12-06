using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Adri888.Audio
{
    public abstract class AudioManager8 : MonoBehaviour
    {
        public int MasterVolume { get; protected set; } = 100;
        public int BgmVolume { get; protected set; } = 100;
        public int SfxVolume { get; protected set; } = 100;

        public abstract void StopBGM();
        public abstract void SetMasterVolume(int value);
        public abstract void SetMusicVolume(int value);
        public abstract void SetSfxVolume(int value);
        protected int SetVolume(string key, int value, Action<float> backendVolume)
        {
            backendVolume(value / 100f);
            PlayerPrefs.SetInt(key, value);
            return value;
        }
    }

    public abstract class AudioManager8<BGMEnum, SFXEnum, ParamEnum, TSound, TParameter> : AudioManager8
        where BGMEnum : struct, Enum where SFXEnum : struct, Enum where ParamEnum : struct, Enum
    {
        [SerializeField] private Dictionary<ParamEnum,string> paramDict;
        private Dictionary<ParamEnum,TParameter> pidDict;
        //[SerializeField] private BGMCatalog<BGMEnum> bgmCatalog;
        [SerializeField] private Dictionary<int, BGMEnum> sceneDict;
        [SerializeField] private Dictionary<BGMEnum,TSound> bgmDict;// => bgmCatalog.bgmDict;
        [SerializeField] private Dictionary<SFXEnum, TSound> sfxDict;
        [SerializeField] private AudioBackend<TSound,TParameter> backend; //FmodAudioBackend

        void Start()
        {
            //todo: validar interface
            backend.Initialize();
            BuildLookup();
        }
        private void BuildLookup()
        {
            BuildLookup(paramDict, ref pidDict, p => backend.ResolveParameter(p.Value));

            static void BuildLookup<K, Vi, Vf>(Dictionary<K, Vi> dictI, ref Dictionary<K, Vf> dictF, Func<KeyValuePair<K, Vi>, Vf> lookupAction)
            {
                dictF = new();
                if (dictI == null || dictI.Count == 0) return;
                foreach (KeyValuePair<K, Vi> p in dictI)
                {
                    Vf v = lookupAction(p);
                    dictF[p.Key] = v;
                }
                foreach (KeyValuePair<K, Vf> aux in dictF)
                    Debug.Log(aux.Key + " " + aux.Value);
            }
        }

        void OnEnable() => SceneManager.sceneLoaded += SceneLoaded;
        void OnDisable()
        {
            SceneManager.sceneLoaded -= SceneLoaded;
            backend.StopBGM();
        }
        private void SceneLoaded(Scene scene, LoadSceneMode loadMode)
        {
            if (sceneDict.TryGetValue(scene.buildIndex, out BGMEnum b)) PlayBGM(b);
        }

        public override void SetMasterVolume(int value) => MasterVolume = SetVolume("vol_master", value, backend.SetMasterVolume);
        public override void SetMusicVolume(int value) => BgmVolume = SetVolume("vol_music", value, backend.SetMusicVolume);
        public override void SetSfxVolume(int value) => SfxVolume = SetVolume("vol_sfx", value, backend.SetSfxVolume);

        public void PlayBGM(BGMEnum bgmEnum) => backend.PlayBGM(GetBgmFromEnum(bgmEnum));
        public void PlaySfx(SFXEnum sfxEnum, Vector3 position) => backend.PlaySfx(GetSfxFromEnum(sfxEnum), position);
        public void SetParameter(ParamEnum paramEnum, float value) => backend.SetParameter(GetParameterFromEnum(paramEnum), value);

        public TSound GetBgmFromEnum(BGMEnum bgmEnum) => bgmDict[bgmEnum];
        public TSound GetSfxFromEnum(SFXEnum sfxEnum) => sfxDict[sfxEnum];
        public TParameter GetParameterFromEnum(ParamEnum paramEnum) => pidDict[paramEnum];

        public override void StopBGM()
        {
            backend.StopBGM();
        }
    }
}