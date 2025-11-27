using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum BiomeType
{
    Desert,
    Tundra,
    Savanna,
    Forest,
    Rainforest,
    None
}
public class BiomeBuilder : MonoBehaviour
{
    public Biome[] biomes;
    public BiomeRow[] tableRows;
    public static BiomeBuilder instance;
    public StatisticalBiomeRule[] statisticalRules;

    [Header("Fuzzy Logic Settings")]
    public FuzzyRule[] fuzzyRules;

    [Header("Fuzzy Density Rules")]
    public FuzzyDensityRule[] fuzzyDensityRules;

    void Awake()
    {
        instance = this;
    }

    public Biome GetBiomeObjectByType(BiomeType type)
    {
        foreach (Biome b in biomes)
        {
            if (b.type == type)
            {
                return b;
            }
        }
        return null;
    }

    public Texture2D BuildTexture(TerrainType[,] heatMapTypes, TerrainType[,] moistureMapTypes)
    {
        int size = heatMapTypes.GetLength(0);
        Color[] pixels = new Color[size * size];
        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++)
            {
                int index = (x * size) + z;
                int heatMapIndex = heatMapTypes[x, z].index;
                int moistureMapIndex = moistureMapTypes[x, z].index;
                BiomeType targetType = tableRows[moistureMapIndex].tableColumns[heatMapIndex];

                Biome biome = GetBiomeObjectByType(targetType);

                if (biome != null)
                {
                    pixels[index] = biome.color;
                }
                else
                {
                    pixels[index] = Color.magenta; 
                }
            }
        }
        
        return TextureBuilder.CreateFinalTexture(pixels, size);
    }

    public Texture2D BuildFuzzyTexture(float[,] heatMap, float[,] moistureMap)
    {
        int size = heatMap.GetLength(0);
        Color[] pixels = new Color[size * size];

        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++)
            {
                float heatValue = heatMap[x, z]; 
                float moistureValue = moistureMap[x, z]; 

                float weightedBiomeSum = 0f;
                float totalWeight = 0f;

                foreach (var rule in fuzzyRules)
                {

                    float mu_heat = rule.heatSet.GetMembership(heatValue);
                    float mu_moisture = rule.moistureSet.GetMembership(moistureValue);
                    float ruleStrength = Mathf.Min(mu_heat, mu_moisture);

                    weightedBiomeSum += ruleStrength * rule.resultValue;
                    totalWeight += ruleStrength;
                }

                float finalBiomeValue = 0f;
                if (totalWeight > 0f)
                {
                    finalBiomeValue = weightedBiomeSum / totalWeight;
                }

                Color finalColor = Color.Lerp(Color.blue, Color.red, finalBiomeValue);

                pixels[x * size + z] = finalColor;

            }
        }

        return TextureBuilder.CreateFinalTexture(pixels, size);
    }

    public Texture2D BuildVoronoiBiomes(int size, int biomePointCount, int seed)
    {
        System.Random rand = new System.Random(seed);

        List<Vector2> centers = new List<Vector2>();
        List<Biome> biomeAssignments = new List<Biome>();

        for (int i = 0; i < biomePointCount; i++)
        {
            centers.Add(new Vector2(rand.Next(0, size), rand.Next(0, size)));
            Biome randomBiome = biomes[rand.Next(biomes.Length)];
            biomeAssignments.Add(randomBiome);
        }

        Color[] pixels = new Color[size * size];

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
                pixels[x * size + z] = biomeAssignments[biomeIndex].color;
            }
        }

        return TextureBuilder.CreateFinalTexture(pixels, size);
    }

    public Texture2D BuildStatisticalTexture(float[,] noiseMap)
    {
        int size = noiseMap.GetLength(0);
        Color[] pixels = new Color[size * size];

        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++)
            {
                float noiseValue = noiseMap[x, z]; 
                BiomeType biomeType = BiomeType.None; 

                foreach (StatisticalBiomeRule rule in statisticalRules)
                {
                    if (noiseValue <= rule.maxNoiseThreshold)
                    {
                        biomeType = rule.type;
                        break;
                    }
                }

                Biome biome = GetBiomeObjectByType(biomeType);
                Color biomeColor = (biome != null) ? biome.color : Color.magenta;

                int index = (x * size) + z;
                pixels[index] = biomeColor;
            }
        }

        return TextureBuilder.CreateFinalTexture(pixels, size);
    }

    public float CalculateFuzzyValue(float heatValue, float moistureValue)
    {
        float weightedBiomeSum = 0f;
        float totalWeight = 0f;

        foreach (var rule in fuzzyRules)
        {
            float mu_heat = rule.heatSet.GetMembership(heatValue);
            float mu_moisture = rule.moistureSet.GetMembership(moistureValue);
            float ruleStrength = Mathf.Min(mu_heat, mu_moisture);

            weightedBiomeSum += ruleStrength * rule.resultValue;
            totalWeight += ruleStrength;
        }

        if (totalWeight > 0f)
        {
            return weightedBiomeSum / totalWeight; 
        }

        return 0f;
    }

    public Dictionary<float, Biome> GetBiomeValueMap()
    {
        Dictionary<float, Biome> biomeMap = new Dictionary<float, Biome>();
        foreach (var rule in fuzzyRules)
        {
            Biome resultBiomeObject = GetBiomeObjectByType(rule.resultBiome); 

            if (resultBiomeObject != null && !biomeMap.ContainsKey(rule.resultValue))
            {
                biomeMap.Add(rule.resultValue, resultBiomeObject);
            }
        }
        return biomeMap;
    }


    public float CalculateDensity(float heatValue, float moistureValue)
    {
        float weightedDensitySum = 0f;
        float totalWeight = 0f;

        foreach (var rule in fuzzyDensityRules)
        {
            float mu_heat = rule.heatSet.GetMembership(heatValue);
            float mu_moisture = rule.moistureSet.GetMembership(moistureValue);
            float ruleStrength = Mathf.Min(mu_heat, mu_moisture);

            weightedDensitySum += ruleStrength * rule.resultDensity;
            totalWeight += ruleStrength;
        }

        if (totalWeight > 0f)
        {
            return weightedDensitySum / totalWeight;
        }

        return 0f; 
    }

    public Biome GetBiome(TerrainType heatTerrainType, TerrainType moistureTerrainType)
    {
        BiomeType targetType = tableRows[moistureTerrainType.index].tableColumns[heatTerrainType.index];
        return GetBiomeObjectByType(targetType);
    }
}
[System.Serializable]
public class BiomeRow
{
    public BiomeType[] tableColumns;
}
[System.Serializable]
public class Biome
{
    public BiomeType type;
    public Color color;
    public bool spawnPrefabs;
    public GameObject[] spawnablePrefabs;
}

[System.Serializable]
public class StatisticalBiomeRule
{
    public BiomeType type;
    [Tooltip("Правила мають бути відсортовані")]
    [Range(0f, 1f)]
    public float maxNoiseThreshold;
}


[System.Serializable]
public class FuzzySet
{
    public float a; 
    public float b; 
    public float c;
    public float d;

    public float GetMembership(float value)
    {
        if (value <= a || value >= d) return 0f;
        if (value >= b && value <= c) return 1f;
        if (value > a && value < b) return (value - a) / (b - a); 
        if (value > c && value < d) return (d - value) / (d - c); 
        return 0f;
    }
}


[System.Serializable]
public class FuzzyRule
{
    public FuzzySet heatSet; 
    public FuzzySet moistureSet; 

    public BiomeType resultBiome;
    public float resultValue; 
}

[System.Serializable]
public class FuzzyDensityRule
{
    public FuzzySet heatSet;
    public FuzzySet moistureSet;

    [Range(0f, 1f)]
    public float resultDensity;
}