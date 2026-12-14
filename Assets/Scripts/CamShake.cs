using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamShake : MonoBehaviour
{
    private Vector3 originPos;
    private Vector3 returnPos;
    public bool Shaking;
    public static CamShake camShakeScriptInstance;
    // Start is called before the first frame update
    void Start()
    {
        camShakeScriptInstance = this;
        returnPos = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        originPos = transform.localPosition;
    }

    public void ShakeCamera(float duration, float intensity)
    {
        StartCoroutine(CamShakeRoutine(duration, intensity));
    }

    IEnumerator CamShakeRoutine(float duration, float intensity)
    {
        float elapsed = 0;

        while (elapsed < duration)
        {
            float xPos = Random.Range(-intensity, intensity);
            float yPos = Random.Range(-intensity, intensity);
            transform.localPosition = originPos + new Vector3(xPos, yPos, 0);
            elapsed += Time.deltaTime;
            Shaking = true;
            yield return new WaitForEndOfFrame();
        }
        Shaking = false;
        transform.localPosition = returnPos;
    }
}
