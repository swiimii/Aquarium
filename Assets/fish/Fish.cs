using System.Collections.Generic;
using NUnit.Framework;
using System.Collections;
using System.IO;
using UnityEngine;
using System.Net.NetworkInformation;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine.Rendering.Universal;

public class Fish : MonoBehaviour
{
    private SpriteRenderer sr;
    private Animator anim;
    [SerializeField] float targetSpeed = 1.5f;
    [SerializeField] Transform moveDirection;
    List<bool> modifiers;
    int textureIndex=0;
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
        public List<bool> modifiers;
        public int textureIndex;
    }

    public const int FISH_MODIFIER_MAX_COUNT = 12;

    // List of modifiers. Each modifier references an index
    // in the "modifiers" list wihtin FishData.
    public enum FishModifier
    {
        Negative=0,            // 12. in shader
        Pixelate=1,            // 13. in shader
        Hologram=2,            // 19. in shader
        ChromaticAbberation=3, // 20. in shader
        Glitch=4,              // 21. in shader
        Shiny=5,               // 24. in shader
        OverlayTexture=6,      // 26. in shader -- references textureIndex
        Distortion=7,          // 39. in shader
        WarpDistortion=8,      // 40. in shader
        Twist=9,              // 41. in shader
        FishEye=10,            // 44. in shader
        Pinch=11,              // 45. in shader
    }

    // All modifiers except OverlayTexture.
    List<FishModifier> simpleModifiers = new List<FishModifier>() {
            FishModifier.Negative, FishModifier.Pixelate,
            FishModifier.Hologram, FishModifier.ChromaticAbberation, FishModifier.Glitch,
            FishModifier.Shiny, FishModifier.Distortion, FishModifier.WarpDistortion,
            FishModifier.Twist, FishModifier.FishEye, FishModifier.Pinch };



    public void SetAllModifiers(List<bool> modifiers, int textureIndex)
    {
        sr.material = new Material(sr.material);
        this.modifiers = new List<bool>(modifiers);
        foreach( FishModifier modifierIndex in simpleModifiers )
        {
            if( (int)modifierIndex < this.modifiers.Count )
            {
                if( this.modifiers[(int)modifierIndex] )
                {
                    SetModifier( modifierIndex );
                }
            }
        }

        //if( this.modifiers[(int)FishModifier.OverlayTexture] )
        //{
        //    SetModifier( FishModifier.OverlayTexture, textureIndex );
        //}
    }

    public void SetModifier( FishModifier modifier, int textureIndex=0 )
    {
        switch( modifier )
        {
            case FishModifier.Negative:
                sr.material.SetFloat("_NegativeAmount", 1);
                break;
            case FishModifier.Pixelate:
                sr.material.SetFloat("_PixelateSize", 43);
                break;
            case FishModifier.Hologram:
                sr.material.SetFloat("_HologramStripesAmount", 0.042f);
                break;
            case FishModifier.ChromaticAbberation:
                sr.material.SetFloat("_ChromAberrAmount", 0.775f);
                break;
            case FishModifier.Glitch:
                sr.material.SetFloat("_GlitchAmount", 10.73f);
                break;
            case FishModifier.Shiny:
                sr.material.SetFloat("_ShineLocation", 0.291f);
                break;
            case FishModifier.OverlayTexture:
                sr.material.SetFloat("_OverlayBlend", 0.864f);
                // use textureIndex
                break;
            case FishModifier.Distortion:
                sr.material.SetFloat("_DistortAmount", .5f);
                break;
            case FishModifier.WarpDistortion:
                sr.material.SetFloat("_WarpStrength", 0.0243f);
                break;
            case FishModifier.Twist:
                sr.material.SetFloat("_TwistUvAmount", 0.069f);
                break;
            case FishModifier.FishEye:
                sr.material.SetFloat("_FishEyeUvAmount", 0.237f);
                break;
            case FishModifier.Pinch:
                sr.material.SetFloat("_PinchUvAmount", 0.101f);
                break;
            default:
                return;
        }

    }

    private void SaveFish()
    {
        FishData data = new FishData() { color = sr.color, size=transform.lossyScale, modifiers = this.modifiers, textureIndex=this.textureIndex };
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
        sr.sortingLayerID = SortingLayer.NameToID("UI");
    }

    public void SetPlayMode()
    {
        isInStore = false;
        GetComponent<Animator>().enabled = true;
        GetComponent<Collider2D>().enabled = false;
        sr.sortingLayerID = SortingLayer.NameToID("Fish");
        transform.parent = null;
    }
}
