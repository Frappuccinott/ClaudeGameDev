using UnityEngine;

/// <summary>Markette satılan bir eşya. Ölçüler metre, taban hücre cinsinden.</summary>
public class FurnitureItem
{
    public readonly string Name;
    public readonly int Price;
    public readonly Vector2Int Cells;
    public readonly float Height;
    public readonly Color Color;
    public readonly bool EmitsLight;

    public FurnitureItem(string name, int price, int cellsX, int cellsZ, float height, Color color, bool emitsLight = false)
    {
        Name = name;
        Price = price;
        Cells = new Vector2Int(cellsX, cellsZ);
        Height = height;
        Color = color;
        EmitsLight = emitsLight;
    }

    /// <summary>Küpün ölçüsü. Komşu eşyalar yapışık görünmesin diye tabandan biraz küçüktür.</summary>
    public Vector3 Size => new Vector3(
        Cells.x * OfficeGrid.CellSize - 0.06f, Height, Cells.y * OfficeGrid.CellSize - 0.06f);
}

/// <summary>Marketteki bütün eşyalar ve fiyatları. Yeni eşya eklemek için buraya satır eklemek yeterli.</summary>
public static class FurnitureCatalog
{
    public const int StartingMoney = 500;

    public static readonly FurnitureItem[] Items =
    {
        new FurnitureItem("Masa", 100, 3, 2, 0.75f, new Color(0.72f, 0.48f, 0.28f)),
        new FurnitureItem("Sandalye", 40, 1, 1, 0.5f, new Color(0.25f, 0.28f, 0.35f)),
        new FurnitureItem("Işık", 60, 1, 1, 1.6f, new Color(1f, 0.88f, 0.5f), emitsLight: true),
        new FurnitureItem("Bitki", 30, 1, 1, 0.9f, new Color(0.3f, 0.65f, 0.35f)),
        new FurnitureItem("Kanepe", 150, 4, 2, 0.6f, new Color(0.75f, 0.3f, 0.35f)),
        new FurnitureItem("Dolap", 80, 2, 1, 1.4f, new Color(0.55f, 0.6f, 0.68f)),
    };
}
