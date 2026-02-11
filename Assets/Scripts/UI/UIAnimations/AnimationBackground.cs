using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AnimationBackground : MonoBehaviour
{
    public GameObject characters;
    public float duracion;
    [Range(0,2)]
    public int backGround;
    /// <summary>
    /// Case 2 => ALL 
    /// Case 1 => katakana
    /// Case 0 => Hiragana
    /// </summary>
    private int i;
    private float inicio;
    private float tiempoInicio;
    private CreateCharacters _createCharacters;
    private RectTransform rectTransform;

    private void Awake() {
        i = 0;
        rectTransform = gameObject.GetComponent<RectTransform>();
        inicio = rectTransform.anchoredPosition.x;
        tiempoInicio = Time.time;
        if (characters!=null){
            _createCharacters = characters.GetComponent<CreateCharacters>();
        }
    }

    private void Update() {
        float tiempoTranscurrido = Time.time - tiempoInicio;
        float porcentaje = tiempoTranscurrido / duracion;
        float escalaActual = Mathf.Lerp(inicio, -inicio, porcentaje);

        rectTransform.anchoredPosition = new Vector2(escalaActual, rectTransform.anchoredPosition.y);

        if (rectTransform.anchoredPosition.x == -inicio){
            rectTransform.anchoredPosition = new Vector2(inicio, rectTransform.anchoredPosition.y);
            tiempoInicio = Time.time;

            GetTheCurrentGround();
            
            i++;
            if (i>=_createCharacters.hiragana.Count) {
                i=0;
            } 
        }
    }

    private void GetTheCurrentGround(){
        TMP_Text texto = gameObject.GetComponent<TMP_Text>();
        int rCharacter;
        switch (backGround)
        {
            case 0:
                rCharacter = Random.Range(0,_createCharacters.allCharacters.Count);
                texto.text=_createCharacters.allCharacters[rCharacter].Hiragana;
                break;

            case 1:
                rCharacter = Random.Range(0,_createCharacters.allCharacters.Count);
                texto.text=_createCharacters.allCharacters[rCharacter].Katakana;
                break;

            case 2:
                rCharacter = Random.Range(0,_createCharacters.allCharacters.Count);
                if (Random.Range(0,2)==0){
                    texto.text=_createCharacters.allCharacters[rCharacter].Hiragana;
                } else {
                    texto.text=_createCharacters.allCharacters[rCharacter].Katakana;
                }
                break;
        }
    }
}
