using UnityEngine;

public class Clickable : MonoBehaviour
{
    [SerializeField] UnityEngine.Events.UnityEvent OnClick;

    private void OnMouseDown()
    {
        OnClick.Invoke();
    }
}
