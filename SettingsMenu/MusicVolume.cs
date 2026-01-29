using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicVolume : MonoBehaviour     //”Œœ∑±≥æ∞“Ù¿÷¥Û–°
{

    public AudioSource audio;

    public void ChangeMusicVolume(float value)
    {
        audio.volume = value;
    }
}
