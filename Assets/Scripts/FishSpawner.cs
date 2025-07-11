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
        newFish.transform.position += newFish.transform.forward * newFish.transform.localScale.z;
        // Larger fish should appear behind smaller fish

        // Randomize Hat

        // Randomize Shader Count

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
