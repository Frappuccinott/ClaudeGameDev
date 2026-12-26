using UnityEngine;

namespace StartGate
{
    /// <summary>Markette satılabilecek bir eşya. Group içindeki sıra, Software Inc.'teki gibi yükseltme sırasıdır.</summary>
    public class ShopItem
    {
        public readonly string Group, Name, Model;
        public readonly int Price;
        public readonly Vector2Int Cells;       // 0.5 m'lik hücre; (0, 0) ise ızgaraya değil masaya konur

        /// <summary>Izgaraya konmaz, masadaki eskisinin yerine geçer.</summary>
        public bool IsUpgrade => Cells == Vector2Int.zero;

        public ShopItem(string group, string name, string model, int price, int cellsX, int cellsZ)
        {
            Group = group;
            Name = name;
            Model = model;
            Price = price;
            Cells = new Vector2Int(cellsX, cellsZ);
        }
    }

    /// <summary>
    /// Market eşyalarının modelleri ve küçük resimleri. BuildMode ve BuildUI'a bağlamak için 02-MODEL.md, "Market" bölümü.
    /// </summary>
    public static class ShopModels
    {
        public static readonly ShopItem[] Items =
        {
            // Her grupta sıra = seviye. İlk satırlar oyunun başında bedava gelir
            new ShopItem("Bilgisayar", "Eski Bilgisayar", "OldPC", 50, 0, 0),
            new ShopItem("Bilgisayar", "90'lar Bilgisayarı", "NinetiesPC", 100, 0, 0),
            new ShopItem("Bilgisayar", "Dizüstü", "Laptop", 180, 0, 0),
            new ShopItem("Bilgisayar", "Modern Bilgisayar", "PC", 280, 0, 0),
            new ShopItem("Bilgisayar", "Holo Bilgisayar", "HoloPC", 600, 0, 0),
            new ShopItem("Sandalye", "Plastik Sandalye", "CheapChair", 20, 0, 0),
            new ShopItem("Sandalye", "Ofis Sandalyesi", "Chair", 60, 0, 0),
            new ShopItem("Sandalye", "Ergonomik Koltuk", "ErgoChair", 140, 0, 0),
            new ShopItem("Sandalye", "Yönetici Koltuğu", "ExecChair", 240, 0, 0),
            new ShopItem("Masa", "Ahşap Masa", "OldDesk", 50, 0, 0),
            new ShopItem("Masa", "Çalışma Masası", "Desk", 120, 0, 0),
            new ShopItem("Masa", "Modern Masa", "ModernDesk", 260, 0, 0),
            new ShopItem("Dekor", "Işık", "FloorLamp", 60, 1, 1),
            new ShopItem("Dekor", "Bitki", "SnakePlant", 30, 1, 1),
            new ShopItem("Dekor", "Kanepe", "Couch", 150, 4, 2),
            new ShopItem("Dekor", "Dolap", "Bookshelf", 80, 2, 1),
            new ShopItem("Dekor", "Su Sebili", "WaterCooler", 90, 1, 1),
            new ShopItem("Dekor", "Sunucu Dolabı", "ServerRack", 350, 2, 2),
            new ShopItem("Dekor", "Otomat", "VendingMachine", 300, 2, 2),
            new ShopItem("Dekor", "Atari Makinesi", "Arcade", 400, 2, 2),
        };

        /// <summary>Ada ya da model adına göre bulur; yoksa null.</summary>
        public static ShopItem Find(string nameOrModel)
        {
            foreach (var it in Items)
                if (it.Name == nameOrModel || it.Model == nameOrModel) return it;
            return null;
        }

        /// <summary>Grubu içindeki sırası, 0 en eski.</summary>
        public static int Level(string nameOrModel)
        {
            var item = Find(nameOrModel);
            int level = 0;
            foreach (var it in Items)
            {
                if (it == item) return level;
                if (item != null && it.Group == item.Group) level++;
            }
            return -1;
        }

        /// <summary>Market kartındaki etki yazısı. Sayılar GameConfig'ten gelir.</summary>
        public static string Effect(string nameOrModel)
        {
            var it = Find(nameOrModel);
            if (it == null) return "";
            int level = Level(it.Model);
            if (level == 0 && it.IsUpgrade) return "temel";
            switch (it.Group)
            {
                case "Bilgisayar": return $"hız +%{level * GameConfig.PcSpeedPerLevel * 100:0}";
                case "Sandalye": return $"yorgunluk -%{level * GameConfig.ChairRestPerLevel * 100:0}";
                case "Masa": return $"yorgunluk -%{level * GameConfig.DeskRestPerLevel * 100:0}";
                default: return $"moral +{GameConfig.DecorMorale:0}";
            }
        }

        /// <summary>Market kartı için saydam zeminli resim.</summary>
        public static Sprite Icon(string nameOrModel)
        {
            var it = Find(nameOrModel);
            return it == null ? null : Resources.Load<Sprite>("ShopIcons/" + it.Model);
        }

        /// <summary>Eşyanın modelini parent'ın altına koyar. Modeli yoksa kendi renginde bir kutu gelir.</summary>
        public static void Create(FurnitureItem item, Transform parent)
        {
            var it = Find(item.Name);
            var prefab = it == null ? null : Resources.Load<GameObject>("Models/" + it.Model);
            if (prefab != null) { Object.Instantiate(prefab, parent); return; }
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(box.GetComponent<Collider>());                    // collider'ı Furniture ekler
            box.transform.SetParent(parent, false);
            box.transform.localPosition = Vector3.up * (item.Height * 0.5f);
            box.transform.localScale = item.Size;
            var renderer = box.GetComponent<Renderer>();
            renderer.material = Resources.Load<Material>("Build/Furniture");
            renderer.material.color = item.Color;
        }
    }
}
