using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationUI : MonoBehaviour
{
    public float duracionEntreAnimaciones = 1.0f;
    public float duracion = 1.0f;
    public float minScale = 0.25f;
    public float maxScale = 0.5f;
    private float tiempoInicio;
    
    private void Start() {
        tiempoInicio = Time.time;
    }

    void Update()
    {
        float tiempoTranscurrido = Time.time - tiempoInicio;
        float t = Mathf.PingPong(tiempoTranscurrido / duracion, duracionEntreAnimaciones);
        float escalaActual = Mathf.Lerp(minScale, maxScale, t);

        this.transform.localScale = new Vector3 (escalaActual, escalaActual, 1);

    }

}
