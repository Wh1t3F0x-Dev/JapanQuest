using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Character")]
public class Characters : ScriptableObject
{
    //For sillabaries
    public string Katakana;
    public string Hiragana;

    //For both
    public string Romanji;
    public int numbersOfLettersInRomanji;

}
