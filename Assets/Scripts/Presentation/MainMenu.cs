using Presentation;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

public class MainMenu :UIPanel
{
    public void StartGame()
    {
        
        GameManager.Instance.CurrentState = GameState.MainMenu;
        SceneManager.LoadScene("TestTe");
    }

    public void LoadGame()
    {
        Debug.Log("Load Game");
        GameManager.Instance.CurrentState = GameState.MainMenu;
    }

    public void Setting()
    {
        Debug.Log("Setting Game");
        GameManager.Instance.CurrentState = GameState.MainMenu;
    }

    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();

    }
}
