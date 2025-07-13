using UnityEngine;

public class TransparencyHelper : MonoBehaviour
{
    private void OnEnable()
    {
        var TMP = GetComponent<TMPro.TMP_Text>();
        TMP.color = TMP.color - Color.black * TMP.color.a + Color.black * UITransparency.GameTransparency;
    }
}
