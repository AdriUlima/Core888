using UnityEngine;
using UnityEngine.SceneManagement;

namespace Adri888.Gameplay
{
    public abstract class GameManager8 : MonoBehaviour
    {
        [SerializeField] protected LevelController8 levelController;
        /*public const float RayLength = 0.5f;
        //[SerializeField] private CameraController cameraController;
        public enum SelectionTarget
        {
            None,
            Ripper,
            Limb
        }
        [HideInInspector] public SelectionTarget selectionTarget;
        private bool isRestarting;*/

        protected void Start() => SceneManager.sceneLoaded += SceneLoaded;
        protected void OnDestroy() => SceneManager.sceneLoaded -= SceneLoaded;
        private void SceneLoaded(Scene scene, LoadSceneMode loadMode)
        {
            bool isGameplay = IsGameplay();
            gameObject.SetActive(isGameplay);
            Time.timeScale = 1f;
            if (isGameplay) GameplayLoaded();

            //LoadLevelData(scene.buildIndex - Core.MenusIndex - 1);
            //uiManager.UpdateSkillsUI();
            //isRestarting = false;
            //uiManager.UpdateHealth(HP, MaxHP);
        }

        public abstract bool IsGameplay();
        protected abstract void GameplayLoaded();

        /*public void RestartLevel() => core.ReloadScene();

        public void OnUpdate()
        {
            //cameraController.ControllerUpdate();
            /*if (inputManager.Pause)
            {
                bool isPaused = Time.timeScale == 0f;
                Time.timeScale = isPaused? 1f : 0f;
                //PauseMenu.instance.TogglePauseMenu();
            }
            bool[] _numbers = { inputManager._1, inputManager._2, inputManager._3, inputManager._4, inputManager._5 };
            for (int i = 0; i < _numbers.Length; i++)
            {
                //if (_numbers[i] && phaseSO != null && phaseSO.unlockedSkills[i]) uiManager.SelectButton(i);
            }
            if (inputManager.Deselect)
            {
                selectedSkill = -1;
                //cameraController target = null
                OnAA();
                uiManager.ClearUI();
            }
        }*/

        public void StartLevel(int n) => levelController.StartLevel(n);
        //public void PhaseCompleted() => levelController.PhaseCompleted();
        //public void ExitLevel() => core.LoadScene(SceneTypes.Menu);*/
    }
}