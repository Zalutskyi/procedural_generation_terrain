using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MeshGenerator : MonoBehaviour
{

    [Header("Dimensions")]
    [Tooltip("Size of the plane along the X axis.")]
    public float xSize;
    [Tooltip("Size of the plane along the Z axis.")]
    public float zSize;

    [Header("Material")]
    public Material material;
    private MeshRenderer meshRenderer;
    private MeshFilter meshFilter;
    private MeshCollider meshCollider;

    void Awake()
    {
    }

    public void GenerateNewMesh(int subdivisionsX, int subdivisionsZ)
    {

        meshRenderer = gameObject.AddComponent<MeshRenderer>();
        meshRenderer.material = material;
        meshFilter = gameObject.AddComponent<MeshFilter>();
        meshCollider = gameObject.AddComponent<MeshCollider>();

        Mesh mesh = new Mesh();
        meshFilter.mesh = mesh;

        Vector3[] vertices = new Vector3[(subdivisionsX + 1) * (subdivisionsZ + 1)];
        Vector2[] uv = new Vector2[vertices.Length];

        float xSubLength = xSize / (float)subdivisionsX;
        float zSubLength = zSize / (float)subdivisionsZ;

        for (int i = 0, z = 0; z <= subdivisionsZ; z++)
        {
            for (int x = 0; x <= subdivisionsZ; x++, i++)
            {
                vertices[i] = new Vector3(x * xSubLength, 0, z * zSubLength);
                uv[i] = new Vector2((float)x / subdivisionsX, (float)z / subdivisionsZ);
            }
        }

        mesh.vertices = vertices;
        mesh.uv = uv;

        int[] tris = new int[subdivisionsX * subdivisionsZ * 6];
        for (int ti = 0, vi = 0, y = 0; y < subdivisionsZ; y++, vi++)
        {
            for (int x = 0; x < subdivisionsX; x++, ti += 6, vi++)
            {
                tris[ti] = vi;
                tris[ti + 3] = tris[ti + 2] = vi + 1;
                tris[ti + 4] = tris[ti + 1] = vi + subdivisionsX + 1;
                tris[ti + 5] = vi + subdivisionsX + 2;
            }
        }

        mesh.triangles = tris;
        mesh.RecalculateNormals();
    }

}
