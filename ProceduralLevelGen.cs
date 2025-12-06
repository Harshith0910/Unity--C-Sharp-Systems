using UnityEngine;
using System.Collections.Generic;

public class ProceduralLevelGen : MonoBehaviour
{
    [Header("Asset Configuration")]
    public GameObject floorPrefab;
    public GameObject wallPrefab;
    public GameObject obstaclePrefab;

    [Header("Generation Settings")]
    public int gridWidth = 20;
    public int gridHeight = 20;
    [Range(0f, 1f)] public float obstacleDensity = 0.1f;
    public int seed = 12345;
    private Dictionary<Vector2, GameObject> generatedTiles;

    void Start()
    {
        generatedTiles = new Dictionary<Vector2, GameObject>();
        GenerateLevel(seed);
    }

    void GenerateLevel(int currentSeed)
    {
        Random.InitState(currentSeed);
        for (int x = 0; x < gridWidth; x++)
        {
            for (int z = 0; z < gridHeight; z++)
            {
                Vector3 position = new Vector3(x, 0, z);
                GameObject tileToSpawn = floorPrefab;

                if (x == 0 || x == gridWidth - 1 || z == 0 || z == gridHeight - 1)
                {
                    tileToSpawn = wallPrefab;
                }
                else if (Random.value < obstacleDensity)
                {
                    tileToSpawn = obstaclePrefab;
                }

                GameObject newTile = Instantiate(tileToSpawn, position, Quaternion.identity);
                newTile.transform.parent = this.transform;
            }
        }
        Debug.Log($"[TechArt System] Level Generated with {gridWidth * gridHeight} tiles.");
    }
}