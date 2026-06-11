using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ModeManager : MonoBehaviour
{
    public void HardMode()
    {
        PlayerPrefs.SetFloat("fallTime", 0.3f);
        PlayerPrefs.SetFloat("fastFallTime", 0.1f);
        PlayerPrefs.Save();
        SceneManager.LoadScene(1);

    }

    public void NormalMode()
    {
        PlayerPrefs.SetFloat("fallTime", 1f);
        PlayerPrefs.SetFloat("fastFallTime", 0.5f);
        PlayerPrefs.Save();
        SceneManager.LoadScene(1);
    }

    public void EasyMode()
    {
        PlayerPrefs.SetFloat("fallTime", 1.2f);
        PlayerPrefs.SetFloat("fastFallTime", 0.8f);
        PlayerPrefs.Save();
        SceneManager.LoadScene(1);

    }
    
}
