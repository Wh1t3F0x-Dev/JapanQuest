using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PutDiferentCharacters : MonoBehaviour
{
    public List<GameObject> buttons = new List<GameObject>();
    public GameObject characterGenerator;
    public bool gamemode;
    public int subgamemode;
    public GameObject menuButton;
    public GameObject testButton;
    public GameObject nextButton;
    public GameObject backButton;
    
    private List<Characters> listCharacter = new List<Characters>();
    private List<List<Characters>> listOfPages = new List<List<Characters>>();
    private int totalItems;
    private int currentPage;

    private void OnEnable() {
        
        ButtonTheory.onAClick+=callUpdateNumberTextTrue;
        ButtonTheory.onASecondClick+=callUpdateNumberTextFalse;
        ButtonBehaviour.OnMySecondEventMenu+=setGameModeAndSubGameMode;
    }

    private void OnDisable() {
        ButtonTheory.onAClick-=callUpdateNumberTextTrue;
        ButtonTheory.onASecondClick-=callUpdateNumberTextFalse;
        ButtonBehaviour.OnMySecondEventMenu-=setGameModeAndSubGameMode;
    }

    

    private void callUpdateNumberTextTrue(){
        UpdatePageNumberText(true);
    }

    private void callUpdateNumberTextFalse(){
        UpdatePageNumberText(false);
    }

    private void setGameModeAndSubGameMode(bool gm, int sm){
        testButton.GetComponent<ButtonBehaviour>().gameMode=gm;
        testButton.GetComponent<ButtonBehaviour>().subGameMode=sm;
        currentPage = 0;
        gamemode = gm;
        subgamemode = sm;
        GenerateList();
        UpdatePageNumberText(false);
    }

    public void UpdatePageNumberText(bool sumOrDis) {
        // Calcula la nueva página antes de cambiar currentPage
        int newPage = currentPage;
        if (sumOrDis) {
            if (currentPage < totalItems - 1) {
                newPage++;
            }
        } else {
            if (currentPage > 0) {
                newPage--;
            }
        }

        // Verifica si la nueva página está dentro de los límites válidos
        if (newPage >= 0 && newPage < totalItems) {
            currentPage = newPage; // Actualiza currentPage solo si es válido
            // Itera a través de los elementos en "buttons"
            for (int i = 0; i < buttons.Count; i++) {
                GameObject gO = buttons[i];
                gO.SetActive(true);
                
                // Asegúrate de que i sea un índice válido en listOfPages[currentPage]
                if (i < listOfPages[currentPage].Count) {
                    if (gamemode) {
                        gO.transform.GetChild(0).transform.GetChild(0).GetComponent<TMP_Text>().text = listOfPages[currentPage][i].Hiragana;
                    } else {
                        gO.transform.GetChild(0).transform.GetChild(0).GetComponent<TMP_Text>().text = listOfPages[currentPage][i].Katakana;
                    }
                    gO.transform.GetChild(1).transform.GetChild(0).GetComponent<TMP_Text>().text = listOfPages[currentPage][i].Romanji;
                } else {
                    // Si i es mayor o igual al tamaño de listOfPages[currentPage], desactiva el objeto.
                    gO.SetActive(false);
                }
            }
        } else {
            // Si la nueva página no está dentro de los límites válidos, no cambies currentPage y desactiva todos los objetos en "buttons".
            foreach (GameObject gO in buttons) {
                gO.SetActive(false);
            }
        }

    }

    public void GenerateList(){
        listOfPages.Clear();
        if (subgamemode==0){
            listCharacter = new List<Characters>(characterGenerator.GetComponent<CreateCharacters>().sillabaries);
        } else if (subgamemode==1){
            listCharacter = new List<Characters>(characterGenerator.GetComponent<CreateCharacters>().dakuten);
        } else {
            listCharacter = new List<Characters>(characterGenerator.GetComponent<CreateCharacters>().mixed);  
        }

        int numberOfPages = 4;

        for (int i = 0; i < listCharacter.Count; i += numberOfPages){
            List<Characters> sublista = listCharacter.GetRange(i, Math.Min(numberOfPages, listCharacter.Count - i));
            listOfPages.Add(sublista);
        }

        totalItems = listOfPages.Count;
    }
                    /// Hacer que cuando este en la pagina 0 si le das a back regresa al menu anterior,
                    /// Hacer que si estas al fondo se desactive el boton de next y se active el boton de Go To Test
}
