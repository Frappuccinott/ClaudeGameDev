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

    /// <summary>Bilgisayar, sandalye ya da masa: boş yere konabilir ya da çalışanın masasındaki eskisinin yerine geçer.</summary>
    public bool IsUpgrade { get { var item = StartGate.ShopModels.Find(Name); return item != null && item.IsUpgrade; } }
    public bool HasIcon => StartGate.ShopModels.Find(Name) != null;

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
        // Çalışma yeri: masa + sandalye + bilgisayar. Her grubun ilki kurucuda hazır gelir
        Pc("Eski Bilgisayar", 50),
        Pc("90'lar Bilgisayarı", 100),
        Pc("Dizüstü", 180),
        Pc("Modern Bilgisayar", 280),
        Pc("Holo Bilgisayar", 600),
        Desk("Ahşap Masa", 50),
        Desk("Çalışma Masası", 120),
        Desk("Modern Masa", 260),
        Chair("Plastik Sandalye", 20),
        Chair("Ofis Sandalyesi", 60),
        Chair("Ergonomik Koltuk", 140),
        Chair("Yönetici Koltuğu", 240),

        // Dekor
        new FurnitureItem("Işık", 60, 1, 1, 1.6f, new Color(1f, 0.88f, 0.5f), emitsLight: true),
        new FurnitureItem("Bitki", 30, 1, 1, 0.9f, new Color(0.3f, 0.65f, 0.35f)),
        new FurnitureItem("Kanepe", 150, 4, 2, 0.6f, new Color(0.75f, 0.3f, 0.35f)),
        new FurnitureItem("Dolap", 80, 2, 1, 1.4f, new Color(0.55f, 0.6f, 0.68f)),
        new FurnitureItem("Su Sebili", 90, 1, 1, 1.4f, new Color(0.6f, 0.8f, 0.95f)),
        new FurnitureItem("Sunucu Dolabı", 350, 2, 2, 1.8f, new Color(0.23f, 0.25f, 0.31f)),
        new FurnitureItem("Otomat", 300, 2, 2, 1.8f, new Color(0.9f, 0.28f, 0.3f)),
        new FurnitureItem("Atari Makinesi", 400, 2, 2, 1.8f, new Color(0.42f, 0.18f, 0.55f)),
    };

    static readonly Color GearColor = new Color(0.5f, 0.55f, 0.65f);
    static FurnitureItem Pc(string name, int price) => new FurnitureItem(name, price, 2, 1, 0.6f, GearColor);
    static FurnitureItem Desk(string name, int price) => new FurnitureItem(name, price, 3, 2, 0.75f, GearColor);
    static FurnitureItem Chair(string name, int price) => new FurnitureItem(name, price, 1, 1, 1.1f, GearColor);
}
