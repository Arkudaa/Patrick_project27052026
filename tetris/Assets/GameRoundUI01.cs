using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameRoundUI01 : MonoBehaviour
{
    public GameObject mypanel;
    
    void Start()
    {
        mypanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void OpenPanel()
    {
        mypanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Return()
    {
        mypanel.SetActive(false);
        Time.timeScale = 1f;

    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(1);
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene(0);
    }
    
   
}
