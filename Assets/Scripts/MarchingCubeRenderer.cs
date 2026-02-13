using UnityEngine;
using System.Collections.Generic;
using System;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class MarchingCubeRenderer : MonoBehaviour
{
    [Header("Default 0.5. Boundary between solid and not")]
    public float surfaceLevel = 0.5f;

    private Mesh mesh;
    private List<Vector3> vertices;
    private List<int> triangles;

    public float scale = 1f;

    public Vector3 size = Vector3.one;
    public float noiseScale = 0.1f;
    public float noiseSteps = 4f;

    Vector3Int[] cornerOffsets =
    {
        new Vector3Int(0, 0, 0),
        new Vector3Int(1, 0, 0),
        new Vector3Int(1, 0, 1),
        new Vector3Int(0, 0, 1),

        new Vector3Int(0, 1, 0),
        new Vector3Int(1, 1, 0),
        new Vector3Int(1, 1, 1),
        new Vector3Int(0, 1, 1),
    };

    private MarchingData data;
    private bool dirty;

    private void Awake()
    {
        mesh = GetComponent<MeshFilter>().mesh;
    }

    private void Start()
    {
        data = GetComponent<MarchingData>();
        if (data == null) data = gameObject.AddComponent<MarchingData>();
        Rebuild();
    }

    private void OnValidate()
    {
        dirty = true;
    }

    private void Update()
    {
        if (!dirty) return;
        dirty = false;
        Rebuild();
    }

    private void Rebuild()
    {
        GenerateMapData(data);
        GenerateMarchingMesh(data);
        UpdateMesh();
    }

    private void GenerateMapData(MarchingData marchingData)
    {
        int width = Mathf.Max(2, Mathf.FloorToInt(size.x));
        int height = Mathf.Max(2, Mathf.FloorToInt(size.y));
        int length = Mathf.Max(2, Mathf.FloorToInt(size.z));

        // +1 padding to avoid out of bounds when sampling corners
        float[,,] data = new float[width + 1, height + 1, length + 1];

        for (int x = 0; x <= width; x++)
        {
            for (int z = 0; z <= length; z++)
            {
                float n = Mathf.PerlinNoise(x * noiseScale, z * noiseScale); 
                n = Mathf.Round(n * noiseSteps) / noiseSteps;
                float surfaceY = n * (height - 1);

                for (int y = 0; y <= height; y++)
                {
                    if (x == 0 || z == 0 || x == width || z == length)
                        data[x, y, z] = -1f;
                    else
                        data[x, y, z] = surfaceY - y;
                }
            }
        }

        marchingData.Data = data;
    }

    private void GenerateMarchingMesh(MarchingData data)
    {
        vertices = new List<Vector3>();
        triangles = new List<int>();

        int width = data.Width;
        int height = data.Height;
        int length = data.Length;

        for (int x = 0; x < width - 1; x++)
        {
            for (int y = 0; y < height - 1; y++)
            {
                for (int z = 0; z < length - 1; z++)
                {
                    MarchCube(new Vector3Int(x, y, z), data);
                }
            }
        }
    }

    private void MarchCube(Vector3Int pos, MarchingData data)
    {
        float[] values = new float[8];

        // get density values for the 8 corners of the cube
        for (int i = 0; i < 8; i++)
        {
            Vector3Int p = pos + cornerOffsets[i];
            values[i] = data.GetCell(p.x, p.y, p.z);
        }

        // bitwise index to determine which vertices are inside the surface
        int cubeIndex = 0;

        for (int i = 0; i < 8; i++)
        {
            if (values[i] > surfaceLevel)
                cubeIndex |= 1 << i;
        }

        if (cubeIndex == 0 || cubeIndex == 255) return;

        int[] triangulation = new int[16];
        for (int i = 0; i < 16; i++)
        {
            triangulation[i] = MarchingTables.triangleTable[cubeIndex, i];
        }

        foreach(int edgeIndex in triangulation)
        {
            if (edgeIndex == -1) break;
            int a = MarchingTables.edgeConnections[edgeIndex, 0];
            int b = MarchingTables.edgeConnections[edgeIndex, 1];

            Vector3 pA = ((Vector3)(pos + cornerOffsets[a])) * scale;
            Vector3 pB = ((Vector3)(pos + cornerOffsets[b])) * scale;

            float vA = values[a];
            float vB = values[b];

            Vector3 vertex = Interpolate(pA, pB, vA, vB); 

            vertices.Add(vertex);

            int vertIndex = vertices.Count - 1;
            triangles.Add(vertIndex); 
        }

        return;
         
    }

    private Vector3 Interpolate(Vector3 pA, Vector3 pB, float vA, float vB)
    {
        float denom = (vB - vA);
        if (Mathf.Abs(denom) < 0.00001f) return (pA + pB) * 0.5f;

        float t = (surfaceLevel - vA) / denom;
        return pA + t * (pB - pA);
    }

    private void UpdateMesh()
    {
        mesh.Clear();

        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();
    } 
}
