using UnityEngine;

public class UIPositionHelper : MonoBehaviour
{
    [SerializeField] RectTransform fishBowlTarget, addMenuTarget;
    [SerializeField] Transform fishBowl, addMenu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RectTransformUtility.ScreenPointToWorldPointInRectangle(fishBowlTarget, fishBowlTarget.position, Camera.main, out var newBowlPos );
        fishBowl.position = newBowlPos;

        RectTransformUtility.ScreenPointToWorldPointInRectangle(addMenuTarget, addMenuTarget.position, Camera.main, out var newAddMenuPos);
        addMenu.position = newAddMenuPos;
    }
}
