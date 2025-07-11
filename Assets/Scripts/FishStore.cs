using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class FishStore : MonoBehaviour
{
    [SerializeField] List<Transform> storeFishBowls = new List<Transform>();
    
    const long ticksPerHour = 36000000000;
    int generatedStore = 0;

    private void OnEnable()
    {
        GenerateCurrentStore();
    }

    public void GenerateCurrentStore()
    {
        var timeSeed = (int)( System.DateTime.Now.Ticks / ticksPerHour );

        if( generatedStore != timeSeed )
        {
            // generate a new store!
            Random.InitState(timeSeed);
            for( int bowlIndex = 0; bowlIndex < storeFishBowls.Count; bowlIndex++ )
            {
                var fishId = timeSeed.ToString() + bowlIndex.ToString();
                var fish = FishSpawner.Singleton.GenerateFish();

                // Only spawn a fish if one with the same ID has not been generated before
                if( !File.Exists(Path.Combine(Helper.FISH_PATH, fishId + ".json")))
                {
                    var bowl = storeFishBowls[bowlIndex];
                    fish.transform.parent = transform;
                    var fish_c = fish.GetComponent<Fish>();
                    fish_c.fishId = fishId;
                    fish_c.SetStoreMode();
                    fish.transform.position = bowl.position;
                }
                else
                {
                    // Destroy the fish we created.
                    // This ensures the store is created with the same Random seed every time
                    // and we don't lose our expected fish order.
                    Destroy(fish);
                }
            }

            generatedStore = timeSeed;
        }
    }
}
