using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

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

        GameObject shell, coffee;

        void Awake() => Build();

        /// <summary>Binanın dış kabuğu: 0 kapalı, 1 tamamen açık. Arada çatıdan zemine doğru eriyerek kalkar.</summary>
        public void OpenShell(float open)
        {
            if (shell == null || open == shellOpen) return;
            shellOpen = open;
            shell.SetActive(open < 1);
            float cut = open <= 0 ? 1000 : Mathf.Lerp(ShellTop, ShellBottom, open);
            foreach (var m in shellMaterials) m.SetFloat(CutId, cut);
        }

        /// <summary>Kameranın dışında kaldığı duvarları indirir, ötekileri kaldırır.</summary>
        public void LowerWalls(Vector3 camera, bool instant) => walls?.Look(camera, Time.unscaledDeltaTime, instant);

        /// <summary>Kamera ile baktığı yer arasına giren komşu binaları yavaşça gizler, gölgeleri kalır.</summary>
        public void ClearView(Vector3 focus, Vector3 camera, bool instant)
        {
            var ray = new Ray(focus, camera - focus);
            float length = Vector3.Distance(focus, camera);
            foreach (var n in neighbours)
            {
                var b = n.Renderer.bounds;
                b.Expand(NeighbourMargin * 2);
                float fade = b.IntersectRay(ray, out float hit) && hit < length ? 0 : 1;
                if (!instant) fade = Mathf.MoveTowards(n.Fade, fade, Time.unscaledDeltaTime / NeighbourFadeTime);
                if (fade == n.Fade) continue;
                n.Fade = fade;
                n.Renderer.shadowCastingMode = fade <= 0 ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
                foreach (var m in n.Materials) m.SetFloat(FadeId, fade);
            }
        }

        class Neighbour
        {
            public Renderer Renderer;
            public Material[] Materials;
            public float Fade = 1;
        }

        static readonly int CutId = Shader.PropertyToID("_Cut"), FadeId = Shader.PropertyToID("_Fade");
        const float ShellTop = 17.5f, ShellBottom = -0.3f;      // en üstteki klima 14.7 m, üstüne Dissolve.shader'daki yumuşak bant
        const float NeighbourFadeTime = 0.35f;
        readonly List<Material> shellMaterials = new List<Material>();
        float shellOpen = -1;
        InteriorWalls walls;

        /// <summary>Nesnenin malzemelerini eriyebilen kopyalarıyla değiştirir.</summary>
        static Material[] MakeDissolvable(Renderer r)
        {
            var shader = Resources.Load<Shader>("Shaders/Dissolve");
            var mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
            {
                var copy = new Material(shader);
                copy.CopyPropertiesFromMaterial(mats[i]);
                copy.renderQueue = mats[i].renderQueue;
                copy.SetFloat(CutId, 1000);                                          // Lit'te olmadıkları için kopyalama bunları sıfırlar
                copy.SetFloat(FadeId, 1);
                mats[i] = copy;
            }
            r.sharedMaterials = mats;
            return mats;
        }

        static readonly string[] NeighbourNames = { "TowerRound", "TowerWhite", "BlockGrey" };
        const float NeighbourMargin = 3;                // ekranın kenarından giren kule de sayılsın
        readonly List<Neighbour> neighbours = new List<Neighbour>();

        /// <summary>Oyun başında kurucunun elindekiler: en ucuz masa, sandalye ve bilgisayar.</summary>
        static readonly string[] StarterSet = { "OldDesk", "CheapChair", "OldPC" };
        const float HalfRoom = 4;                       // ofis 8 x 8 m, ortası (0, 0, 0)
        readonly bool[] deskOpen = new bool[OfficeSpots.Desks.Length];

        public void Build()
        {
            Office = transform.Find("Office");
            City = transform.Find("City");
            if (Office == null || City == null)                                      // StartGate.unity'de ikisi de sahnede kayıtlı
            {
                Office = Load("office_layout", "Models/", "Office");
                for (int i = Office.childCount - 1; i >= 0; i--)                     // hazır 6 masa yerine tek masayla başla
                    if (IsAtDesk(Office.GetChild(i))) Remove(Office.GetChild(i));
                foreach (Transform t in Office) MakeSolid(t);
                City = Load("city_layout", "Models/City/", "City");
            }
            ResetDesks();
            PaintCars();
            shell = City.Find("BuildingShell").gameObject;
            coffee = Office.Find("CoffeeMachine").gameObject;
            if (!Application.isPlaying) return;
            Office.Find("RevolvingDoor").gameObject.AddComponent<RevolvingDoor>();
            walls = new InteriorWalls(Office);
            foreach (var r in shell.GetComponentsInChildren<Renderer>(true)) shellMaterials.AddRange(MakeDissolvable(r));
            foreach (Transform t in City)
                if (Array.IndexOf(NeighbourNames, t.name) >= 0)
                    foreach (var r in t.GetComponentsInChildren<Renderer>())
                        neighbours.Add(new Neighbour { Renderer = r, Materials = MakeDissolvable(r) });
        }

#if UNITY_EDITOR
        /// <summary>Yerleşimi sahneye kaydeder, modeller Play'e basmadan görünür. office_layout.json değişince yeniden çalıştırın.</summary>
        [ContextMenu("Yerleşimi sahneye yaz")]
        public void Bake()
        {
            foreach (var root in new[] { "Office", "City" })
                if (transform.Find(root) != null) DestroyImmediate(transform.Find(root).gameObject);
            Build();
            shell.SetActive(false);                                                  // düzenlerken içerisi görünsün, oyunda OfficeCamera açar
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
        }
#endif

        /// <summary>Oyunda model kopyası, düzenleyicide FBX'e bağlı kopya: model değişince sahne de değişir.</summary>
        static GameObject Copy(GameObject prefab, Transform parent)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) return (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(prefab, parent);
#endif
            return Instantiate(prefab, parent);
        }

        /// <summary>Oyunun başı: tek masa, başlangıç takımıyla.</summary>
        public void ResetDesks()
        {
            RemoveDesks();
            AddDesk(0);
        }

        void RemoveDesks()
        {
            for (int i = Office.childCount - 1; i >= 0; i--)
                if (Office.GetChild(i).name.StartsWith(SlotPrefix)) Remove(Office.GetChild(i));
            Array.Clear(deskOpen, 0, deskOpen.Length);
        }

        bool handedOver;

        /// <summary>Market olan sahnede masaları BuildMode ve oyuncu koyar, buradan otomatik masa gelmez.</summary>
        public void HandOverDesks()
        {
            handedOver = true;
            RemoveDesks();
        }

        GameState shown;

        // Market olmayan sahnede ekibe katılan herkese masa açılır, yeni oyunda ofis başa döner
        void LateUpdate()
        {
            var state = GameManager.Instance != null ? GameManager.Instance.State : null;
            if (state == null) return;
            if (!handedOver)
            {
                if (shown != null && shown != state) ResetDesks();
                shown = state;
                foreach (var e in state.Team) AddDesk(e.Desk);
            }
            if (coffee.activeSelf != state.HasCoffee) coffee.SetActive(state.HasCoffee);   // satın alınınca görünür
        }

        /// <summary>Boş yere başlangıç takımı koyar. Masa zaten varsa eşyasına dokunmaz.</summary>
        public bool AddDesk(int desk)
        {
            if (desk < 0 || desk >= deskOpen.Length || deskOpen[desk]) return false;
            deskOpen[desk] = true;
            foreach (var model in StarterSet) Place(desk, ShopModels.Find(model));
            return true;
        }

        const string SlotPrefix = "Masa ";
        static string SlotName(int desk, string group) => SlotPrefix + desk + " " + group;

        void Place(int desk, ShopItem item)
        {
            var prefab = Resources.Load<GameObject>("Models/" + item.Model);
            if (prefab == null) { Debug.LogError("Model bulunamadı: " + item.Model); return; }
            var spot = OfficeSpots.Desks[desk];
            var slot = Office.Find(SlotName(desk, item.Group));
            if (slot == null)
            {
                slot = new GameObject(SlotName(desk, item.Group)).transform;
                slot.SetParent(Office, false);
                var ahead = item.Group == "Sandalye" ? Vector3.zero : new Vector3(0, item.Group == "Bilgisayar" ? 0.75f : 0, 0.7f);
                slot.SetLocalPositionAndRotation(spot.position + spot.rotation * ahead, spot.rotation);
            }
            var go = Copy(prefab, slot);
            go.name = item.Model;
            MakeSolid(go.transform);
        }

        static bool IsAtDesk(Transform t)
        {
            foreach (var spot in OfficeSpots.Desks)
                foreach (float ahead in new[] { 0, 0.7f })
                {
                    var d = t.localPosition - (spot.position + spot.rotation * new Vector3(0, 0, ahead));
                    d.y = 0;
                    if (d.magnitude < 0.1f) return true;
                }
            return false;
        }

        /// <summary>Yerdeki ofis eşyası: üstüne eşya konmasın, karakter içinden geçmesin.</summary>
        void MakeSolid(Transform t)
        {
            var p = Office.InverseTransformPoint(t.position);
            if (Mathf.Abs(p.x) > HalfRoom || Mathf.Abs(p.z) > HalfRoom || p.y > 0.1f) return;
            var mesh = t.GetComponentInChildren<MeshFilter>();
            if (mesh == null) return;
            var b = mesh.sharedMesh.bounds;
            if (b.size.x > HalfRoom) return;                                         // oda ve zemin kabuğu eşya değil
            var box = mesh.gameObject.AddComponent<BoxCollider>();
            box.center = b.center;
            box.size = b.size;
            var obstacle = mesh.gameObject.AddComponent<NavMeshObstacle>();
            obstacle.center = b.center;
            obstacle.size = b.size;
            obstacle.carving = true;
        }

        static void Remove(Transform t)
        {
            t.name = "Eski";
            t.gameObject.SetActive(false);                                           // Destroy kare sonunda siler, bu karede de görünmesin
            t.SetParent(null, false);
            if (Application.isPlaying) Destroy(t.gameObject); else DestroyImmediate(t.gameObject);
        }

        Transform Load(string layout, string folder, string rootName)
        {
            var root = new GameObject(rootName).transform;
            root.SetParent(transform, false);
            foreach (var it in JsonUtility.FromJson<Layout>(Resources.Load<TextAsset>(layout).text).items)
            {
                var prefab = Resources.Load<GameObject>(folder + it.model);
                if (prefab == null) { Debug.LogError("Model bulunamadı: " + folder + it.model); continue; }
                var go = Copy(prefab, root);
                go.name = it.model;
                go.transform.localPosition = new Vector3(it.x, it.y, it.z);
                go.transform.localRotation = Quaternion.Euler(0, it.rotY, 0);
            }
            return root;
        }

        void PaintCars()                                                             // renk sahneye kaydedilmez, her açılışta verilir
        {
            int cars = 0;
            foreach (Transform t in City)
                if (t.name == "Car") Paint(t.gameObject, CarColors[cars++ % CarColors.Length]);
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
