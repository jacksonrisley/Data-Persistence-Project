using System.IO;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;

    public string playerName;

    public (string playerName, int score) highScore;
    public (string playerName, int score) secondScore;
    public (string playerName, int score) thirdScore;
    public (string playerName, int score) fourthScore;
    public (string playerName, int score) fifthScore;

    private void Awake()
    {
        LoadHighScore();

        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    [System.Serializable]
    class SaveData
    {
        public int highScore;
        public string highScorePlayerName;
        public int secondScore;
        public string secondScorePlayerName;
        public int thirdScore;
        public string thirdScorePlayerName;
        public int fourthScore;
        public string fourthScorePlayerName;
        public int fifthScore;
        public string fifthScorePlayerName;
    }

    public void SaveHighScore()
    {
        SaveData data = new SaveData();
        data.highScore = highScore.score;
        data.highScorePlayerName = highScore.playerName;
        data.secondScore = secondScore.score; 
        data.secondScorePlayerName = secondScore.playerName;
        data.thirdScore = thirdScore.score;
        data.thirdScorePlayerName = thirdScore.playerName;
        data.fourthScore = fourthScore.score;
        data.fourthScorePlayerName = fourthScore.playerName;
        data.fifthScore = fifthScore.score;
        data.fifthScorePlayerName = fifthScore.playerName;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    public void LoadHighScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            highScore = (data.highScorePlayerName, data.highScore);
            secondScore = (data.secondScorePlayerName, data.secondScore);
            thirdScore = (data.thirdScorePlayerName, data.thirdScore);
            fourthScore = (data.fourthScorePlayerName, data.fourthScore);
            fifthScore = (data.fifthScorePlayerName, data.fifthScore);
        }
    }
}
