using UnityEngine;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEditor;
using System.IO;


public enum TerrainVisualization
{
    Height,
    Heat,
    Moisture,
    Biome,
    VoronoiBiomes,
    StochasticBiomes,
    FuzzyClimatic
}

public enum GenerationMethod
{
    Perlin,
    DiamondSquare,
    Voronoi
}

public class TileGenerator : MonoBehaviour
{

    [Header("Method")]
    public GenerationMethod generationMethod;

    [Tooltip("Äכÿ אכדמנטעלף Diamond-Square נמחל³נ לא÷ בףעט 2^n")]
    [Header("Size")]
    public int sizeN;

    [Header("Height")]
    public float maxHeight = 1.0f;

    [Header("General Generation Parameters")]
    public bool reverse = false;

    [Header("DiamondSquare Parameters")]  
    public float diamondRoughness = 0.5f;
    


    [HideInInspector]
    public Vector2 offset;

    [Header("Perlin Parameters")]
    public float scale;
    public int textureResolution = 1;
   
    [Header("Voronoi Parameters")]
    public int pointCount;
    public int seed;
    public NoiseGenerator.Mode mode;

    static readonly ProfilerMarker PerlinMarker = new ProfilerMarker("TerrainGen.PerlinMap");
    static readonly ProfilerMarker DiamondSquareMarker = new ProfilerMarker("TerrainGen.DiamondSquareMap");
    static readonly ProfilerMarker VoronoiMarker = new ProfilerMarker("TerrainGen.VoronoiMap");

    [Header("Visualization")]
    public TerrainVisualization visualizationType;

    [Header("Terrain Types")]
    public TerrainType[] heightTerrainTypes;
    public TerrainType[] heatTerrainTypes;
    public TerrainType[] moistureTerrainTypes;

    [Header("Waves")]
    public Wave[] waves;
    public Wave[] heatWaves;
    public Wave[] moistureWaves;

    [Header("Curves")]
    public AnimationCurve heightCurve;

    private MeshRenderer tileMeshRenderer;
    private MeshFilter tileMeshFilter;
    private MeshCollider tileMeshCollider;
    private MeshGenerator meshGenerator;
    private MapGenerator mapGenerator;

    public TerrainData[,] dataMap;


    void Start()
    {

        NoiseGenerator.Initialize();

        int subdivisions = sizeN - 1;
        meshGenerator = GetComponent<MeshGenerator>();
        mapGenerator = FindObjectOfType<MapGenerator>();
        meshGenerator.GenerateNewMesh(subdivisions, subdivisions);

        tileMeshRenderer = GetComponent<MeshRenderer>();
        tileMeshFilter = GetComponent<MeshFilter>();
        tileMeshCollider = GetComponent<MeshCollider>();
        
        GenerateTile();
        
    }


    void GenerateTile()
    {

        float startTime = Time.realtimeSinceStartup;
        float[,] heightMap;
        if (generationMethod == GenerationMethod.Perlin)
        {
            float startTime1 = Time.realtimeSinceStartup;
            using (PerlinMarker.Auto())
            {
                heightMap = NoiseGenerator.GenerateNoiseMap(sizeN, scale, waves, offset, textureResolution, reverse);
            }

            float endTime1 = Time.realtimeSinceStartup;
            float elapsedTime1 = endTime1 - startTime1;

            Debug.Log($"×אס דוםונאצ³¿ ךאנעט גטסמע perlin: {elapsedTime1:F4} סוךףםה");

            Vector3[] verts = tileMeshFilter.mesh.vertices;
            for (int x = 0; x < sizeN; x++)
            {
                for (int z = 0; z < sizeN; z++)
                {
                    int index = (x * sizeN) + z;
                    verts[index].y = heightCurve.Evaluate(heightMap[x, z]) * maxHeight;
                }
            }
            tileMeshFilter.mesh.vertices = verts;
            tileMeshFilter.mesh.RecalculateBounds();
            tileMeshFilter.mesh.RecalculateNormals();

            tileMeshCollider.sharedMesh = tileMeshFilter.mesh;

            Texture2D heightMapTexture = TextureBuilder.BuildTexture(heightMap, heightTerrainTypes);

        }
        else if (generationMethod == GenerationMethod.DiamondSquare)
        {
            float startTime3 = Time.realtimeSinceStartup;

            using (DiamondSquareMarker.Auto())
            {
                heightMap = NoiseGenerator.GenerateDiamondSquareMap(sizeN, diamondRoughness, reverse);
            }

            float endTime3 = Time.realtimeSinceStartup;
            float elapsedTime3 = endTime3 - startTime3;

            Debug.Log($"×אס דוםונאצ³¿ ךאנעט גטסמע Diamond: {elapsedTime3:F4} סוךףםה");


            Vector3[] verts = tileMeshFilter.mesh.vertices;
            for (int x = 0; x < sizeN; x++)
            {
                for (int z = 0; z < sizeN; z++)
                {
                    int index = (x * sizeN) + z;
                    verts[index].y = heightCurve.Evaluate(heightMap[x, z]) * maxHeight;
                }
            }
            tileMeshFilter.mesh.vertices = verts;
            tileMeshFilter.mesh.RecalculateBounds();
            tileMeshFilter.mesh.RecalculateNormals();

            tileMeshCollider.sharedMesh = tileMeshFilter.mesh;

            Texture2D heightMapTexture = TextureBuilder.BuildTexture(heightMap, heightTerrainTypes);
        }

        else
        {
            float startTime2 = Time.realtimeSinceStartup;
            using (VoronoiMarker.Auto())
            {
                heightMap = NoiseGenerator.GenerateVoronoiMap(sizeN, pointCount, seed, mode, reverse);
            }

            float endTime2 = Time.realtimeSinceStartup;
            float elapsedTime2 = endTime2 - startTime2;

            Debug.Log($"×אס דוםונאצ³¿ ךאנעט גטסמע Voroniy: {elapsedTime2:F4} סוךףםה");

            Vector3[] verts = tileMeshFilter.mesh.vertices;
            for (int x = 0; x < sizeN; x++)
            {
                for (int z = 0; z < sizeN; z++)
                {
                    int index = (x * sizeN) + z;
                    verts[index].y = heightCurve.Evaluate(heightMap[x, z]) * maxHeight;
                }
            }
            tileMeshFilter.mesh.vertices = verts;
            tileMeshFilter.mesh.RecalculateBounds();
            tileMeshFilter.mesh.RecalculateNormals();

            tileMeshCollider.sharedMesh = tileMeshFilter.mesh;

            Texture2D heightMapTexture = TextureBuilder.BuildTexture(heightMap, heightTerrainTypes);
        }


        float endTime = Time.realtimeSinceStartup;
        float elapsedTime = endTime - startTime;

        Debug.Log($"Çאדאכüםטי קאס פמנלףגאםםÿ נוכü÷פף: {elapsedTime:F4} סוךףםה");

        float[,] heatMap = GenerateHeatMap(heightMap);
        float[,] moistureMap = GenerateMoistureMap(heightMap);
        float[,] statisticalNoiseMap = NoiseGenerator.GenerateNoiseMap(sizeN, scale, waves, offset, textureResolution, reverse);

        TerrainType[,] heatTerrainTypeMap = TextureBuilder.CreateTerrainTypeMap(heatMap, heatTerrainTypes);
        TerrainType[,] moistureTerrainTypeMap = TextureBuilder.CreateTerrainTypeMap(moistureMap, moistureTerrainTypes);
        CreateDataMap(heatTerrainTypeMap, moistureTerrainTypeMap);
        switch (visualizationType)
        {
            case TerrainVisualization.Height:
                tileMeshRenderer.material.mainTexture = TextureBuilder.BuildTexture(heightMap, heightTerrainTypes);
                break;
            case TerrainVisualization.Heat:
                tileMeshRenderer.material.mainTexture = TextureBuilder.BuildTexture(heatMap, heatTerrainTypes);
                break;
            case TerrainVisualization.Moisture:
                tileMeshRenderer.material.mainTexture = TextureBuilder.BuildTexture(moistureMap, moistureTerrainTypes);
                break;
            case TerrainVisualization.Biome:
                tileMeshRenderer.material.mainTexture = BiomeBuilder.instance.BuildTexture(heatTerrainTypeMap, moistureTerrainTypeMap);
                TreeSpawner.instance.Spawn(dataMap);
                break;
            case TerrainVisualization.VoronoiBiomes:
                tileMeshRenderer.material.mainTexture = BiomeBuilder.instance.BuildVoronoiBiomes(sizeN, pointCount, seed);
                CreateVoronoiDataMap(sizeN, pointCount, seed); 
                TreeSpawner.instance.Spawn(dataMap); 
                break;
            case TerrainVisualization.StochasticBiomes:
                tileMeshRenderer.material.mainTexture = BiomeBuilder.instance.BuildStatisticalTexture(statisticalNoiseMap);
                CreateStatisticalDataMap(statisticalNoiseMap);
                TreeSpawner.instance.Spawn(dataMap);
                break;
            case TerrainVisualization.FuzzyClimatic:
                tileMeshRenderer.material.mainTexture = BiomeBuilder.instance.BuildFuzzyTexture(heatMap, moistureMap);
                CreateFuzzyDataMap(heatMap, moistureMap);
                TreeSpawner.instance.Spawn(dataMap);
                break;

        }

    }


    void CreateDataMap(TerrainType[,] heatTerrainTypeMap, TerrainType[,] moistureTerrainTypeMap)
    {
        dataMap = new TerrainData[sizeN, sizeN];
        Vector3[] verts = tileMeshFilter.mesh.vertices;
        for (int x = 0; x < sizeN; x++)
        {
            for (int z = 0; z < sizeN; z++)
            {
                TerrainData data = new TerrainData();
                data.position = transform.position + verts[(x * sizeN) + z];
                data.heatTerrainType = heatTerrainTypeMap[x, z];
                data.moistureTerrainType = moistureTerrainTypeMap[x, z];
                data.biome = BiomeBuilder.instance.GetBiome(data.heatTerrainType, data.moistureTerrainType);

                dataMap[x, z] = data;
            }
        }
    }


    float[,] GenerateHeatMap(float[,] heightMap)
    {
        float[,] uniformHeatMap = NoiseGenerator.GenerateUniformNoiseMap(sizeN, transform.position.z * (sizeN / meshGenerator.xSize), (sizeN / 2) + 1);
        float[,] randomHeatMap = NoiseGenerator.GenerateNoiseMap(sizeN, scale, heatWaves, offset, textureResolution, reverse);
        float[,] heatMap = new float[sizeN, sizeN];

        float uniformWeight = 0.3f;
        float randomWeight = 0.7f;

        for (int x = 0; x < sizeN; x++)
        {
            for (int z = 0; z < sizeN; z++)
            {
                float combinedNoise = (uniformWeight * uniformHeatMap[x, z]) + (randomWeight * randomHeatMap[x, z]);

                combinedNoise -= 0.5f * heightMap[x, z];

                heatMap[x, z] = Mathf.Clamp(combinedNoise, 0.0f, 0.99f);
            }
        }
        return heatMap;
    }

    float[,] GenerateMoistureMap(float[,] heightMap)
    {
        float[,] moistureMap = NoiseGenerator.GenerateNoiseMap(sizeN, scale, moistureWaves, offset, textureResolution, reverse);

        for (int x = 0; x < sizeN; x++)
        {
            for (int z = 0; z < sizeN; z++)
            {
                moistureMap[x, z] -= 0.01f * heightMap[x, z];
            }
        }
        return moistureMap;
    }

    void CreateVoronoiDataMap(int size, int biomePointCount, int seed)
    {
        dataMap = new TerrainData[size, size];
        Vector3[] verts = tileMeshFilter.mesh.vertices;

        System.Random rand = new System.Random(seed);

        List<Vector2> centers = new List<Vector2>();
        List<Biome> biomeAssignments = new List<Biome>();

        for (int i = 0; i < biomePointCount; i++)
        {
            centers.Add(new Vector2(rand.Next(0, size), rand.Next(0, size)));

            Biome randomBiome = BiomeBuilder.instance.biomes[rand.Next(BiomeBuilder.instance.biomes.Length)];
            biomeAssignments.Add(randomBiome);
        }

        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++)
            {
                Vector2 pos = new Vector2(x, z);

                float minDist = float.MaxValue;
                int biomeIndex = 0;

                for (int i = 0; i < centers.Count; i++)
                {
                    float dist = Vector2.Distance(pos, centers[i]);
                    if (dist < minDist)
                    {
                        minDist = dist;
                        biomeIndex = i;
                    }
                }

                TerrainData data = new TerrainData();
                data.position = transform.position + verts[(x * size) + z];
                data.biome = biomeAssignments[biomeIndex]; 

                dataMap[x, z] = data;
            }
        }
    }


    void CreateStatisticalDataMap(float[,] statisticalNoiseMap)
    {

        int size = statisticalNoiseMap.GetLength(0);

        dataMap = new TerrainData[size, size];
        Vector3[] verts = tileMeshFilter.mesh.vertices;

        StatisticalBiomeRule[] rules = BiomeBuilder.instance.statisticalRules;
        Biome[] biomesList = BiomeBuilder.instance.biomes;

        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++)
            {
                float noiseValue = statisticalNoiseMap[x, z];
                BiomeType biomeType = BiomeType.None;

                foreach (StatisticalBiomeRule rule in rules)
                {
                    if (noiseValue <= rule.maxNoiseThreshold)
                    {
                        biomeType = rule.type;
                        break;
                    }
                }

                Biome biome = null;
                foreach (Biome b in biomesList)
                {
                    if (b.type == biomeType)
                    {
                        biome = b;
                        break;
                    }
                }

                TerrainData data = new TerrainData();
                int vertIndex = (x * size) + z;
                data.position = transform.position + verts[vertIndex];
                data.biome = biome;

                dataMap[x, z] = data;
            }
        }
    }

    void CreateFuzzyDataMap(float[,] heatMap, float[,] moistureMap)
    {
        int size = heatMap.GetLength(0);
        dataMap = new TerrainData[size, size];
        Vector3[] verts = tileMeshFilter.mesh.vertices;
        Dictionary<float, Biome> biomeMap = BiomeBuilder.instance.GetBiomeValueMap(); 
        List<float> sortedValues = new List<float>(biomeMap.Keys);
        sortedValues.Sort();

        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++)
            {
                float heatValue = heatMap[x, z];
                float moistureValue = moistureMap[x, z];
                float finalBiomeValue = BiomeBuilder.instance.CalculateFuzzyValue(heatValue, moistureValue);

                Biome biomeA = null;
                Biome biomeB = null;
                float blend = 0f;

                float lowerBound = 0f;
                float upperBound = 1f;

                for (int i = 0; i < sortedValues.Count; i++)
                {
                    if (finalBiomeValue >= sortedValues[i])
                    {
                        lowerBound = sortedValues[i];
                        biomeA = biomeMap[lowerBound];
                    }
                    if (finalBiomeValue < sortedValues[i] && i > 0)
                    {
                        upperBound = sortedValues[i];
                        biomeB = biomeMap[upperBound];
                        break;
                    }
                }

                if (biomeA != null && biomeB != null && lowerBound != upperBound)
                {
                    blend = (finalBiomeValue - lowerBound) / (upperBound - lowerBound);
                }

                float densityFactor = BiomeBuilder.instance.CalculateDensity(heatValue, moistureValue);

                TerrainData data = new TerrainData();
                data.position = transform.position + verts[(x * size) + z];
                data.biome = biomeA;
                data.biomeB = biomeB;
                data.BlendTime = blend;
                data.DensityFactor = densityFactor;

                dataMap[x, z] = data;
            }
        }
    }


}


[System.Serializable]
public class TerrainType
{
    public int index;
    [Range(0.0f, 1.0f)]
    public float threshold;
    public Gradient colorGradient;
    
}

public class TerrainData
{
    public Vector3 position;
    public TerrainType heatTerrainType;
    public TerrainType moistureTerrainType;
    public Biome biome;
    public Biome biomeB; 
    public float BlendTime; 
    public float DensityFactor;
}
