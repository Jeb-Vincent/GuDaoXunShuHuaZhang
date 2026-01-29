using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicSwitch : MonoBehaviour      //”Œœ∑±≥æ∞“Ù¿÷ø™πÿ
{

    public AudioSource audio;

    public void OnChanged(bool state)
    {
        audio.enabled = state;
    }
}
