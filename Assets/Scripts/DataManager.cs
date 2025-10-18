using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;

    public string PlayerName;
    public string HighScorePlayerName;
    public int HighScore;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadHighScore();
    }

    public void SaveHighScore(string playerName, int score)
    {
        HighScore = score;
        HighScorePlayerName = playerName;

        PlayerPrefs.SetInt("HighScore", score);
        PlayerPrefs.SetString("HighScorePlayerName", playerName);
        PlayerPrefs.Save();
    }

    public void LoadHighScore()
    {
        HighScore = PlayerPrefs.GetInt("HighScore", 0);
        HighScorePlayerName = PlayerPrefs.GetString("HighScorePlayerName", "None");
    }
}
