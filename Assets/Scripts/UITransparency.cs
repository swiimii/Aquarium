using UnityEngine;
using System.Collections.Generic;
using System;
public class UITransparency : MonoBehaviour
{
    static List<float> transparencyOptions = new List<float> { 1f, .6f, .4f, .2f, .1f, .05f };
    static int currTransparency = 0;
    
    public static float GameTransparency => transparencyOptions[currTransparency];

    public void IncreaseTransparency()
    {
        if( currTransparency + 1 < transparencyOptions.Count )
        {
            currTransparency += 1;
            SetAllTransparencies();
        }
    }

    public void DecreaseTransparency()
    {
        if( currTransparency != 0 )
        {
            currTransparency -= 1;
            SetAllTransparencies();
        }
    }

    private void SetAllTransparencies()
    {
        var renderers = FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
        float transparencyOption = transparencyOptions[currTransparency];
        foreach( var sr in renderers )
        {
            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, transparencyOption);
        }
    }
}
