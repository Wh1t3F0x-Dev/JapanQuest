using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Studiying : MonoBehaviour
{
    public GameObject theoryText;
    public GameObject menuWanted;
    public GameObject menuWanted2;
    public GameObject ownMenu;

    private int i = 0;
    private string[] list = new string[6] {"Hiragana and Katakana are two of the writing systems used in the Japanese Languaje.",

        "Hiragana is a syllabary used for native Japanese words, verb endings, particles, and more.",

        "Katakana is a syllabary used mainly for foreign loanwords, technical terms, names, and certain emphasis.",

        "Both syllabaries have 46 basic characters, each representing a different syllable.",

        "Additionally, there are dakuten, hanadakuten and Combinations (diacritic marks that can be added to characters to change their pronunciation).",

        "In short, Hiragana and Katakana are the foundation of Japanese writing."
    };

    
    void Start() {
        i=0;
    }

    private void OnEnable() {
        ButtonTheory.onAClick += showTheNextText;
        ButtonTheory.onASecondClick+= showThePreviousText;
    }

    private void OnDisable() {
        ButtonTheory.onAClick -= showTheNextText;
        ButtonTheory.onASecondClick -= showThePreviousText;
    }

    private void showTheNextText(){
        if (i<6){
            i++;
        }

        if (i>5) {
            menuWanted2.SetActive(true);
            ownMenu.SetActive(false);
            i=0;
        }
        theoryText.GetComponent<TMP_Text>().text = list[i];
    }

    private void showThePreviousText(){
        i--;
        if (i>=0){
            theoryText.GetComponent<TMP_Text>().text = list[i];
        } else {
            i=0;
            menuWanted.SetActive(true);
            ownMenu.SetActive(false);
        }
        

    }

}
