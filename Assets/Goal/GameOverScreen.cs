using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private List<GameObject> UIElements;

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public void Setup(int coinsLeft)
    {
        gameObject.SetActive(true);
        coinsText.text = coinsLeft.ToString();
        Time.timeScale = 0f;
        foreach (GameObject ui in UIElements)
        {
            ui.SetActive(false);
        }
    }

    public void RestartButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        foreach (GameObject ui in UIElements)
        {
            ui.SetActive(true);
        }
    }

    public void ExitButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
    }
}
