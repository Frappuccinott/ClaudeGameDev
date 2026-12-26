using System;
using UnityEngine;

namespace StartGate
{
    /// <summary>
    /// Blender'daki yerleşimi sahneye kurar. Boş bir nesneye ekleyin; giriş katı (Office) ve bina ile çevre (City) ayrı kökler altında açılır.
    /// Çalışanlar burada yok, onları EmployeeFactory üretir.
    /// </summary>
    public class LayoutSpawner : MonoBehaviour
    {
        [Serializable] class Item { public string model; public float x, y, z, rotY; }
        [Serializable] class Layout { public Item[] items; }

        static readonly string[] CarColors = { "#C4364A", "#3F6FC4", "#E0B23A", "#E8E6E2", "#3E8E6A" };

        public Transform Office { get; private set; }
        public Transform City { get; private set; }

        GameObject shell;

        void Awake() => Build();

        /// <summary>Binanın dış kabuğu. OfficeCamera uzaklığa göre açıp kapatır.</summary>
        public void SetShellVisible(bool on)
        {
            if (shell != null && shell.activeSelf != on) shell.SetActive(on);
        }

        public void Build()
        {
            Office = Load("office_layout", "Models/", "Office");
            City = Load("city_layout", "Models/City/", "City");
            shell = City.Find("BuildingShell").gameObject;
        }

        Transform Load(string layout, string folder, string rootName)
        {
            var root = new GameObject(rootName).transform;
            root.SetParent(transform, false);
            int cars = 0;
            foreach (var it in JsonUtility.FromJson<Layout>(Resources.Load<TextAsset>(layout).text).items)
            {
                var prefab = Resources.Load<GameObject>(folder + it.model);
                if (prefab == null) { Debug.LogError("Model bulunamadı: " + folder + it.model); continue; }
                var go = Instantiate(prefab, root);
                go.name = it.model;
                go.transform.localPosition = new Vector3(it.x, it.y, it.z);
                go.transform.localRotation = Quaternion.Euler(0, it.rotY, 0);
                if (it.model == "Car") Paint(go, CarColors[cars++ % CarColors.Length]);
            }
            return root;
        }

        static void Paint(GameObject go, string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var c);
            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", c);
            foreach (var r in go.GetComponentsInChildren<Renderer>())
                for (int i = 0; i < r.sharedMaterials.Length; i++)
                    if (r.sharedMaterials[i].name == "SG_CarPaint") r.SetPropertyBlock(block, i);
        }
    }
}
