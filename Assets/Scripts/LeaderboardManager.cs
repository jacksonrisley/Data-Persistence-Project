using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LeaderboardManager : MonoBehaviour
{
    public TextMeshProUGUI leaderboardText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leaderboardText.text = $"Leaderboard:\n" +
            $"{MenuManager.Instance.highScore.playerName} : {MenuManager.Instance.highScore.score}\n" +
            $"{MenuManager.Instance.secondScore.playerName} : {MenuManager.Instance.secondScore.score}\n" +
            $"{MenuManager.Instance.thirdScore.playerName} : {MenuManager.Instance.thirdScore.score}\n" +
            $"{MenuManager.Instance.fourthScore.playerName} : {MenuManager.Instance.fourthScore.score}\n" +
            $"{MenuManager.Instance.fifthScore.playerName} : {MenuManager.Instance.fifthScore.score}\n";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
