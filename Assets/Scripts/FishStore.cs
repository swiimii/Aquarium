using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class FishStore : MonoBehaviour
{
    [SerializeField] List<Transform> storeFishBowls = new List<Transform>();
    
    private List<int> maxModifiersPerBowl = new List<int>() { 1, Fish.FISH_MODIFIER_MAX_COUNT/2, Fish.FISH_MODIFIER_MAX_COUNT };
    private List<int> minModifiersPerBowl = new List<int>() { 0, Fish.FISH_MODIFIER_MAX_COUNT / 4, Fish.FISH_MODIFIER_MAX_COUNT / 2 };
    private List<int> pricePerBowl =        new List<int>() { 0, 250, 3000 };

    const long ticksPerHour = 36000000000;
    int generatedStore = 0;

    private void OnEnable()
    {
        GenerateCurrentStore();
    }

    public void GenerateCurrentStore()
    {
        var timeSeed = (int)( System.DateTime.Now.Ticks / ticksPerHour ) + InstallationId.s_installId;

        if( generatedStore != timeSeed )
        {
            // Remove old store
            foreach( var oldFish in FindObjectsByType<Fish>(FindObjectsSortMode.None) )
            {
                if(oldFish.isInStore )
                {
                    Destroy(oldFish.gameObject);
                }
            }

            // generate a new store!
            Random.InitState(timeSeed);
            for( int bowlIndex = 0; bowlIndex < storeFishBowls.Count; bowlIndex++ )
            {
                var fishId = timeSeed.ToString() + bowlIndex.ToString();
                var fish = FishSpawner.Singleton.GenerateFish(minModifiersPerBowl[bowlIndex], maxModifiersPerBowl[bowlIndex]);

                // Only spawn a fish if one with the same ID has not been generated before
                if( !File.Exists(Path.Combine(Helper.FISH_PATH, fishId + ".json")))
                {
                    var bowl = storeFishBowls[bowlIndex];
                    fish.transform.parent = transform;
                    var fish_c = fish.GetComponent<Fish>();
                    fish_c.fishId = fishId;
                    fish_c.rank = bowlIndex + 1; // 1, 2, 3
                    fish_c.SetStoreMode(pricePerBowl[bowlIndex]);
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
