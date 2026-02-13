using UnityEngine;

public class VoxelData
{
    int[,,] data = new int[,,]
    {
        {
            { 0, 0, 0, 1, 1 },
            { 0, 1, 1, 1, 0 },
            { 1, 1, 1, 1, 1 },
            { 0, 1, 1, 1, 0 },
            { 0, 0, 0, 1, 1 },
        },

        {
            { 0, 1, 1, 1, 0 },
            { 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1 },
            { 0, 1, 1, 1, 0 },
        },

        {
            { 0, 0, 1, 0, 0 },
            { 0, 1, 1, 1, 0 },
            { 1, 1, 1, 1, 1 },
            { 0, 1, 1, 1, 0 },
            { 0, 0, 1, 0, 0 },
        }
    };

    public int[,,] Data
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

    public int GetVoxel(int x, int y, int z)
    {
        return data[x, y, z];
    }

    public int GetNeighborVoxel(Vector3Int pos, Direction direction)
    {
        DataCoordinate offsetToCheck = offsets[(int)direction];
        DataCoordinate neightborCoordinate = new DataCoordinate(pos.x + offsetToCheck.x, pos.y + offsetToCheck.y, pos.z + offsetToCheck.z);

        if (neightborCoordinate.x < 0 || neightborCoordinate.x >= Width || neightborCoordinate.y < 0 || neightborCoordinate.y >= Height || neightborCoordinate.z < 0 || neightborCoordinate.z >= Length)
        {
            return 0;
        } else
        {
            return GetVoxel(neightborCoordinate.x, neightborCoordinate.y, neightborCoordinate.z);
        }

    }

    struct DataCoordinate
    {
        public int x;
        public int y;
        public int z;

        public DataCoordinate(int x, int y, int z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
    }

    DataCoordinate[] offsets =
    {
        new DataCoordinate( 0,  0,  1),
        new DataCoordinate( 1,  0,  0),
        new DataCoordinate( 0,  0, -1),
        new DataCoordinate(-1,  0,  0),
        new DataCoordinate( 0,  1,  0),
        new DataCoordinate( 0, -1,  0),
    };
}

public enum Direction
{
    Front,
    Right,
    Back,
    Left,
    Top,
    Bottom
}