using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ButtonTheory : MonoBehaviour
{
    public bool buttonType;
    public delegate void TextHandler();
    public static event TextHandler onAClick;
    public static event TextHandler onASecondClick;
    public delegate void SoundHandler(int valor);
    public static event SoundHandler OnMyEvent;
    public int soundNumber;

    void Start () {
		Button btn = gameObject.GetComponent<Button>();
		btn.onClick.AddListener(() => TaskOnClick());
	}

	private void TaskOnClick(){
        OnMyEvent(soundNumber);
        if (buttonType){
            onAClick();
        } else {
            onASecondClick();
        }
    }
    

}
