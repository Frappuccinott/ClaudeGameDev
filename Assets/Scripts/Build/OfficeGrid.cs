using System.Collections.Generic;
using UnityEngine;

/// <summary>Oda zemininin ızgarası. Odanın ortası (0, 0, 0). LayoutSpawner olan sahnede 8 x 8, eski odada 10 x 7 metre.</summary>
public static class OfficeGrid
{
    public const float CellSize = 0.5f;
    public static int CellsX = 20;
    public static int CellsZ = 14;

    const float LineHeight = 0.01f;

    /// <summary>Verilen noktaya en yakın, tabanı ızgaraya oturan ve odanın içinde kalan merkez.</summary>
    public static Vector3 Snap(Vector3 point, Vector2Int cells)
    {
        return new Vector3(SnapAxis(point.x, cells.x, CellsX), 0f, SnapAxis(point.z, cells.y, CellsZ));
    }

    static float SnapAxis(float value, int size, int total)
    {
        float start = value / CellSize + (total - size) * 0.5f;
        int cell = Mathf.Clamp(Mathf.RoundToInt(start), 0, total - size);
        return (cell + (size - total) * 0.5f) * CellSize;
    }

    public static Mesh CreateLineMesh()
    {
        float halfX = CellsX * CellSize * 0.5f;
        float halfZ = CellsZ * CellSize * 0.5f;
        var vertices = new List<Vector3>();

        for (int x = 0; x <= CellsX; x++)
        {
            vertices.Add(new Vector3(x * CellSize - halfX, LineHeight, -halfZ));
            vertices.Add(new Vector3(x * CellSize - halfX, LineHeight, halfZ));
        }
        for (int z = 0; z <= CellsZ; z++)
        {
            vertices.Add(new Vector3(-halfX, LineHeight, z * CellSize - halfZ));
            vertices.Add(new Vector3(halfX, LineHeight, z * CellSize - halfZ));
        }

        var indices = new int[vertices.Count];
        for (int i = 0; i < indices.Length; i++) indices[i] = i;

        var mesh = new Mesh { name = "OfficeGrid" };
        mesh.SetVertices(vertices);
        mesh.SetIndices(indices, MeshTopology.Lines, 0);
        return mesh;
    }
}
