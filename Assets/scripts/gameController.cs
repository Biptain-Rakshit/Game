using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gameController : MonoBehaviour
{
    public GameObject gameOverPannel;

    public void Start()
    {
        gameOverPannel.SetActive(false);
    }
    public void gameover()
    {
        gameOverPannel.SetActive(true);
    }

    public void Restart()
    {
        SceneManager.LoadScene("game");
    }

    public void quitGame()
    {
        Application.Quit();
    }
}
