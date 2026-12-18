using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TileSwap
{                  
   public int fromTileNum;
   public GameObject swapPrefab;
   public GameObject guaranteedDrop;
   public int toTileNum = 1; // Default 1 is ignored due to a Unity bug
}

public class TileSwapManager : MonoBehaviour
{
    private static TileSwapManager S;
    private static Dictionary<int, TileSwap> TILE_SWAP_DICT;

    public List<TileSwap> tileSwapList;

    void Awake()
    {
        S = this;
    }
    public static void SWAP_TILES(int[,] map)
    {
        if (TILE_SWAP_DICT == null) S.BuildTileSwapDict();
        int fromTileNum;
        TileSwap tSwap;
        for (int i = 0; i < map.GetLength(0); i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                fromTileNum = map[i, j];
                if (TILE_SWAP_DICT.ContainsKey(fromTileNum))
                {
                    tSwap = TILE_SWAP_DICT[fromTileNum];
                    map[i, j] = tSwap.toTileNum;
                }
            }
        }
    }

    void BuildTileSwapDict()
    {
        TILE_SWAP_DICT = new Dictionary<int, TileSwap>();
        foreach (TileSwap swap in tileSwapList)
        {
            if (TILE_SWAP_DICT.ContainsKey(swap.fromTileNum))
            {
                Debug.LogError("More than one TileSwap with a From # of" + swap.fromTileNum);
            } else
            {
                TILE_SWAP_DICT.Add(swap.fromTileNum, swap);
            }
        }
    }
}