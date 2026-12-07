using Cysharp.Threading.Tasks;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

namespace Adri888
{
    public abstract class Core8 : MonoBehaviour
    {
        [SerializeField] private PrefsManager prefsManager;
        [SerializeField] private Audio.AudioManager8 audioManager;

        public string[] LocaleNames { get; private set; }
        public string CurrentLocaleName => LocalizationSettings.SelectedLocale.LocaleName;
        public Camera MainCamera { get; private set; }
        //[SerializeField] private float duration = 0.6f;
        //[SerializeField] private CameraController cameraController;
        public int CurrentSceneIndex => SceneManager.GetActiveScene().buildIndex;

        async void Start()
        {
            MainCamera = Camera.main;
            prefsManager.LoadPlayerPrefs(audioManager);

            //await UniTask.WhenAll(Init(), LocalizationInit());
            await LocalizationSettings.InitializationOperation.Task.AsUniTask();
            LocaleNames = LocalizationSettings.AvailableLocales.Locales.Select(locale => locale.LocaleName).ToArray();

            if (CurrentSceneIndex == 0) NextScene();
        }

        public void ChangeLocale(string localeName)
        {
            Locale newLocale = LocalizationSettings.AvailableLocales.Locales.FirstOrDefault(l => l.LocaleName == localeName);
            LocalizationSettings.SelectedLocale = newLocale;
        }

        public void LoadScene(int sceneIndex, TransitionMode loadMode = TransitionMode.None)
        {
            switch (loadMode)
            {
                case TransitionMode.None:
                    SceneManager.LoadScene(sceneIndex);
                    break;
                case TransitionMode.SlideRight:
                    throw new NotImplementedException();
            }
        }
        public void ReloadScene() => LoadScene(CurrentSceneIndex);
        public void NextScene() => LoadScene(CurrentSceneIndex + 1);
        public void PreviousScene() => LoadScene(CurrentSceneIndex - 1);

        public async void LoadSceneAsync(int sceneIndex, TransitionMode tMode = TransitionMode.None) => LoadSceneAsync(sceneIndex, tMode, UniTask.Delay(1000));
        public async void LoadSceneAsync(int sceneIndex, TransitionMode tMode, UniTask waitTask)
        {
            bool noTransition = tMode == TransitionMode.None;
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneIndex, noTransition? LoadSceneMode.Single : LoadSceneMode.Additive);
            op.allowSceneActivation = false;
            await UniTask.WhenAll(waitTask, AsyncLoaded());
            op.allowSceneActivation = true;
            //if (!noTransition) StartCoroutine(MakeTransition());

            async UniTask AsyncLoaded()
            {
                while (op.progress < 0.9f)
                    await UniTask.Yield();
            }

            /*IEnumerator MakeTransition()
            {
                Scene oldScene = SceneManager.GetActiveScene(), newScene = SceneManager.GetSceneByBuildIndex(sceneIndex);
                while (!op.isDone)
                    yield return null;

                Time.timeScale = 0f;
                //newScene.GetRootGameObjects().
                switch (tMode)
                {
                    case TransitionMode.SlideRight:
                        yield return cameraController.Slide(Vector3.forward * -10, duration);
                        break;
                }
                SceneManager.SetActiveScene(newScene);
                Time.timeScale = 1f;
                SceneManager.UnloadSceneAsync(oldScene);
            }*/
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#elif !UNITY_WEBGL
        Application.Quit();
#else
        Debug.LogError("No compatible");
#endif
        }

        public abstract bool IsGameplay();

        public enum TransitionMode
        {
            None,
            SlideRight
        }
        public abstract int GetLevelSelector();
    }

    public abstract class Core8<ScenesEnum> : Core8
        where ScenesEnum : struct, Enum
    {
        public void LoadScene(ScenesEnum scenesEnum, TransitionMode loadMode = TransitionMode.None) => base.LoadScene(Convert.ToInt32(scenesEnum), loadMode);
        
        public override bool IsGameplay() => CurrentSceneIndex == 2; //todo
    }
}