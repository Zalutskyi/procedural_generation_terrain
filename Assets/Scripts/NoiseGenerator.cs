using UnityEngine;
using System.Collections.Generic;

public class NoiseGenerator
{

    private static float[,] NormalizeMap(float[,] map, int size)
    {
        float min = float.MaxValue;
        float max = float.MinValue;
        int length = size;

        foreach (float val in map)
        {
            if (val < min) min = val;
            if (val > max) max = val;
        }

        if (max - min < 0.0001f)
        {
            return map;
        }

        for (int i = 0; i < length; i++)
        {
            for (int j = 0; j < length; j++)
            {
                map[i, j] = Mathf.InverseLerp(min, max, map[i, j]);
            }
        }
        return map;
    }

    private static float[,] InvertMap(float[,] map, int size)
    {
        int length = size;
        for (int i = 0; i < length; i++)
        {
            for (int j = 0; j < length; j++)
            {
                map[i, j] = 1.0f - map[i, j];
            }
        }
        return map;
    }

    public static float[,] GenerateDiamondSquareMap(int size, float roughness, bool reverse =false)
    {
        int length = size + 1;
        float[,] map = new float[length, length];

       
        map[0, 0] = UnityEngine.Random.value;
        map[0, size] = UnityEngine.Random.value;
        map[size, 0] = UnityEngine.Random.value;
        map[size, size] = UnityEngine.Random.value;

        int stepSize = size;
        float height = 1.0f;

        while (stepSize > 1)
        {
            int halfStep = stepSize / 2;

          
            for (int x = 0; x < size; x += stepSize)
            {
                for (int y = 0; y < size; y += stepSize)
                {
                    float avg = (map[x, y] + map[x + stepSize, y] + map[x, y + stepSize] + map[x + stepSize, y + stepSize]) / 4.0f;
                    map[x + halfStep, y + halfStep] = avg + UnityEngine.Random.Range(-height, height);
                }
            }

            for (int x = 0; x <= size; x += halfStep)
            {
                for (int y = (x + halfStep) % stepSize; y <= size; y += stepSize)
                {
                    float sum = 0f;
                    int count = 0;

                    if (x - halfStep >= 0)
                    {
                        sum += map[x - halfStep, y];
                        count++;
                    }
                    if (x + halfStep <= size)
                    {
                        sum += map[x + halfStep, y];
                        count++;
                    }
                    if (y - halfStep >= 0)
                    {
                        sum += map[x, y - halfStep];
                        count++;
                    }
                    if (y + halfStep <= size)
                    {
                        sum += map[x, y + halfStep];
                        count++;
                    }

                    float avg = sum / count;
                    map[x, y] = avg + UnityEngine.Random.Range(-height, height);
                }
            }

            stepSize /= 2;
            height *= roughness;
        }


        map = NormalizeMap(map, length);

        if (reverse==true)
        {
            map = InvertMap(map, length);
        }

        return map;
    }

    private static bool initialized = false;
    private static int[] permutation;
    private static float Fade(float t)
    {
        return t * t * t * (t * (t * 6 - 15) + 10);
    }

    private static float Lerp(float a, float b, float t)
    {
        return a + t * (b - a);
    }

    static Vector2[] gradients = {
        new Vector2(1,1), new Vector2(-1,1), new Vector2(1,-1), new Vector2(-1,-1),
        new Vector2(1,0), new Vector2(-1,0), new Vector2(0,1), new Vector2(0,-1)
    };

    private static float Perlin(float x, float y)
    {
        int x0 = Mathf.FloorToInt(x);
        int y0 = Mathf.FloorToInt(y);
        int x1 = x0 + 1;
        int y1 = y0 + 1;

        float sx = x - x0;
        float sy = y - y0;

        Vector2 g00 = GetGradient(x0, y0);
        Vector2 g10 = GetGradient(x1, y0);
        Vector2 g01 = GetGradient(x0, y1);
        Vector2 g11 = GetGradient(x1, y1);

        Vector2 d00 = new Vector2(x - x0, y - y0);
        Vector2 d10 = new Vector2(x - x1, y - y0);
        Vector2 d01 = new Vector2(x - x0, y - y1);
        Vector2 d11 = new Vector2(x - x1, y - y1);

        float dot00 = Vector2.Dot(g00, d00);
        float dot10 = Vector2.Dot(g10, d10);
        float dot01 = Vector2.Dot(g01, d01);
        float dot11 = Vector2.Dot(g11, d11);

        float u = Fade(sx);
        float v = Fade(sy);

        float ix0 = Mathf.Lerp(dot00, dot10, u);
        float ix1 = Mathf.Lerp(dot01, dot11, u);
        float value = Mathf.Lerp(ix0, ix1, v);

        return (value + 1f) / 2f; 
    }

 

    private static Vector2 GetGradient(int x, int y)
    {
        int hash = permutation[(x & 255) + permutation[y & 255]];
        return gradients[hash % gradients.Length];
    }
    public static void Initialize()
    {
        System.Random rng = new System.Random(); 

        int[] basePermutation = new int[256];
        for (int i = 0; i < 256; i++) basePermutation[i] = i;

      
        for (int i = 255; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            int temp = basePermutation[i];
            basePermutation[i] = basePermutation[j];
            basePermutation[j] = temp;
        }

        permutation = new int[512];
        for (int i = 0; i < 512; i++)
        {
            permutation[i] = basePermutation[i % 256];
        }

        initialized = true;
    }
    public static float[,] GenerateNoiseMap(int noiseSampleSize, float scale , Wave[] waves, Vector2 offset, int resolution = 1, bool reverse = false)
    {
        if (!initialized)
        {
            Initialize(); 
        }
        List<Wave> activeWaves = new List<Wave>(waves);

        if (activeWaves.Count == 0)
        {
            activeWaves.Add(new Wave { amplitude = 1.0f, frequency = 1.0f, seed = 0f });
        }

        float[,] noiseMap = new float[noiseSampleSize * resolution , noiseSampleSize * resolution];
        for (int x = 0; x < noiseSampleSize * resolution; x++)
        {
            for (int y = 0; y < noiseSampleSize * resolution; y++)
            {

                float samplePosX = ((float)x / scale / (float)resolution) + offset.y;
                float samplePosY = ((float)y / scale / (float)resolution) + offset.x;

                float noise = 0.0f;
                float normalization = 0.0f;
                foreach (Wave wave in activeWaves)
                {
                    noise += wave.amplitude * Perlin(samplePosX * wave.frequency + wave.seed, samplePosY * wave.frequency + wave.seed);
                    normalization += wave.amplitude;
                }

                if (normalization > 0.0f)
                {
                    noise /= normalization;
                }
                else
                {
                    noise = 0.5f;
                }
                noiseMap[x, y] = noise;
            }
            
        }

        if (reverse==true)
        {
            noiseMap = InvertMap(noiseMap, noiseSampleSize * resolution);
        }

        return noiseMap;
    }

    public static float[,] GenerateVoronoiMap(int size, int pointCount = 2, int seed = 0, Mode mode = Mode.Nearest , bool reverse=false)
    {
        float[,] map = new float[size, size];
        System.Random rand = (seed == 0) ? new System.Random() : new System.Random(seed);

        Vector2[] points;

        if (mode == Mode.Nearest)
        {
            points = new Vector2[pointCount];
            for (int i = 0; i < pointCount; i++)
            {
                points[i] = new Vector2(rand.Next(0, size), rand.Next(0, size));
            }
        }
        else
        {
            points = new Vector2[2];
            points[0] = new Vector2(rand.Next(0, size), rand.Next(0, size));
            points[1] = new Vector2(rand.Next(0, size), rand.Next(0, size));
        }

        float min = float.MaxValue;
        float max = float.MinValue;

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                Vector2 pos = new Vector2(x, y);
                float h = 0f;

                if (mode == Mode.Nearest)
                {
                    float nearestDist = float.MaxValue;
                    foreach (var p in points)
                    {
                        float dist = Vector2.Distance(pos, p);
                        if (dist < nearestDist) nearestDist = dist;
                    }
                    h = nearestDist;
                }
                else
                {
                    float d1 = Vector2.Distance(pos, points[0]);
                    float d2 = Vector2.Distance(pos, points[1]);

                    if (mode == Mode.Difference) h = d2 - d1;
                    else if (mode == Mode.Average) h = (d1 + d2) / 2f;
                }

                map[x, y] = h;

                if (map[x, y] < min) min = map[x, y];
                if (map[x, y] > max) max = map[x, y];
            }
        }

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                map[x, y] = Mathf.InverseLerp(min, max, map[x, y]);
            }
        }

        if (reverse==true)
        {
            map = InvertMap(map, size);
        }

        return map;
    }

    public enum Mode
    {
        Nearest,   
        Difference, 
        Average     
    }


    public static float[,] GenerateUniformNoiseMap(int size, float vertexOffset, float maxVertexDistance)
    {
        float[,] noiseMap = new float[size, size];
        float center = size / 2f;

        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++)
            {
                float distance_from_center = Mathf.Abs(z - center);

                float normalized_distance = distance_from_center / center;

                float heat_gradient = 1.0f - normalized_distance;

                noiseMap[x, z] = heat_gradient;
            }
        }

        return noiseMap;
    }

}

[System.Serializable]
public class Wave
{
    public float seed;
    public float frequency;
    public float amplitude;
}