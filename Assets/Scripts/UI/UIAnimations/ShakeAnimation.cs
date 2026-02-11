using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShakeAnimation : MonoBehaviour
{
    public float shakeAmount = 0.2f;
    public float shakeDuration = 0.5f;

    private float shakeTimer = 0f;
    private Vector2 originalAnchoredPosition;

    private void Start(){
        originalAnchoredPosition = GetComponent<RectTransform>().anchoredPosition;
    }

    private void OnEnable() {
        GameManager.shakeCamera+=shakeCamera;
    }

    private void OnDisable() {
        GameManager.shakeCamera-=shakeCamera;
    }

    private void Update()
    {
        if (shakeTimer > 0)
        {
            // Genera valores aleatorios para la agitación en X e Y
            float offsetX = Random.Range(-shakeAmount, shakeAmount);
            float offsetY = Random.Range(-shakeAmount, shakeAmount);
            
            // Aplica la agitación al elemento de UI
            GetComponent<RectTransform>().anchoredPosition = originalAnchoredPosition + new Vector2(offsetX, offsetY);

            // Reduce el temporizador
            shakeTimer -= Time.deltaTime;
        }
        else
        {
            // Restaura la posición original del elemento de UI
            GetComponent<RectTransform>().anchoredPosition = originalAnchoredPosition;
        }
    }

    private void shakeCamera(){
        shakeTimer = shakeDuration;
    }
}
