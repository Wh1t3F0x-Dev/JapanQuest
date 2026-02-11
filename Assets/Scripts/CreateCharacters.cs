using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.Windows;
using UnityEngine.TextCore.Text;

public class CreateCharacters : MonoBehaviour
{
#region "Public Variables"
    public string path = "Assets/Scripts/Characters";

    [Header("Sillabarios")]
    public List<string> katakana = new List<string>();
    public List<string> hiragana = new List<string>();
    public List<string> romanji = new List<string>();

    [Header("Dakuten")]
    public List<string> dakutenKatakana = new List<string>();
    public List<string> dakutenHiragana = new List<string>();
    public List<string> dakutenRomanji = new List<string>();

    [Header("Mixed")]
    public List<string> mixedKatakana = new List<string>();
    public List<string> mixedHiragana = new List<string>();
    public List<string> mixedRomanji = new List<string>();

    [Header("ListsCompleted")]
    public List<Characters> allCharacters = new List<Characters>();
    public List<Characters> sillabaries = new List<Characters>();
    public List<Characters> dakuten = new List<Characters>();
    public List<Characters> mixed = new List<Characters>();

#endregion
    private int romanjiNCharacters;

    private void Start() {
        foreach (Characters i in allCharacters)
        {
            if (i!=null) {
                if (i.numbersOfLettersInRomanji==0) {
                    CreateTheCharacters();
                    break;
                }
            }
        }
        
    }

    public void CreateTheCharacters(){
        allCharacters.Clear();
        sillabaries.Clear();
        dakuten.Clear();
        mixed.Clear();

        string newPath = path+"/Sillabaries";
        string newPath2 = path+"/Dakuten";
        string newPath3 = path+"/Mixed";
        string newPath4 = path + "/Kanjis";

        
            #if UNITY_EDITOR
            if (Directory.Exists(path)) {
                Directory.Delete(path);
            }
                
            Directory.CreateDirectory(path);
            Directory.CreateDirectory(newPath);
            Directory.CreateDirectory(newPath2);
            Directory.CreateDirectory(newPath3);
            Directory.CreateDirectory(newPath4);
            #endif

        for (int i = 0; i < katakana.Count; i++)
        {
            Characters newCharacter = CreateMyAsset(newPath, romanji[i]);
            newCharacter.Hiragana = hiragana[i];
            newCharacter.Katakana = katakana[i];
            newCharacter.Romanji = romanji[i];
            newCharacter.numbersOfLettersInRomanji = romanji[i].Length;
            sillabaries.Add(newCharacter);
            allCharacters.Add(newCharacter);
        }

        for (int i = 0; i < dakutenKatakana.Count; i++)
        {
            Characters newCharacter = CreateMyAsset(newPath2, dakutenRomanji[i]);
            newCharacter.Hiragana = dakutenHiragana[i];
            newCharacter.Katakana = dakutenKatakana[i];
            newCharacter.Romanji = dakutenRomanji[i];
            newCharacter.numbersOfLettersInRomanji = dakutenRomanji[i].Length;
            dakuten.Add(newCharacter);
            allCharacters.Add(newCharacter);
        }

        for (int i = 0; i < mixedKatakana.Count; i++)
        {
            Characters newCharacter = CreateMyAsset(newPath3, mixedRomanji[i]);
            newCharacter.Hiragana = mixedHiragana[i];
            newCharacter.Katakana = mixedKatakana[i];
            newCharacter.Romanji = mixedRomanji[i];
            newCharacter.numbersOfLettersInRomanji = mixedRomanji[i].Length;
            mixed.Add(newCharacter);
            allCharacters.Add(newCharacter);
        }
    }

    public static Characters CreateMyAsset(string assetFolder, string name)
    {
        Characters asset = ScriptableObject.CreateInstance<Characters>();
        #if UNITY_EDITOR
            AssetDatabase.CreateAsset(asset, assetFolder+"/"+name+".asset");
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();

            EditorUtility.FocusProjectWindow();
        #endif

        return asset;
    }
}
