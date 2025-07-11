using System.Collections.Generic;
using UnityEngine;

public class BowlMenu : MonoBehaviour
{
    [SerializeField] GameObject menuContainer;
    [SerializeField] List<GameObject> submenus;

    public void ToggleMenu()
    {
        menuContainer.SetActive(!menuContainer.activeInHierarchy);
        if( menuContainer.GetComponent<SpriteRenderer>() )
        {
            var sr = menuContainer.GetComponent<SpriteRenderer>();

            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, UITransparency.GameTransparency);
        }
        
        foreach (GameObject menu in submenus)
        {
            menu.SetActive(false);
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
