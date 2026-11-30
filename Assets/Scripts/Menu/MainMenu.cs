using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// menu principal: nivel 1, nivel 2, cargar partida y salir
public class MainMenu : MonoBehaviour
{
    // lo lee SavefileScript en el Start del nivel para saber si tiene que cargar el json
    public static bool LoadRequested;

    [Header("Escenas")]
    [SerializeField] private string _level1Scene = "Level1";
    [SerializeField] private string _level2Scene = "Level2";

    [Header("Botones")]
    [SerializeField] private Button _level1Button;
    [SerializeField] private Button _level2Button;
    [SerializeField] private Button _loadButton;
    [SerializeField] private Button _quitButton;

    [Header("Deco")]
    [SerializeField] private float _radialSpeed;
    [SerializeField] private RectTransform _radial;

    private void Start()
    {
        Time.timeScale = 1f;

        _level1Button.onClick.AddListener(StartLevel1);
        _level2Button.onClick.AddListener(StartLevel2);
        _loadButton.onClick.AddListener(LoadGame);
        _quitButton.onClick.AddListener(Quit);

        _loadButton.interactable = SavefileScript.HasSave();
    }

    private void OnDestroy()
    {
        _level1Button.onClick.RemoveListener(StartLevel1);
        _level2Button.onClick.RemoveListener(StartLevel2);
        _loadButton.onClick.RemoveListener(LoadGame);
        _quitButton.onClick.RemoveListener(Quit);
    }

    private void StartLevel1()
    {
        StartNewGame(_level1Scene);
    }

    private void StartLevel2()
    {
        StartNewGame(_level2Scene);
    }

    private void StartNewGame(string scene)
    {
        LoadRequested = false;
        SceneManager.LoadScene(scene);
    }

    private void LoadGame()
    {
        string scene = SavefileScript.GetSavedScene();
        if (scene == null) return;

        LoadRequested = true;
        SceneManager.LoadScene(scene);
    }

    private void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void Update()
    {
        _radial.eulerAngles += Vector3.forward * _radialSpeed * Time.deltaTime;
    }
}
