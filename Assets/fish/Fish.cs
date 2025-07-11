using System.Collections;
using System.IO;
using UnityEngine;

public class Fish : MonoBehaviour
{
    private SpriteRenderer sr;
    private Animator anim;
    [SerializeField] float targetSpeed = 1.5f;
    [SerializeField] Transform moveDirection;
    Vector2 targetDirection;
    public bool isInStore = false;
    public string fishId;

    private void OnEnable()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        StartCoroutine(SwitchDirection());
    }

    // Update is called once per frame
    void Update()
    {
        if(!isInStore)
        {
            MoveFish();
            KeepFishOnScreen();
        }
    }

    void MoveFish()
    {
        // Move Fish
        var currentDirection = moveDirection.position - transform.position;
        transform.position += targetSpeed * Time.deltaTime * currentDirection;
        sr.flipX = currentDirection.x > 0;
        var dt = Time.deltaTime;
        anim.SetFloat("HorizontalDirection", targetDirection.x, 2f, dt);
        anim.SetFloat("VerticalDirection", targetDirection.y, 2f, dt);
    }

    private void KeepFishOnScreen()
    {
        // Ensure fish doesn't get too far off the screen.
        var screenBottomLeft = Camera.main.ViewportToWorldPoint(Vector3.zero);
        var screenTopRight = Camera.main.ViewportToWorldPoint(Vector3.one);

        var fishWidth = sr.bounds.extents.x;
        var fishHeight = sr.bounds.extents.y;
        transform.position = new Vector3(
                                    Mathf.Clamp(transform.position.x, screenBottomLeft.x + fishWidth, screenTopRight.x - fishWidth),
                                    Mathf.Clamp(transform.position.y, screenBottomLeft.y + fishHeight, screenTopRight.y - fishHeight),
                                    transform.position.z);
    }

    // periodically change direction
    public IEnumerator SwitchDirection()
    {
        while(isActiveAndEnabled)
        {
            // turn some amount of time between 5 and 10 seconds.
            float turnTime = 4f + Random.value * 5f;
            yield return new WaitForSeconds(turnTime);

            float newY = Random.Range(-1, 2), newX = Random.Range(-1, 2);
            targetDirection = new Vector2(newY, newX);
        }
    }

    private void OnMouseDown()
    {
        // Purchase fish
        SaveFish();
        SetPlayMode();
    }

    public struct FishData 
    {
        public Color color;
        public Vector3 size;
    }

    private void SaveFish()
    {
        FishData data = new FishData() { color = sr.color, size=transform.lossyScale };
        string fishFileName = Path.Combine(Helper.FISH_PATH, fishId.ToString() + ".json");
        if(!Directory.Exists(Helper.FISH_PATH))
        {
            Directory.CreateDirectory(Helper.FISH_PATH);
        }

        File.WriteAllText(Path.Combine(Helper.FISH_PATH, fishId.ToString() + ".json"), JsonUtility.ToJson(data));
    }

    public void SetStoreMode()
    {
        isInStore = true;
        GetComponent<Animator>().enabled = false;
        GetComponent<Collider2D>().enabled = true;
    }

    public void SetPlayMode()
    {
        isInStore = false;
        GetComponent<Animator>().enabled = true;
        GetComponent<Collider2D>().enabled = false;
        transform.parent = null;
    }
}
