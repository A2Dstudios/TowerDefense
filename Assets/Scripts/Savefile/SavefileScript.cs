using System;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;


[Serializable]
public class GameData
{
    public string sceneName;  
    public List<TowerResumen> placedTowers = new List<TowerResumen>();
    public int playerLevel;
    public float playerXp;
    public float nextXp;
    public int round;
    public int bossPathIndex;
    public List<int> pathOrder = new List<int>();
    public List<int> quantities = new List<int>();
}

[Serializable]
public class TowerResumen
{
    public Vector3 position;
    public TowerType tipus;
    public int tier;
}

public class SavefileScript : MonoBehaviour
{
    [SerializeField] private bool _debugLoadAtStart = false;
    [SerializeField] bool autoSave = true;
    private const string SaveFile = "savefile.json";
    private GameData _data = new GameData();
    private GameManager _gameManager;
    [SerializeField] private EnemySpawner _enemySpawner;
    [SerializeField] private TowerPlacer _towerPlacer;
    private TowerMenu _towerMenu;

    private void Awake()
    {
        if (autoSave) _enemySpawner.OnWaveStart += Save;
    }

    private void Start()
    {
        _gameManager = GameManager.Instance;
        _towerMenu = _towerPlacer.GetComponentInChildren<TowerMenu>();
        if (_debugLoadAtStart || MainMenu.LoadRequested)
        {
            MainMenu.LoadRequested = false;
            Load();
        }
    }

    private void OnDisable()
    {
        if (autoSave)
            _enemySpawner.OnWaveStart -= Save;
    }

    private void updateData(int wave)
    {
        _data.sceneName = SceneManager.GetActiveScene().name;
        _data.pathOrder = new List<int>(_enemySpawner._pathOrder);
        _data.playerLevel = _gameManager._playerLVL;
        _data.playerXp = _gameManager._playerXP;
        _data.nextXp = _gameManager._nextLevelXP;
        _data.round = wave;
        _data.bossPathIndex = _enemySpawner._bossPathIndex;
        _data.placedTowers.Clear();
        foreach (TowerBase tb in _towerPlacer.TowerParent.transform.GetComponentsInChildren<TowerBase>())
        {
            _data.placedTowers.Add(new TowerResumen()
            {
                position = tb.transform.position,
                tipus = tb.Type,
                tier = tb.getTier()
            });
        }
        _data.quantities = _towerMenu.TowerQuantities;
    }

    private void applyData()
    {
        _gameManager._playerLVL = _data.playerLevel;
        _gameManager._playerXP = _data.playerXp;
        _gameManager._nextLevelXP = _data.nextXp;
        _towerMenu._savedQuantities = _data.quantities;
        _enemySpawner.LoadState(_data.round, _data.bossPathIndex, _data.pathOrder);
        foreach (TowerBase tb in _towerPlacer.TowerParent.transform.GetComponentsInChildren<TowerBase>())
        {
            Destroy(tb.gameObject);
        }
        foreach (TowerResumen tr in _data.placedTowers)
        {
            int prefabIndex = 0;
            for (int i = 0; i < _gameManager.TowerPrefabs.Length; i++)
            {
                TowerBase tower = _gameManager.TowerPrefabs[i];
                if (tower.TowerType == tr.tipus)
                    prefabIndex = i;
            }
            TowerBase tb = Instantiate(_gameManager.TowerPrefabs[prefabIndex] ,tr.position, Quaternion.Euler(Vector3.zero), _towerPlacer.TowerParent);
            tb.setTier(tr.tier);
        }
        _gameManager.GetXp(0f);
    }

    private string ToJson()
    {
        return JsonUtility.ToJson(_data, true);
    }

    private void FromJson(string json)
    {
        JsonUtility.FromJsonOverwrite(json, _data);
    }

    public void Save(int wave)
    {
        string filepath = GetFilePath();
        updateData(wave);
        try
        {
            File.WriteAllText(filepath, ToJson());
            Debug.Log("Json saved in "+filepath);
        }
        catch (Exception e)
        {
            Debug.LogError($"Error: Could not save {filepath} : {e.Message}");
        }
    }

    public void Load()
    {
        string filepath = GetFilePath();

        if (!File.Exists(filepath))
        {
            Debug.LogWarning("No hay partida guardada en " + filepath);
            return;
        }

        try
        {
            FromJson(File.ReadAllText(filepath));
            Debug.Log("Json loaded from " + filepath);
        }
        catch (Exception e)
        {
            // si el json esta roto no se aplica nada, si no LoadState recibiria datos vacios
            Debug.LogError($"Error: Could not load {filepath} : {e.Message}");
            return;
        }

        applyData();
        Debug.Log("Data loaded into scene");
    }

    public static bool HasSave()
    {
        return File.Exists(GetFilePath());
    }

    // devuelve la escena guardada, o null si no hay partida
    public static string GetSavedScene()
    {
        if (!HasSave()) return null;

        try
        {
            GameData data = JsonUtility.FromJson<GameData>(File.ReadAllText(GetFilePath()));
            return string.IsNullOrEmpty(data.sceneName) ? "Level1" : data.sceneName;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error: Could not read save file : {e.Message}");
            return null;
        }
    }

    private static string GetFilePath()
    {
        return Path.Combine(Application.persistentDataPath, SaveFile);
    }
}
