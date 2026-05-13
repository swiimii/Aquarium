using System.Collections.Generic;
using System.Collections;
using System.IO;
using UnityEngine;
using Unity.Jobs;
using Unity.Burst;
using Unity.Collections;

public class Fish : MonoBehaviour
{
    private SpriteRenderer sr;
    private Animator anim;
    private ParticleSystem ps;
    private AudioSource asrc;

    [SerializeField] float targetSpeed = 1.5f;
    [SerializeField] Transform moveDirection;
    List<bool> modifiers;
    int textureIndex = 0;
    Vector2 targetDirection;
    public bool isInStore = false;
    public FishSkin skin = FishSkin.SillyFish;
    [SerializeField] Sprite[] availableSkins;

    public string fishId;
    public int rank = 1;
    private int price = 0;

    float scoreProgress = 0;
    [SerializeField] AudioClip spawnSound;


    private void OnEnable()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        ps = GetComponent<ParticleSystem>();
        asrc = GetComponent<AudioSource>();
        StartCoroutine(SwitchDirection());

        // reset transparency
        sr.color = sr.color - Color.black * sr.color.a + Color.black * UITransparency.GameTransparency;
    }

    private void Start()
    {
        if(!isInStore)
        {
            PlaySound(spawnSound);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if( !isInStore )
        {
            var dt = Time.deltaTime;
            MoveFish(dt);
            KeepFishOnScreen();
            Score(dt);
        }
    }

    void Score(float deltaTime)
    {
        // 2x rank per minute for scoring
        scoreProgress += deltaTime * rank * 2 / 60;
        if(scoreProgress > 1)
        {
            scoreProgress -= 1;
            ScoreKeeper.IncrementScore(1);
            PlaySound(asrc.clip);
            ParticleSystem.MainModule ma = ps.main;

            // Decrease coin transparency faster -- it's far too noticeable when it's not the case.
            ma.startColor = new Color( ma.startColor.color.r, ma.startColor.color.g, ma.startColor.color.b, 0 ) + Color.black * UITransparency.GameTransparency * UITransparency.GameTransparency;
            ps.Play();
        }
    }

    void MoveFish( float deltaTime )
    {
        // Move Fish
        MoveFishJob job = new MoveFishJob()
        {
            moveDirection = moveDirection.position,
            position = transform.position,
            targetSpeed = targetSpeed,
            deltaTime = deltaTime,
            isFlipX = new NativeArray<bool>(1, Allocator.TempJob),
            positionDiff = new NativeArray<Unity.Mathematics.float3>(1, Allocator.TempJob),
        };

        job.Schedule().Complete();
        transform.position += (Vector3)job.positionDiff[0];
        sr.flipX = job.isFlipX[0];
        job.positionDiff.Dispose();
        job.isFlipX.Dispose();
        
        anim.SetFloat("HorizontalDirection", targetDirection.x, 2f, deltaTime);
        anim.SetFloat("VerticalDirection", targetDirection.y, 2f, deltaTime);
    }

    [BurstCompile]
    private struct MoveFishJob : IJob
    {
        public Unity.Mathematics.float3 moveDirection, position;
        public float targetSpeed, deltaTime;
        public NativeArray<bool> isFlipX;
        public NativeArray<Unity.Mathematics.float3> positionDiff;
        public void Execute()
        {
            var currentDirection = moveDirection - position;
            isFlipX[0] = currentDirection.x > 0;
            positionDiff[0] = targetSpeed * deltaTime * currentDirection;
        }
    }

    private void KeepFishOnScreen()
    {
        // Ensure fish doesn't get too far off the screen.
        var screenBottomLeft = Camera.main.ViewportToWorldPoint(Vector3.zero);
        var screenTopRight = Camera.main.ViewportToWorldPoint(Vector3.one);

        var fishWidth = sr.bounds.extents.x;
        var fishHeight = sr.bounds.extents.y;
        var result = new NativeArray<Unity.Mathematics.float3>(1, Allocator.TempJob);
        var job = new KeepFishOnScreenJob
        {
            fishWidth = fishWidth,
            fishHeight = fishHeight,
            screenBottomLeft = screenBottomLeft,
            screenTopRight = screenTopRight,
            fishPosition = transform.position,
            outputPosition = result
        };
        job.Schedule().Complete();
        transform.position = job.outputPosition[0];
        result.Dispose();

    }

    [BurstCompile]
    private struct KeepFishOnScreenJob : IJob
    {
        public float fishWidth, fishHeight;
        public Unity.Mathematics.float3 screenBottomLeft, screenTopRight, fishPosition;
        public NativeArray<Unity.Mathematics.float3> outputPosition;

        public void Execute()
        {
            // Consider switching to Unity.Mathematics.math.clamp()
            outputPosition[0] = new Unity.Mathematics.float3(
                                    Mathf.Clamp(fishPosition.x, screenBottomLeft.x + fishWidth, screenTopRight.x - fishWidth),
                                    Mathf.Clamp(fishPosition.y, screenBottomLeft.y + fishHeight, screenTopRight.y - fishHeight),
                                    fishPosition.z);
        }
    }
    // periodically change direction
    public IEnumerator SwitchDirection()
    {
        while(isActiveAndEnabled)
        {
            float newY = UnityEngine.Random.Range(-1, 2), newX = UnityEngine.Random.Range(-1, 2);
            targetDirection = new Vector2(newY, newX);

            // turn some amount of time between 5 and 10 seconds.
            float turnTime = 4f + UnityEngine.Random.value * 5f;
            yield return new WaitForSeconds(turnTime);
        }
    }

    private void OnMouseDown()
    {
        // Purchase fish
        if( ScoreKeeper.Singleton.SpendPoints(price))
        {
            SaveFish();
            SetPlayMode();
        }
    }

    public struct FishData 
    {
        public Color color;
        public Vector3 size;
        public FishSkin skin;
        public int rank;
        public List<bool> modifiers;
        public int textureIndex;
    }

    public const int FISH_MODIFIER_MAX_COUNT = 10;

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
        Distortion=6,          // 39. in shader
        WarpDistortion=7,      // 40. in shader
        FishEye=8,            // 44. in shader
        Pinch=9,              // 45. in shader
    }

    public enum FishSkin
    { 
        SillyFish=0,
        PufferFish=1,
        Shark=2,
        Turtle=3,
        SwordFish=4,
        MechaMinnow = 5
    }

    // most likely to get a sillyfish
    private FishSkin[] skinAvailability = {
        FishSkin.SillyFish,
        FishSkin.SillyFish,
        FishSkin.SillyFish,
        FishSkin.SillyFish,
        FishSkin.PufferFish,
        FishSkin.PufferFish,
        FishSkin.Shark,
        FishSkin.Shark,
        FishSkin.Turtle,
        FishSkin.Turtle,
        FishSkin.SwordFish,
        FishSkin.SwordFish,
        FishSkin.MechaMinnow,
    };
    public FishSkin GetSkinFromIndex( int index ) => skinAvailability[index];
    public int GetSkinEntropy() => skinAvailability.Length;

    public void SetSkin(FishSkin skin)
    {
        this.skin = skin;
        sr.sprite = availableSkins[(int)skin];
    }

    // All modifiers except OverlayTexture.
    List<FishModifier> simpleModifiers = new List<FishModifier>() {
            FishModifier.Negative, FishModifier.Pixelate,
            FishModifier.Hologram, FishModifier.ChromaticAbberation, FishModifier.Glitch,
            FishModifier.Shiny, FishModifier.Distortion, FishModifier.WarpDistortion,
            /*FishModifier.Twist,*/ FishModifier.FishEye, FishModifier.Pinch };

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
            case FishModifier.Distortion:
                sr.material.SetFloat("_DistortAmount", .5f);
                break;
            case FishModifier.WarpDistortion:
                sr.material.SetFloat("_WarpStrength", 0.0243f);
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
        FishData data = new FishData() { 
            color = new Color(sr.color.r, sr.color.g, sr.color.b, 1), // ensure we don't save the temporary transparency from game settings.
            size=transform.lossyScale,
            modifiers = this.modifiers,
            textureIndex=this.textureIndex,
            rank=this.rank, skin=skin };
        string fishFileName = Path.Combine(Helper.FISH_PATH, fishId.ToString() + ".json");
        if(!Directory.Exists(Helper.FISH_PATH))
        {
            Directory.CreateDirectory(Helper.FISH_PATH);
        }

        File.WriteAllText(Path.Combine(Helper.FISH_PATH, fishId.ToString() + ".json"), JsonUtility.ToJson(data));
    }

    public void SetStoreMode(int price)
    {
        isInStore = true;
        this.price = price;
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
        PlaySound(spawnSound);
    }

    public void PlaySound(AudioClip clip)
    {
        asrc.pitch = Random.Range(.6f, 1.5f);
        asrc.PlayOneShot(clip);
    }
}

