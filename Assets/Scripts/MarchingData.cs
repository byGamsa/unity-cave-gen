using UnityEngine;

public class MarchingData : MonoBehaviour
{
    float[,,] data;

    public float[,,] Data
    {
        get { return data; }
        set { data = value; }
    }


    public int Width
    {
        get { return data.GetLength(0); }
    }

    public int Height
    {
        get { return data.GetLength(1); }
    }

    public int Length
    {
        get { return data.GetLength(2); }
    }

    public float GetCell(int x, int y, int z)
    {
        return data[x, y, z];
    }  
} 