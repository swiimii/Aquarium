using System;
using UnityEngine;

public class InstallationId : MonoBehaviour
{
    public static int s_installId { get; private set; }

    void Awake()
    {
        if( PlayerPrefs.HasKey("InstallationID") )
        {
            s_installId = PlayerPrefs.GetInt("InstallationID");
        }
        else
        {
            s_installId = Guid.NewGuid().GetHashCode();
            PlayerPrefs.SetInt("InstallationID", s_installId);
            PlayerPrefs.Save(); // Save changes immediately
        }
        Debug.Log($"Installation ID: {s_installId}");
    }
}