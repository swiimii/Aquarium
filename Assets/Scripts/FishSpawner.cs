using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    public GameObject fishPrefab;
    public static FishSpawner Singleton;
    private void Start()
    {
        Singleton = this;

        // Spawn all saved fish
        SpawnSavedFishes();
    }

    public void SpawnFish()
    {
        GenerateFish();
    }

    public GameObject GenerateFish()
    {
        var newFish = Instantiate(fishPrefab);
        var sr = newFish.GetComponent<SpriteRenderer>();

        // Randomize Color, with standard transparency
        sr.color = new Color(Random.value, Random.value, Random.value, UITransparency.GameTransparency);

        // Randomize Speed

        // Randomize Size
        newFish.transform.localScale = Vector3.one * Random.Range(0.3f, 1f);
        
        // Larger fish should appear behind smaller fish
        newFish.transform.position += newFish.transform.forward * newFish.transform.localScale.z;

        // Randomize Hat

        // Randomize Modifier Count
        var count = Random.Range(0, Fish.FISH_MODIFIER_MAX_COUNT );

        // Randomize Chosen Modifiers
        List<int> availableModifiers = new List<int>(Fish.FISH_MODIFIER_MAX_COUNT);
        for( int i = 0; i < Fish.FISH_MODIFIER_MAX_COUNT; i++ ) availableModifiers.Add(i); // 1, 2, 3... 11 (or highest fish modifier)

        List<bool> chosenModifiers = new List<bool>(Fish.FISH_MODIFIER_MAX_COUNT);
        for( int i = 0; i < Fish.FISH_MODIFIER_MAX_COUNT; i++ ) chosenModifiers.Add(false); // false, false, false... (or highest fish modifier)

        for(int i = 0; i < count; i++ )
        {
            int modIndex = Random.Range(0, Fish.FISH_MODIFIER_MAX_COUNT - i);
            chosenModifiers[availableModifiers[modIndex]] = true;
            availableModifiers.RemoveAt(modIndex);
        }

        // Randomize Texture Int (if implemented)
        int textureIndex = 0;

        newFish.GetComponent<Fish>().SetAllModifiers(chosenModifiers, textureIndex); 

        return newFish;
    }

    public void SpawnSavedFishes()
    {
        var files = Directory.EnumerateFiles(Helper.FISH_PATH);
        foreach( var file in files )
        {
            try
            {
                Fish.FishData fishData = JsonUtility.FromJson<Fish.FishData>(File.ReadAllText(file));
                var newFish = Instantiate(fishPrefab);
                if( fishData.modifiers.Count != 0 )
                {
                    newFish.GetComponent<Fish>().SetAllModifiers(fishData.modifiers, fishData.textureIndex);
                }
                var sr = newFish.GetComponent<SpriteRenderer>();
                sr.color = fishData.color;
                newFish.transform.localScale = fishData.size;
                newFish.transform.position += newFish.transform.forward * newFish.transform.localScale.z;
            }
            catch(System.Exception e )
            {
                Debug.LogException(e);
            }
        }
    }
}
