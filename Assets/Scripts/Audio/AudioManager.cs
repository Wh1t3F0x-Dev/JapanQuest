using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [Header("Clips")]
    public AudioClip buttonSound;
    public AudioClip backButtonSound;
    public AudioClip answerButton;
    public AudioClip correctAnswerSound;
    public AudioClip wrongAnswerSound;


    [Header("Sliders")]
    public GameObject musicSlider;
    public GameObject soundSlider;
    public GameObject musicAudioSource;
    public GameObject soundAudioSource;
    public GameObject soundAudioSource2;

    private AudioSource _soundPlayer;
    private AudioSource _soundPlayer2;
    private AudioSource _musicPlayer;

    private void Awake() {
        if (musicAudioSource!=null && soundAudioSource!=null && soundAudioSource2!=null){
            _soundPlayer = soundAudioSource.GetComponent<AudioSource>();
            _musicPlayer = musicAudioSource.GetComponent<AudioSource>();
            _soundPlayer2 = soundAudioSource2.GetComponent<AudioSource>();
        }
    }

    private void FixedUpdate() {
        if (_musicPlayer!=null && _soundPlayer!=null && _soundPlayer2!=null){
            setVolumen();
        }
        
    }

    private void OnEnable() {
        ButtonBehaviour.OnMyEvent += PlayTheSound1;
        ButtonAnswerBehaviour.SoundMyEvent += PlayTheSound1;
        GameManager.SoundsSounds += PlayTheSound2;
        ButtonTheory.OnMyEvent += PlayTheSound1;
    }

    private void OnDisable() {
        ButtonBehaviour.OnMyEvent -= PlayTheSound1;
        ButtonAnswerBehaviour.SoundMyEvent -= PlayTheSound1;
        GameManager.SoundsSounds -= PlayTheSound2;
        ButtonTheory.OnMyEvent -= PlayTheSound1;
    }

    public void PlayTheSound1 (int sound){
        switch (sound)
        {
            case 0:
                _soundPlayer.clip=buttonSound;
                break;

            case 1:
                _soundPlayer.clip=backButtonSound;
                break;

            case 2:
                _soundPlayer2.clip=correctAnswerSound;
                break;

            case 3:
                _soundPlayer.clip=answerButton;
                break; 

            case 4:
                _soundPlayer2.clip=wrongAnswerSound;
                break;    
        }
        _soundPlayer.Play();
    }

    public void PlayTheSound2 (int sound){
        switch (sound)
        {
            case 0:
                _soundPlayer.clip=buttonSound;
                break;

            case 1:
                _soundPlayer.clip=backButtonSound;
                break;

            case 2:
                _soundPlayer2.clip=correctAnswerSound;
                break;

            case 3:
                _soundPlayer.clip=answerButton;
                break; 

            case 4:
                _soundPlayer2.clip=wrongAnswerSound;
                break;    
        }
        _soundPlayer2.Play();
    }



    public void setVolumen(){
        _soundPlayer.volume = soundSlider.transform.GetChild(0).GetComponent<Slider>().value;
        _soundPlayer2.volume = soundSlider.transform.GetChild(0).GetComponent<Slider>().value;
        _musicPlayer.volume = musicSlider.transform.GetChild(0).GetComponent<Slider>().value;
    } 
}
