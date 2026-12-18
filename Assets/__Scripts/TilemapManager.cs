using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapManager : MonoBehaviour
{

    static public Tile[] DELVER_TILES;
    static public Dictionary<char, Tile> COLL_TILE_DICT;

    [Header("Inscribed")]
    public Tilemap visualMap;
    public Tilemap collisionMap;

    private TileBase[] visualTileBaseArray;
    private TileBase[] collTileBaseArray;
    private void Awake()
    {
        LoadTiles();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ShowTiles();
    }

    void LoadTiles()
    {
        int num;

        Tile[] tempTiles = Resources.LoadAll<Tile>("Tiles_Visual"); 

        DELVER_TILES = new Tile[tempTiles.Length];
        for (int i = 0; i < tempTiles.Length; i++)
        {
            string[] bits = tempTiles[i].name.Split('_');
            if (int.TryParse(bits[1], out num))
            {
                DELVER_TILES[num] = tempTiles[i];
            }
            else
            {
                Debug.LogError("Failed to parse num of: " + tempTiles[i].name);
            }
        }
        Debug.Log("Parsed " + DELVER_TILES.Length + " tiles into TILES_VISUAL.");

        tempTiles = Resources.LoadAll<Tile>("Tiles_Collision");
        COLL_TILE_DICT = new Dictionary<char, Tile>();
        for (int i = 0; i < tempTiles.Length; i++)
        {
            char c = tempTiles[i].name[0];
            COLL_TILE_DICT.Add(c, tempTiles[i]);
        }
        Debug.Log("COLL_TILE_DICT contains " + COLL_TILE_DICT.Count + " tiles.");
    }

    void ShowTiles()
    {
        Debug.Log("Show Tiles Called...");
        visualTileBaseArray = GetMapTiles();
        visualMap.SetTilesBlock(MapInfo.GET_MAP_BOUNDS(), visualTileBaseArray);
        collTileBaseArray = GetCollisionTiles();
        collisionMap.SetTilesBlock(MapInfo.GET_MAP_BOUNDS(), collTileBaseArray);
    }

    public TileBase[] GetMapTiles()
    {
        Debug.Log("Getting Map Tiles.");
        int tileNum;
        Tile tile;
        TileBase[] mapTiles = new TileBase[MapInfo.W * MapInfo.H];
        Debug.Log("MapInfo.H: " + MapInfo.H);
        for (int y = 0; y < MapInfo.H; y++)
        {
            Debug.Log("Y: " +  y);
            for (int x = 0; x < MapInfo.W; x++)
            {
                Debug.Log("X: " + x);
                tileNum = MapInfo.MAP[x, y];
                Debug.Log("Map Position: " + tileNum);
                tile = DELVER_TILES[tileNum];
                Debug.Log("Tile: " + tile);
                mapTiles[y * MapInfo.W + x] = tile;
            }
        }
        return mapTiles;
    }

    public TileBase[] GetCollisionTiles()
    {
        Tile tile;
        int tileNum;
        char tileChar;
        TileBase[] mapTiles = new TileBase[MapInfo.W * MapInfo.H];
        for (int y = 0; y < MapInfo.H; y++)
        {
             for (int x = 0; x < MapInfo.W; x++)
            {
                tileNum = MapInfo.MAP[x, y];
                tileChar = MapInfo.COLLISIONS[tileNum];                     // g
                tile = COLL_TILE_DICT[tileChar];
                mapTiles[y * MapInfo.W + x] = tile;
             }
         }
         return mapTiles;
    }
}
