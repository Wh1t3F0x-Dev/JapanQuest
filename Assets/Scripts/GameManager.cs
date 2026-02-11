using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Random = UnityEngine.Random;
using UnityEngine.TextCore.Text;
using Unity.Burst.Intrinsics;
using UnityEngine.UIElements;
using Unity.Mathematics;
using System.Numerics;

public class GameManager : MonoBehaviour
{
#region Public Variables
    public TMP_Text points;
    public TMP_Text character;
    public TMP_Text question;
    public GameObject characterGenerator;
    public GameObject Response;
    public GameObject WrongResponse;
    public GameObject prefab;


    public delegate void ShakeHandler();
    public static event ShakeHandler shakeCamera;
    public delegate void MyEventHandler(int valor);
    public static event MyEventHandler SoundsSounds;

#endregion
#region Private Variables
    private bool _gameMode;
    private int _subGameMode;

    /// <summary>
    /// GameMode => Katakana, Hiragana, 
    /// SubGameMode => 0=Normal, 1=dakuten, 2=mixed, 3=all
    /// </summary>
    
    private List<Characters> listOfCharacters = new List<Characters>();
    private int _points = 0;
    private bool isRomanjiOrSillabarie; //false romanji true katakana or hiragana
    private Characters _actualCharacter;
    private CreateCharacters _characterGenerator;
#endregion 

    private void Awake()
    {
        if (characterGenerator!=null && Response!=null){
            _characterGenerator = characterGenerator.GetComponent<CreateCharacters>();
        }
    }

    private void Start() {
        points.text =""+ _points;
    }

    private void OnEnable() {
        ButtonAnswerBehaviour.OnMyEvent += ButtonAssigment;
        ButtonBehaviour.OnMyEventMenu += setGameMode;
        
    }

    private void OnDisable() {
        ButtonAnswerBehaviour.OnMyEvent -= ButtonAssigment;
        ButtonBehaviour.OnMyEventMenu -= setGameMode;
    }

    private void GameLogic(){
        selectTypeOfList();
        getCharacter();
        AssigTheCharacters();
    }

    private void ButtonAssigment(int v){
        foreach (Transform i in Response.transform)
        {
            if (i.GetComponent<ButtonAnswerBehaviour>().buttonNumber==v){
                if (i.GetComponent<ButtonAnswerBehaviour>().characterButton==_actualCharacter){
                    _points+=100;
                    SoundsSounds(2);
                } else {
                    _points-=100;
                    SoundsSounds(4);
                    shakeCamera();
                    GameObject response = Instantiate(prefab, WrongResponse.transform.position, WrongResponse.transform.rotation);
                    response.transform.SetParent(WrongResponse.transform);
                    if (isRomanjiOrSillabarie){
                        response.transform.GetChild(0).GetComponent<TMP_Text>().text = character.text + " = " + _actualCharacter.Romanji;
                    } else {
                        if (_gameMode==true){
                            response.transform.GetChild(0).GetComponent<TMP_Text>().text = character.text + " = " + _actualCharacter.Hiragana;
                        } else {
                            response.transform.GetChild(0).GetComponent<TMP_Text>().text = character.text + " = " + _actualCharacter.Katakana;
                        }
                    }
                    
                }
            }
        }
        points.text=""+_points;
        GameLogic();
    }

    private void AssigTheCharacters(){
        int Position = Random.Range(0,Response.transform.childCount);
        int pRightNow = 0;

        foreach (Transform i in Response.transform){
            if (pRightNow==Position){
                i.GetComponent<ButtonAnswerBehaviour>().characterButton = _actualCharacter;
            } else {
                i.GetComponent<ButtonAnswerBehaviour>().characterButton = getRandomCharacter();
            }
            
            if (pRightNow>=Response.transform.childCount-1){
                pRightNow = 0;
            }else {
                pRightNow++;
            }
        }

        foreach (Transform i in Response.transform){
            if (!isRomanjiOrSillabarie){
                if (_gameMode==true) {
                    i.transform.GetChild(0).GetComponent<TMP_Text>().text = i.GetComponent<ButtonAnswerBehaviour>().characterButton.Hiragana;
                } else {
                    i.transform.GetChild(0).GetComponent<TMP_Text>().text = i.GetComponent<ButtonAnswerBehaviour>().characterButton.Katakana;
                }
            } else {
                i.transform.GetChild(0).GetComponent<TMP_Text>().text = i.GetComponent<ButtonAnswerBehaviour>().characterButton.Romanji;
            }
        }
    }

    public void setGameMode(bool gameMode, int intMode){
        if (gameMode){
            _gameMode=true;
            if (intMode>3) _subGameMode=3;
            if (intMode<0) _subGameMode=0;
            _subGameMode=intMode;
        } else {
            _gameMode=false;
            if (intMode>3) _subGameMode=3;
            if (intMode<0) _subGameMode=0;
            _subGameMode=intMode;
        }

        GameLogic();
        _points=0;
        points.text=""+_points;
    }

    private void getCharacter(){
        _actualCharacter = getRandomCharacter();

        if (_gameMode==true) {
            if (Random.Range(0,2)==0){
                character.text = _actualCharacter.Hiragana;
                question.text = "What is the Romanji form of this Hiragana character?";
                isRomanjiOrSillabarie=true;
            } else {
                character.text = _actualCharacter.Romanji;
                question.text = "What is the Hiragana form of this Romanji sillabarie?";
                isRomanjiOrSillabarie=false;
            }
            
        } else if (_gameMode==false){
            if (Random.Range(0,2)==0){
                character.text = _actualCharacter.Katakana;
                question.text = "What is the Romanji form of this Katakana character?";
                isRomanjiOrSillabarie=true;
            } else {
                character.text = _actualCharacter.Romanji;
                question.text = "What is the Katakana form of this Romanji sillabarie?";
                isRomanjiOrSillabarie=false;
            }
        }
    }

    private Characters getRandomCharacter(){
        Characters cha = listOfCharacters[Random.Range(0, listOfCharacters.Count)];
        listOfCharacters.Remove(cha);
        return cha;
    }

    private void selectTypeOfList(){
        switch (_subGameMode)
        {
            case 0:
                listOfCharacters = new List<Characters>(_characterGenerator.sillabaries);
                break;
            case 1:
                listOfCharacters = new List<Characters>(_characterGenerator.dakuten);
                break;
            case 2:
                listOfCharacters = new List<Characters>(_characterGenerator.mixed);
                break;
            case 3:
                listOfCharacters = new List<Characters>(_characterGenerator.allCharacters);
                break;
        }
    }
    
}
