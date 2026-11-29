using FMOD.Studio;
using FMODUnity;
using System;
using System.Collections.Generic;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;

namespace Adri888.Audio
{
    public sealed class FmodAudioBackend : AudioBackend<EventReference,PARAMETER_ID>
    {
        [SerializeField] private string masterBusPath = "bus:/", bgmBusPath = "bus:/BGM", sfxBusPath = "bus:/SFX";
        private Bus masterBus, bgmBus, sfxBus;
        private EventInstance bgmInstance;

        [SerializeField] private Dictionary<string, EventReference> events = new();
        [SerializeField] private Dictionary<string, string> parameters = new();
        private readonly Dictionary<string, PARAMETER_ID> parameterIds = new();

        public override void Initialize()
        {
            masterBus = RuntimeManager.GetBus(masterBusPath);
            bgmBus = RuntimeManager.GetBus(bgmBusPath);
            sfxBus = RuntimeManager.GetBus(sfxBusPath);
        }

        public EventInstance CreateEventInstance(EventReference soundEvent) => RuntimeManager.CreateInstance(soundEvent);
        private void ReleaseEventInstance(EventInstance eventInstance, bool allowFadeOut = false)
        {
            eventInstance.stop(allowFadeOut ? STOP_MODE.ALLOWFADEOUT : STOP_MODE.IMMEDIATE);
            eventInstance.release();
        }

        public override void PlayBGM(EventReference bgmEvent)
        {
            if (bgmInstance.isValid()) ReleaseBGMInstance(true);
            bgmInstance = CreateEventInstance(bgmEvent);
            bgmInstance.start();
        }
        private void ReleaseBGMInstance(bool allowFadeOut = false) => ReleaseEventInstance(bgmInstance, allowFadeOut);

        public override void StopBGM(bool allowFadeOut = false)
        {
            throw new NotImplementedException();
        }

        public override void PlaySfx(EventReference sfxEvent, Vector3 position) => RuntimeManager.PlayOneShot(sfxEvent, position);
        public override void SetParameter(PARAMETER_ID pId, float value) => RuntimeManager.StudioSystem.setParameterByID(pId, value);

        public override void SetMasterVolume(float value) => SetVolumeBus(masterBus, value);
        public override void SetMusicVolume(float value) => SetVolumeBus(bgmBus, value);
        public override void SetSfxVolume(float value) => SetVolumeBus(sfxBus, value);
        private void SetVolumeBus(Bus bus, float value)
        {
            //value = Mathf.Clamp01(value);
            bus.setMute(value == 0f);
            bus.setVolume(value);
        }

        public override PARAMETER_ID ResolveParameter(string name)
        {
            RuntimeManager.StudioSystem.getParameterDescriptionByName(name, out var desc);
            return desc.id;
        }
    }
}