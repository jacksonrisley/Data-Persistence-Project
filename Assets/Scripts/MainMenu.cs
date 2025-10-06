using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public TMP_InputField nameInputField;
    public string storedPlayerName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void SavePlayerName()
    {
        storedPlayerName = nameInputField.text;
        MenuManager.Instance.playerName = storedPlayerName;
        Debug.Log("Player Name Saved: " + MenuManager.Instance.playerName);
    }

    public void CheckLeaderboard()
    {
               SceneManager.LoadScene(2);
    }
}
