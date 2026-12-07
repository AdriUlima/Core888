using UnityEngine;
using Cysharp.Threading.Tasks;
using static Adri888.Adri888Core;
using TransitionMode = Adri888.Core8.TransitionMode;

public abstract class LevelController8 : MonoBehaviour
{
    public abstract void StartLevel(int n);
}

public abstract class LevelController8<LevelSO> : LevelController8
    where LevelSO : ScriptableObject
{
    [SerializeField] private LevelSO[] levels;
    //private PhaseSO[] phases;
    //private int phaseIndex;

    public LevelSO[] GetLevels() => levels;

    public override void StartLevel(int n)
    {
        //phases = levels[n].phases;
        //phaseIndex = 0;
        core.LoadScene(0); //(GetPhaseSO().sceneIndex);
    }

    /*private PhaseSO GetPhaseSO()
    {
        PhaseSO p = phases[phaseIndex];
        gameManager.phaseSO = p;
        uiManager.UpdateSkillsUI();
        return p;
    }*/

    public void PhaseCompleted()
    {
        int sceneIndex = NextSceneIndex(out TransitionMode tMode);
        core.LoadSceneAsync(sceneIndex, tMode, UniTask.Delay(1000));
    }

    private int NextSceneIndex(out TransitionMode tMode)
    {
        //phaseIndex++;
        if (false)//(phaseIndex < phases.Length)
        {
            tMode = TransitionMode.SlideRight;
            return 0; //GetPhaseSO().sceneIndex;
        }
        else
        {
            tMode = TransitionMode.None;
            return core.GetLevelSelector();
        }
    }
}