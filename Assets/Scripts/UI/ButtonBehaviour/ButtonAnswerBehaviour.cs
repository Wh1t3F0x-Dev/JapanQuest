using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonAnswerBehaviour : MonoBehaviour
{
    public int buttonNumber;
    public int soundNumber;
    public Characters characterButton;

    public delegate void MyEventHandler(int valor);
    public static event MyEventHandler OnMyEvent;
    public static event MyEventHandler SoundMyEvent;

        void Start () {
                Button btn = gameObject.GetComponent<Button>();
                btn.onClick.AddListener(() => TaskOnClick());
        }

        private void TaskOnClick(){
                OnMyEvent(buttonNumber);
                SoundMyEvent(soundNumber);
	}
}
