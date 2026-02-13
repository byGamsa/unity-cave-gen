using UnityEngine;
using System.Collections.Generic;
using System;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class VoxelRenderer : MonoBehaviour
{
    private Mesh mesh;
    private List<Vector3> vertices;
    private List<int> triangles;

    public float scale = 1f;

    public Vector3 size = Vector3.one;
    public float noiseScale = 0.1f;

    float adjScale;

    private void Awake()
    {
        mesh = GetComponent<MeshFilter>().mesh;
        adjScale = scale * 0.5f;
    }

    private void Start()
    {
        GenerateMapData(new VoxelData() );
        UpdateMesh();
    }

    private void GenerateMapData(VoxelData voxelData)
    {
        int width = Mathf.FloorToInt(size.x);
        int height = Mathf.FloorToInt(size.y);
        int length = Mathf.FloorToInt(size.z);

        int[,,] data = new int[width, height, length];

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < length; z++)
            {
                float n = Mathf.PerlinNoise(x * noiseScale, z * noiseScale);
                int yMax = Mathf.Clamp(Mathf.FloorToInt(n * (height - 1)), 1, height - 1);

                for (int y = 0; y < yMax; y++)
                {
                    data[x, y, z] = 1;
                }
            }
        } 

        voxelData.Data = data; 
        GenerateVoxelMesh(voxelData);
    }

    private void GenerateVoxelMesh(VoxelData data)
    {
        vertices = new List<Vector3>();
        triangles = new List<int>();

        for (int x = 0; x < data.Width; x++)
        {
            for(int y = 0; y < data.Height; y++)
            {
                for(int z = 0; z < data.Length; z++)
                {
                    if (data.GetVoxel(x, y, z) == 0) continue;
                    MakeCube(adjScale, new Vector3Int(x, y, z), data);
                }
            }
        }
    }

    private void MakeCube(float cubeScale, Vector3Int cubePos, VoxelData data)
    { 
        for (int i = 0; i < 6; i++)
        {
            if(data.GetNeighborVoxel(cubePos, (Direction)i) == 0)
            {
                MakeFace((Direction)i, cubeScale, new Vector3(cubePos.x, cubePos.y, cubePos.z) * scale);
            }
        }
    }

    private void MakeFace(Direction direction, float faceScale, Vector3 facePos)
    {
        vertices.AddRange(CubeMeshData.faceVertices(direction, faceScale, facePos));
        int vCount = vertices.Count;

        triangles.Add(vCount - 4);
        triangles.Add(vCount - 4 + 1);
        triangles.Add(vCount - 4 + 2);
        triangles.Add(vCount - 4);
        triangles.Add(vCount - 4 + 2);
        triangles.Add(vCount - 4 + 3);
    }

    private void UpdateMesh()
    {
        mesh.Clear();

        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();
    }
}
