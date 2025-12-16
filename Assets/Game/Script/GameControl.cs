using GameMatchCard;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameControl : MonoBehaviour
{
    public static GameControl Instance;

    public List<Card> cards= new List<Card>();
    public List<Card> selectedcard = new List<Card>();

    [Header("Level")]
    public int clickCount;
    public bool isDoubletap;
    public Transform levels;
    [SerializeField] private int currentLevelIndex;
    [SerializeField] private int nextLevelIndex;


    [Header("Header")]
    public int score;
    [SerializeField] private TMP_Text score_txt;

    [Header("AudioControl")]
    public AudioClip matchAudio;
    public AudioClip misAudio;
    public AudioSource audioSource;

    [Header("GameOver")]
    public RectTransform gameoverScreen;

    private void Awake()
    {
        Instance = this;
    }

    public void Start()
    {
        foreach (Transform item in levels)
        {
            cards.Add(item.GetComponent<Card>());
        }

        currentLevelIndex = 0;
    }

    public void CheckMatchCard()
    {
        if (selectedcard.Count > 1)
        {
            if (selectedcard[0].name == selectedcard[1].name)
            {
                selectedcard[0].cardtexture.enabled=false;
                selectedcard[1].cardtexture.enabled = false;

                cards.Remove(selectedcard[0]);
                cards.Remove(selectedcard[1]);

                selectedcard.Clear();

                score += 10;
                score_txt.text = $"{"Score: "} {score.ToString()}";
                PlayerPrefs.SetInt("score", score);

                audioSource.clip = matchAudio;
                audioSource.Play();

                if (cards.Count <= 0)
                {
                   Invoke("OnFinishLevel",0.3f);
                }
            }
            else
            {
                selectedcard.Clear();
                audioSource.clip = misAudio;
                audioSource.Play();
            }
        }
    }

    private void OnFinishLevel()
    {
        Debug.Log("gameoverScreen");
        gameoverScreen.gameObject.SetActive(true);
        nextLevelIndex = currentLevelIndex + 1;

        database.actionOnCreateData?.Invoke(currentLevelIndex, score,true);
    }

    public void LoadNextLevel()
    {
        GameObject.Find("gameplay").transform.GetChild(nextLevelIndex-1).gameObject.SetActive(false);
        GameObject.Find("gameplay").transform.GetChild(nextLevelIndex).gameObject.SetActive(true);
        levels =GameObject.Find("gameplay").transform.GetChild(nextLevelIndex);

        foreach (Transform item in levels)
        {
            cards.Add(item.GetComponent<Card>());
        }
        gameoverScreen.gameObject.SetActive(false);
        currentLevelIndex=nextLevelIndex;
    }

    public void ToExitGame()
    {
        Application.Quit();
    }
    
}
