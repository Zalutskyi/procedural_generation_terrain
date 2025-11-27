using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    public TileGenerator tilePrefab;

    void Start()
    {
        GerenateTile();
    }
    void GerenateTile()
    {
        float tileSize = tilePrefab.GetComponent<MeshGenerator>().xSize;
        GameObject tileObj = Instantiate(tilePrefab.gameObject, transform);
        tileObj.transform.position = Vector3.zero;
        float offsetRate = (tilePrefab.sizeN - 1) / tilePrefab.scale;
        tileObj.GetComponent<TileGenerator>().offset = Vector2.zero;
    }
}
