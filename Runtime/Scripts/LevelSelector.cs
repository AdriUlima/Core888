using UnityEngine;
using UnityEngine.UIElements;
using static Adri888.Adri888Core;

public abstract class LevelSelector : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    protected VisualElement levelList;

    void Start()
    {
        VisualElement root = uiDocument.rootVisualElement;
        levelList = root.Q<VisualElement>("levels");
        SetupLevels();
    }
    protected abstract void SetupLevels();

    protected void PlayLevel(int n) => gameManager.StartLevel(n);
}

public class LevelSelector<LevelSO> : LevelSelector
    where LevelSO : ScriptableObject
{
    protected override void SetupLevels()
    {
        LevelSO[] levels = null; //gameManager.GetLevels();
        for (int i = 0; i < levels.Length; i++)
        {
            int index = i;
            LevelSO level = levels[i];
            levelList.Add(CreateLevelCard(index, level));
        }

        VisualElement CreateLevelCard(int i, LevelSO level)
        {
            VisualElement buttonLevel = new();
            buttonLevel.AddToClassList("buttonLevel");

            Button button = new()
            {
                text = (i + 1).ToString()
            };
            Label label = new()
            {
                text = "todo" //level.levelName
            };
            label.AddToClassList("text_white");

            button.clicked += () => PlayLevel(i);

            buttonLevel.Add(button);
            buttonLevel.Add(label);
            return buttonLevel;
        }
    }
}