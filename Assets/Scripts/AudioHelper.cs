using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class AudioHelper : MonoBehaviour
{
    public AudioMixer mixer;
    public string mixerTarget = "None";
    public static AudioHelper Singleton;

    public List<float> audioLevels = new List<float>() { .000001f, .25f, .5f, .75f, 1f};
    private void Start()
    {
        Singleton = this;
        float sliderInitial = PlayerPrefs.GetFloat(mixerTarget, Mathf.Log10(0.5f) * 20);
        ModifyValue(sliderInitial);
    }
    public void ModifyValue( float value )
    {
        mixer.SetFloat(mixerTarget, Mathf.Log10(value) * 20);
        PlayerPrefs.SetFloat(mixerTarget, value);
        PlayerPrefs.Save();
    }
}