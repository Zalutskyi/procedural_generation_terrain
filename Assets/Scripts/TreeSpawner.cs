using UnityEngine;

public class TreeSpawner : MonoBehaviour
{
    public static TreeSpawner instance;
    public float maxTreeOffset = 1f;

    [Range(0.0f, 1.0f)]
    public float spawnChance = 0.2f; 

    void Awake()
    {
        instance = this;
    }


    public void Spawn(TerrainData[,] dataMap)
    {
        if (dataMap == null) return;

        int size = dataMap.GetLength(0);

        for (int x = 1; x < size - 1; x++)
        {
            for (int z = 1; z < size - 1; z++)
            {
                var data = dataMap[x, z];

                float finalSpawnChance;

                if (data.DensityFactor > 0.001f)
                {
                   
                    finalSpawnChance = spawnChance * data.DensityFactor;
                }
                else
                {

                    finalSpawnChance = spawnChance;
                }

                if (finalSpawnChance <= 0.001f) continue;

                GameObject[] prefabsA = (data.biome != null && data.biome.spawnPrefabs) ? data.biome.spawnablePrefabs : null;
                GameObject[] prefabsB = (data.biomeB != null && data.biomeB.spawnPrefabs) ? data.biomeB.spawnablePrefabs : null;

                if (prefabsA == null && prefabsB == null) continue;

                if (Random.value < finalSpawnChance)
                {
                    GameObject[] finalPrefabs;

                    if (data.biomeB != null && data.biome != null)
                    {
                        if (Random.value < data.BlendTime)
                        {
                            finalPrefabs = prefabsB;
                        }
                        else
                        {
                            finalPrefabs = prefabsA;
                        }
                    }
                    else if (data.biome != null)
                    {
                        finalPrefabs = prefabsA;
                    }
                    else
                    {
                        continue;
                    }

                    if (finalPrefabs != null && finalPrefabs.Length > 0)
                    {
                        SpawnTree(data.position, finalPrefabs);
                    }
                }
            }
        }
    }

    void SpawnTree(Vector3 position, GameObject[] availablePrefabs)
    {

        float offsetX = Random.Range(-maxTreeOffset, maxTreeOffset);
        float offsetZ = Random.Range(-maxTreeOffset, maxTreeOffset);

        Vector3 startPos = new Vector3(position.x + offsetX, position.y + 10f, position.z + offsetZ);
        GameObject tree = Instantiate(
            availablePrefabs[Random.Range(0, availablePrefabs.Length)],
            startPos,
            Quaternion.identity
        );
        if (Physics.Raycast(startPos, Vector3.down, out RaycastHit hit, 100f))
        {
            tree.transform.position = new Vector3(hit.point.x, hit.point.y - 0.02f, hit.point.z);
        }
        else
        {
            Destroy(tree);
        }
    }
}
