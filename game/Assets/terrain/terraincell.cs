using UnityEngine;

[System.Serializable]
public class terraincell
{
    public Vector3Int cellPos;
    public int textureIndex;

    public terraincell(Vector3Int pos, int index)
    {
        cellPos = pos;
        textureIndex = index;
    }
}
