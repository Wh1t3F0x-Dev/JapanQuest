using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ButtonBehaviour : MonoBehaviour {
	public bool gameMenu;
	public bool theoryMenu;
	public GameObject menuWanted;
	public GameObject menuWanted2;
	public GameObject ownMenu;
	public GameObject toggle;
	public bool secondGameMode;
	public bool gameMode;
	public int subGameMode;
	public int soundNumber;

	public delegate void MyEventHandler(bool gm, int sm);
    public static event MyEventHandler OnMyEventMenu;
	public delegate void MySecondEventHandler(bool gm, int sm);
	public static event MySecondEventHandler OnMySecondEventMenu;
	public delegate void SoundHandler(int valor);
    public static event SoundHandler OnMyEvent;

	void Start () {
		Button btn = gameObject.GetComponent<Button>();
		if (menuWanted!=null && ownMenu!=null){
			btn.onClick.AddListener(() => TaskOnClick());
		}
		
	}

	private void TaskOnClick(){
		if (menuWanted2!=null && toggle!=null){
			if (menuWanted.name=="Theory" && toggle.GetComponent<Toggle>().isOn==false){
				menuWanted2.SetActive(true);
				ownMenu.SetActive(false);
			} else {
				menuWanted.SetActive(true);
				ownMenu.SetActive(false);
			}
		} else {
			menuWanted.SetActive(true);
			ownMenu.SetActive(false);
		}
		if (gameMenu) OnMyEventMenu(gameMode,subGameMode);
		if (theoryMenu) OnMySecondEventMenu(secondGameMode,subGameMode);
		OnMyEvent(soundNumber);
	}
}