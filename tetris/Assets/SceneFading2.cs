using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SceneFading2 : MonoBehaviour
{
    public CanvasGroup myFadePanel;
    public float fadeduration;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(FadeIn());
    }

    
    IEnumerator FadeIn()
    {
        float time = 0f;
        myFadePanel.alpha = 1f;
        while (time < fadeduration)
        {
            time += Time.deltaTime;
            float t = time / fadeduration;
            myFadePanel.alpha = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }


        myFadePanel.alpha = 0f;
        gameObject.SetActive(false);
    }

}
