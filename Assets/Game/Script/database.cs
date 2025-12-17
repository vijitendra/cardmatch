using GameMatchCard;
using SimpleJSON;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class database : MonoBehaviour
{
    public static database _instance;

    public static Action actionOnLoadData;
    public static Action<int, int,bool> actionOnCreateData;
    public  List<SaveLevelData> savedLevelData = new List<SaveLevelData>();

    public enum SaveDataType { saveInLocal, saveInResources }
    public SaveDataType saveDataType;
    public Transform levelholder;

    public void Awake()
    {
        _instance=this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnLoadData();
    }

    private void OnEnable()
    {
        actionOnLoadData += OnLoadData;
        actionOnCreateData += CreateJsonByLevel;
    }

    private void OnDisable()
    {
        actionOnLoadData -= OnLoadData;
        actionOnCreateData -= CreateJsonByLevel;
    }

    private void OnLoadData()
    {
        string jsonData = "";
        string filepath = Application.persistentDataPath + ".json";

        if (File.Exists(filepath))
        {
            if (saveDataType == SaveDataType.saveInResources)
            {
                TextAsset jsonFile = Resources.Load<TextAsset>("SaveLevelData");
            }
            else if (saveDataType == SaveDataType.saveInLocal)
            {
                filepath = Application.persistentDataPath + ".json";
                jsonData = File.ReadAllText(filepath);
            }

            var data = JSON.Parse(jsonData);
            Debug.Log(data);

            if (!string.IsNullOrEmpty(data.ToString()))
            {
                GameData saveLevel = JsonUtility.FromJson<GameData>(data.ToString());


               for (int i = 0; i < saveLevel.levels.Length; i++)
                    {

                    SaveLevelData level = new SaveLevelData();
                    level.levelIndex = saveLevel.levels[i].levelIndex;
                    level.isFinish = saveLevel.levels[i].isFinish;
                    level.score = saveLevel.levels[i].score;

                    savedLevelData.Add(level);

                }

                GameControl.Instance.currentLevelIndex= savedLevelData.Last().levelIndex+1;

                for (int i = 0;i < levelholder.transform.childCount; i++)
                {
                    if(i== savedLevelData.Last().levelIndex+1)
                    {
                        levelholder.transform.GetChild(i).gameObject.SetActive(true);
                        GameControl.Instance.levels = levelholder.transform.GetChild(i);
                    }
                    else
                    {
                        levelholder.transform.GetChild(i).gameObject.SetActive(false);

                    }

                }

                foreach (Transform item in GameControl.Instance.levels)
                {
                    GameControl.Instance.cards.Add(item.GetComponent<Card>());
                }
            }

        }
        else
        {
            foreach (Transform item in GameControl.Instance.levels)
            {
               GameControl.Instance.cards.Add(item.GetComponent<Card>());
            }

              GameControl.Instance.currentLevelIndex = 0;
        }
    }

    

    private void CreateJsonByLevel(int levelindex, int score, bool isFinish)
    {
        string filepath;
        if (savedLevelData.Exists(x => x.levelIndex == levelindex))
        {
            var currentLevel = savedLevelData.Find(x => x.levelIndex == levelindex);

            if (isFinish)
                currentLevel.isFinish = isFinish;
        }
        else
        {
            SaveLevelData newlevel = new SaveLevelData();
            newlevel.levelIndex = levelindex;
            newlevel.score = score;
            newlevel.isFinish = isFinish;

            savedLevelData.Add(newlevel);
        }

        GameData gameData = new GameData
        {
            gameName = "MatchCard",
            levels = savedLevelData.ToArray(),
            coins = 0,
        };

        string json = JsonUtility.ToJson(gameData);
        if (saveDataType == SaveDataType.saveInResources)
        {
            filepath = "/Resources/SaveLevelData.json";
            File.WriteAllText(Application.dataPath + filepath, json);
        }
        else if (saveDataType == SaveDataType.saveInLocal)
        {
            filepath = Application.persistentDataPath + ".json";
            File.WriteAllText(filepath, json);
            Debug.Log($"{"path of data"} {filepath}");
        }
    }
}

[Serializable]
public class SaveLevelData
{
    public int levelIndex;
    public int score;
    public bool isFinish;
  
}


[Serializable]
public class GameData
{
    public string gameName;
    public int coins;
    public SaveLevelData[] levels;
}
