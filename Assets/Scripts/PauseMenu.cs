using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    public GameObject panel;
    public GameObject InGameUI;
    public Button firstButton;
    public string mainMenuSceneName = "LoadScreen";

    void Awake()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        if (panel != null) panel.SetActive(false);
        if (InGameUI != null) InGameUI.SetActive(true);
    }

    void OnDestroy()
    {
        // Never leave the game frozen when the scene changes
        IsPaused = false;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (EscapePressed())
        {
            if (IsPaused) Resume();
            else Pause();
        }
    }

    static bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        return UnityEngine.InputSystem.Keyboard.current != null
            && UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        panel.SetActive(true);
        if (InGameUI != null) InGameUI.SetActive(false);

        if (EventSystem.current != null && firstButton != null)
            EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        panel.SetActive(false);
        if (InGameUI != null) InGameUI.SetActive(true);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void Quit()
    {
        Application.Quit();
    }
}