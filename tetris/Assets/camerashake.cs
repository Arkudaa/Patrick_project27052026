using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camerashake : MonoBehaviour
{
    public static camerashake instance;

    Vector3 originalPos;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        originalPos = transform.position;
    }

    public void Shake(float duration, float strength)
    {
        StartCoroutine(ShakeRoutine(duration, strength));
    }

    IEnumerator ShakeRoutine(float duration, float strength)
    {
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;

            float offsetX = Random.Range(-1f, 1f) * strength;
            float offsetY = Random.Range(-1f, 1f) * strength;

            transform.position = originalPos + new Vector3(offsetX, offsetY, 0);

            yield return null;
        }

        transform.position = originalPos;
    }
}
