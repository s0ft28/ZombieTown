using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "MainGame";

    public void NewGame() { SceneManager.LoadScene(gameSceneName); }
    public void Quit()    { Application.Quit(); }
}