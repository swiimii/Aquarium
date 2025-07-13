using UnityEngine;
using UnityEngine.InputSystem;

public class AudioSlider : MonoBehaviour
{
    [SerializeField] float value;
    [SerializeField] GameObject handle;
    private void OnMouseDown()
    {
        SetAudio(value);
    }

    private void OnMouseEnter()
    {
        if( Mouse.current.leftButton.isPressed )
        {
            SetAudio(value);
        }
    }

    private void SetAudio(float value)
    {
        handle.transform.position = GetComponent<Collider2D>().bounds.center + Vector3.back * .2f; // ensure it's in front
        AudioHelper.Singleton.ModifyValue(value);
    }
}
