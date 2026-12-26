using System.Collections.Generic;
using StartGate;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Odada oyuncunun koyduğu bir eşya. Kökü tabanının ortasıdır, collider'ı ızgaradaki yeri kadardır.
/// Sandalye ve bilgisayar bir masaya bağlanabilir (Table), o zaman masayla birlikte taşınır.
/// </summary>
public class Furniture : MonoBehaviour
{
    public const string DeskGroup = "Masa", ChairGroup = "Sandalye", PcGroup = "Bilgisayar";
    const float SeatDistance = 0.7f;            // OfficeSpots.Desks ile aynı: sandalye masanın bu kadar arkasında

    static readonly Color BlockedColor = new Color(1f, 0.25f, 0.2f);

    /// <summary>Odadaki bütün eşyalar.</summary>
    public static readonly List<Furniture> All = new List<Furniture>();

    public FurnitureItem Item { get; private set; }
    public string Group { get; private set; }
    public int Level { get; private set; }
    public Furniture Table;

    BoxCollider box;
    NavMeshObstacle obstacle;
    Renderer[] renderers;
    bool blocked;

    public static Furniture Create(FurnitureItem item, Transform parent)
    {
        var furniture = new GameObject(item.Name).AddComponent<Furniture>();
        furniture.transform.SetParent(parent, false);
        furniture.Init(item);
        return furniture;
    }

    void Init(FurnitureItem item)
    {
        Item = item;
        ShopItem shopItem = ShopModels.Find(item.Name);
        Group = shopItem?.Group;
        Level = shopItem != null ? ShopModels.Level(shopItem.Model) : 0;

        ShopModels.Create(item, transform);
        renderers = GetComponentsInChildren<Renderer>();

        box = gameObject.AddComponent<BoxCollider>();
        box.size = item.Size;
        box.center = Vector3.up * (item.Height * 0.5f);

        // Karakter eşyanın içinden geçmesin, etrafından dolaşsın.
        obstacle = gameObject.AddComponent<NavMeshObstacle>();
        obstacle.shape = NavMeshObstacleShape.Box;
        obstacle.center = box.center;
        obstacle.size = box.size;
        obstacle.carving = true;

        if (!item.EmitsLight) return;
        var lamp = new GameObject("Light").AddComponent<Light>();
        lamp.transform.SetParent(transform, false);
        lamp.transform.localPosition = Vector3.up * (item.Height + 0.3f);
        lamp.type = LightType.Point;
        lamp.color = item.Color;
        lamp.range = 5f;
        lamp.intensity = 6f;
    }

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    /// <summary>Destroy kare sonunda siler, bu yüzden önce kapatılır: aynı karede ne görünür ne yer kaplar.</summary>
    public void Remove()
    {
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    /// <summary>Masada oturulan yer, yüzü masaya dönük.</summary>
    public Pose Seat => new Pose(transform.position - transform.forward * SeatDistance, transform.rotation);

    /// <summary>Bu masaya bağlı sandalye ya da bilgisayar, yoksa null.</summary>
    public Furniture Part(string group)
    {
        foreach (Furniture other in All)
            if (other.Table == this && other.Group == group) return other;
        return null;
    }

    /// <summary>Masa, sandalye ve bilgisayar tamam: biri oturup çalışabilir.</summary>
    public bool IsWorkplace => Group == DeskGroup && Part(ChairGroup) != null && Part(PcGroup) != null;

    /// <summary>Bağlı sandalye ve bilgisayarı masanın yanına getirir.</summary>
    public void BringParts()
    {
        foreach (Furniture other in All)
            if (other.Table == this) other.FollowTable();
    }

    public void FollowTable()
    {
        Pose pose = Group == ChairGroup ? Table.Seat : new Pose(Table.transform.position + Vector3.up * Table.Item.Height, Table.transform.rotation);
        transform.SetPositionAndRotation(pose.position, pose.rotation);
    }

    /// <summary>Eldeyken yer kaplamaz. Bağlı parçalar da aynısını yapar.</summary>
    public void SetSolid(bool solid)
    {
        box.enabled = obstacle.enabled = solid;
        foreach (Furniture other in All)
            if (other.Table == this) other.SetSolid(solid);
    }

    /// <summary>Buraya konamaz: model kırmızıya döner.</summary>
    public void SetBlocked(bool value)
    {
        foreach (Furniture other in All)
            if (other.Table == this) other.SetBlocked(value);
        if (blocked == value) return;
        blocked = value;
        MaterialPropertyBlock paint = null;
        if (value)
        {
            paint = new MaterialPropertyBlock();
            paint.SetColor("_BaseColor", BlockedColor);
        }
        foreach (Renderer part in renderers) part.SetPropertyBlock(paint);
    }
}
