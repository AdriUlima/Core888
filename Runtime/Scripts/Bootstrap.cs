using UnityEngine;

namespace Adri888
{
    using Audio; using Gameplay;

    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private Core8 _core;
        [SerializeField] private GameManager8 _game;
        [SerializeField] private InputManager _input;
        [SerializeField] private AudioManager8 _audio;
        [SerializeField] private UIManager _ui;
        [SerializeField] private PrefsManager _prefs;
        [SerializeField] private GameObject eventSystem;

        void Awake()
        {
            if (!Adri888Core.Init(_core, _game, _input, _audio, _ui, _prefs))
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);
        }
        void Start() => eventSystem.SetActive(true);
    }
}