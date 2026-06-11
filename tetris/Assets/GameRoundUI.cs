using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameRoundUI : MonoBehaviour
{
    public GameObject dropDownMenu;




    // Start is called before the first frame update
    void Start()
    {
        dropDownMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void pressOptionsbutton()
    {
        dropDownMenu.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {

        dropDownMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(1);
    }

    public void BacktoMenu()
    {
        SceneManager.LoadScene(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
