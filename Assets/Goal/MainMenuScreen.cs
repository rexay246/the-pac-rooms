using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScreen : MonoBehaviour
{
    [SerializeField] private string mainGameSceneName;

    public void PlaytButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainGameSceneName);
    }

    public void ExitButton()
    {
        Time.timeScale = 1f;
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
