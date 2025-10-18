using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class StartMenuUI : MonoBehaviour
{
    public TMP_InputField NameInput;
    public TextMeshProUGUI HighScoreText;

    private void Start()
    {
        // Safely show current best score
        if (DataManager.Instance != null)
        {
            HighScoreText.text =
                $"Best Score : {DataManager.Instance.HighScorePlayerName} : {DataManager.Instance.HighScore}";
        }
        else
        {
            HighScoreText.text = "Best Score : None : 0";
        }
    }

    public void StartGame()
    {
        if (DataManager.Instance != null)
            DataManager.Instance.PlayerName = NameInput.text;

        SceneManager.LoadScene("main"); // use your main game scene name
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

