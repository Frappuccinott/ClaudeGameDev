using System.Collections.Generic;
using UnityEngine;

namespace StartGate
{
    /// <summary>
    /// Kurucuyu getiren belediye otobüsü. Temel şekillerden kodla kurulur, malzemeleri Car modelinden alır.
    /// Önü +Z, tabanı y = 0, kapısı sağda (+X).
    /// </summary>
    public class Bus : MonoBehaviour
    {
        /// <summary>Kapının ortası, otobüsün merkezinden öne doğru.</summary>
        public const float DoorAhead = 3.7f;

        const float Length = 9, Width = 2.4f, DoorWidth = 1.1f, DoorHeight = 2.05f, Floor = 0.35f, DoorSpeed = 1.6f;

        readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
        Transform frontLeaf, backLeaf;
        float open;

        /// <summary>Kapı kanatları yavaşça açılır ya da kapanır.</summary>
        public bool DoorOpen;

        public static Bus Create(Transform parent)
        {
            var bus = new GameObject("Bus").AddComponent<Bus>();
            bus.transform.SetParent(parent, false);
            bus.Build();
            return bus;
        }

        void Build()
        {
            var car = Resources.Load<GameObject>("Models/City/Car");
            foreach (var r in car.GetComponentsInChildren<Renderer>())
                foreach (var m in r.sharedMaterials) materials[m.name] = m;

            const float side = Width / 2;
            Box("SG_CarPaint", 0, 1.45f, 0, Width, 2.2f, Length);
            Box("SG_White", 0, 2.62f, 0, Width - 0.16f, 0.16f, Length - 0.2f);
            Box("SG_LightGrey", 0, 2.8f, -1.2f, 1.5f, 0.24f, 2.6f);                  // klima
            Box("SG_Black", 0, 0.38f, 0, Width + 0.03f, 0.12f, Length + 0.03f);

            // Camlar: ön, arka, sol ve sağ. Sağda ön taraf kapıya ayrılır
            Box("SG_WinDark", 0, 1.75f, Length / 2, 2.1f, 1.15f, 0.04f);
            Box("SG_WinDark", 0, 1.85f, -Length / 2, 1.9f, 0.8f, 0.04f);
            for (int i = 0; i < 6; i++) Box("SG_WinDark", -side, 1.8f, -3.7f + i * 1.45f, 0.04f, 0.9f, 1.3f);
            for (int i = 0; i < 5; i++) Box("SG_WinDark", side, 1.8f, -3.7f + i * 1.45f, 0.04f, 0.9f, 1.3f);
            Box("SG_White", side, 1.18f, -0.75f, 0.03f, 0.1f, 7.3f);
            Box("SG_White", -side, 1.18f, 0, 0.03f, 0.1f, Length - 0.3f);

            Box("SG_Black", 0, 2.42f, Length / 2 + 0.02f, 1.5f, 0.2f, 0.05f);        // hat tabelası
            foreach (int s in new[] { -1, 1 })
            {
                Box("SG_HeadLight", s * 0.85f, 0.72f, Length / 2 + 0.01f, 0.4f, 0.18f, 0.04f);
                Box("SG_TailLight", s * 0.95f, 0.85f, -Length / 2 - 0.01f, 0.2f, 0.36f, 0.04f);
                foreach (float z in new[] { -2.7f, 2.3f })
                {
                    Wheel("SG_Tire", s * (side - 0.12f), z, 0.46f, 0.32f);
                    Wheel("SG_LightGrey", s * (side - 0.1f), z, 0.25f, 0.32f);
                }
            }

            // Kapı: karanlık boşluğun önünde iki yana kayan cam kanatlar
            Box("SG_Black", side, Floor + DoorHeight / 2, DoorAhead, 0.03f, DoorHeight, DoorWidth);
            frontLeaf = Leaf(side);
            backLeaf = Leaf(side);
            SetDoor(0);
        }

        Transform Leaf(float x)
        {
            var leaf = new GameObject("Kapı").transform;
            leaf.SetParent(transform, false);
            leaf.localPosition = new Vector3(x + 0.035f, Floor + DoorHeight / 2, 0);
            Box("SG_LightGrey", 0, 0, 0, 0.03f, DoorHeight, DoorWidth / 2 - 0.01f, leaf);
            Box("SG_WinDark", 0.01f, 0.1f, 0, 0.03f, DoorHeight - 0.4f, DoorWidth / 2 - 0.12f, leaf);
            return leaf;
        }

        void Update()
        {
            float target = DoorOpen ? 1 : 0;
            if (open == target) return;
            open = Mathf.MoveTowards(open, target, DoorSpeed * Time.deltaTime);
            SetDoor(Mathf.SmoothStep(0, 1, open));
        }

        // Kapalıyken iki kanat yan yana boşluğu örter. Ön kanat otobüsün burnundan taşmasın diye daralarak katlanır
        void SetDoor(float amount)
        {
            float width = Mathf.Lerp(1, 0.2f, amount), edge = DoorWidth / 2 * (1 - width / 2);
            Place(frontLeaf, edge, width);
            Place(backLeaf, -edge, width);
        }

        static void Place(Transform leaf, float offset, float width)
        {
            var p = leaf.localPosition;
            p.z = DoorAhead + offset;
            leaf.localPosition = p;
            leaf.localScale = new Vector3(1, 1, width);
        }

        void Box(string material, float x, float y, float z, float w, float h, float d, Transform parent = null) =>
            Shape(PrimitiveType.Cube, material, new Vector3(x, y, z), Quaternion.identity, new Vector3(w, h, d), parent);

        void Wheel(string material, float x, float z, float radius, float width) =>
            Shape(PrimitiveType.Cylinder, material, new Vector3(x, 0.46f, z), Quaternion.Euler(0, 0, 90), new Vector3(radius * 2, width / 2, radius * 2), null);

        void Shape(PrimitiveType type, string material, Vector3 position, Quaternion rotation, Vector3 size, Transform parent)
        {
            var go = GameObject.CreatePrimitive(type);
            var body = go.GetComponent<Collider>();
            body.enabled = false;                       // Destroy kare sonunda siler
            Destroy(body);
            go.transform.SetParent(parent != null ? parent : transform, false);
            go.transform.SetLocalPositionAndRotation(position, rotation);
            go.transform.localScale = size;
            var r = go.GetComponent<Renderer>();
            if (materials.TryGetValue(material, out var m)) r.sharedMaterial = m;
            else Debug.LogError("Otobüs malzemesi bulunamadı: " + material);
            if (material != "SG_CarPaint") return;
            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", UISkin.Yellow);
            r.SetPropertyBlock(block);
        }
    }
}
