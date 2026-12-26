using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace StartGate
{
    /// <summary>
    /// Giriş katının dört yanındaki duvarlar. Kamera bir duvarın dış tarafına geçince o duvar yere iner, geri dönünce yükselir.
    /// Arka ve sol duvarlar Room ile GroundFloor modellerinden ayrılır. Ön ve sağ duvar modelde kesik olduğu için burada kurulur.
    /// Sayılar BlenderSource/startgate_building.py ve build_office.py ile aynı.
    /// </summary>
    public class InteriorWalls
    {
        const float Low = 0.08f;                 // inik duvar: modeldeki kesik duvarlar gibi yaklaşık 25 cm
        const float MoveTime = 0.4f;
        const float Margin = 0.4f;               // kamera tam duvar hizasındayken inip kalkmasın

        class Wall
        {
            public Transform Root;
            public Vector3 Outward;              // dışarıya bakan yön
            public float Plane;                  // duvarın Outward yönündeki yeri
            public bool Hidden;
            public float Height = 1;             // 0 inik, 1 tam
        }

        readonly Transform office;
        readonly List<Wall> walls = new List<Wall>();
        readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

        public InteriorWalls(Transform office)
        {
            this.office = office;
            var left = Add("Sol duvar", Vector3.left, 4.1f);
            var roomBack = Add("Oda arka duvarı", Vector3.forward, 4.1f);
            var hallBack = Add("Amfi arka duvarı", Vector3.forward, 13.1f);
            var front = Add("Ön duvar", Vector3.back, 8.2f);
            var right = Add("Sağ duvar", Vector3.right, 12.7f);

            // Zemin ve modeldeki kesik ön / sağ duvar yerinde kalır
            Split("Room", p =>
                p.y < 0.02f || p.y < 0.3f && p.z < -4.01f ? null :
                p.z > 3.9f ? roomBack :
                p.x < -3.86f ? left : null);
            Split("GroundFloor", p =>
                p.y < 0.02f || p.y < 0.3f && (p.x > 12.5f || p.x < -4.395f && p.z < -8.05f) ? null :
                p.z > 12.7f ? hallBack :
                p.x < -4.1f && (p.z > 4 || p.z < -4) ? left : null);

            // Duvarda asılı olanlar duvarla birlikte iner
            Hang("Whiteboard", roomBack);
            Hang("Screen", roomBack);
            Hang("Sign", left);

            BuildFront(front);
            BuildRight(right);
        }

        Wall Add(string name, Vector3 outward, float plane)
        {
            var root = new GameObject(name).transform;
            root.SetParent(office, false);
            var wall = new Wall { Root = root, Outward = outward, Plane = plane };
            walls.Add(wall);
            return wall;
        }

        /// <summary>Her karede: kamera dışında kaldığı duvarları indirir. instant: geçiş oynamaz.</summary>
        public void Look(Vector3 camera, float seconds, bool instant)
        {
            var p = office.InverseTransformPoint(camera);
            foreach (var w in walls)
            {
                float outside = Vector3.Dot(p, w.Outward) - w.Plane;
                w.Hidden = outside > (instant ? 0 : w.Hidden ? -Margin : Margin);
                float height = w.Hidden ? 0 : 1;
                if (!instant) height = Mathf.MoveTowards(w.Height, height, seconds / MoveTime);
                if (height == w.Height) continue;
                w.Height = height;
                w.Root.localScale = new Vector3(1, Mathf.Lerp(Low, 1, Mathf.SmoothStep(0, 1, height)), 1);
            }
        }

        void Hang(string model, Wall wall)
        {
            var t = office.Find(model);
            if (t != null) t.SetParent(wall.Root, true);
        }

        /// <summary>Modelin üçgenlerini ortalarının yerine göre duvarlara dağıtır, null dönen üçgen modelde kalır.</summary>
        void Split(string model, Func<Vector3, Wall> wallAt)
        {
            var filter = office.Find(model).GetComponentInChildren<MeshFilter>();
            var renderer = filter.GetComponent<MeshRenderer>();
            var source = filter.sharedMesh;
            foreach (var m in renderer.sharedMaterials) materials[m.name] = m;
            if (!source.isReadable) { Debug.LogError(model + ".fbx: Read/Write açık olmalı, duvarlar ayrılamadı"); return; }

            var toOffice = office.worldToLocalMatrix * filter.transform.localToWorldMatrix;
            var points = source.vertices;
            for (int i = 0; i < points.Length; i++) points[i] = toOffice.MultiplyPoint3x4(points[i]);

            var rest = new List<int>[source.subMeshCount];
            var parts = new Dictionary<Wall, List<int>[]>();
            for (int s = 0; s < source.subMeshCount; s++)
            {
                rest[s] = new List<int>();
                var t = source.GetTriangles(s);
                for (int i = 0; i < t.Length; i += 3)
                {
                    var wall = wallAt((points[t[i]] + points[t[i + 1]] + points[t[i + 2]]) / 3);
                    var target = rest;
                    if (wall != null && !parts.TryGetValue(wall, out target))
                    {
                        parts[wall] = target = new List<int>[source.subMeshCount];
                        for (int k = 0; k < target.Length; k++) target[k] = new List<int>();
                    }
                    target[s].Add(t[i]);
                    target[s].Add(t[i + 1]);
                    target[s].Add(t[i + 2]);
                }
            }

            foreach (var part in parts)
            {
                var go = new GameObject(model);
                go.transform.SetPositionAndRotation(filter.transform.position, filter.transform.rotation);
                go.transform.localScale = filter.transform.lossyScale;
                go.transform.SetParent(part.Key.Root, true);
                Fill(go.AddComponent<MeshFilter>(), go.AddComponent<MeshRenderer>(), source, part.Value, renderer.sharedMaterials);
            }
            Fill(filter, renderer, source, rest, renderer.sharedMaterials);
        }

        // Yalnızca kullanılan köşeler ve malzemeler kalır
        static void Fill(MeshFilter filter, MeshRenderer renderer, Mesh source, List<int>[] triangles, Material[] used)
        {
            var vertices = source.vertices;
            var normals = source.normals;
            var uvs = source.uv;
            var map = new Dictionary<int, int>();
            var v = new List<Vector3>();
            var n = new List<Vector3>();
            var uv = new List<Vector2>();
            var subs = new List<List<int>>();
            var mats = new List<Material>();
            for (int s = 0; s < triangles.Length; s++)
            {
                if (triangles[s].Count == 0) continue;
                var list = new List<int>(triangles[s].Count);
                foreach (int i in triangles[s])
                {
                    if (!map.TryGetValue(i, out int k))
                    {
                        map[i] = k = v.Count;
                        v.Add(vertices[i]);
                        n.Add(normals[i]);
                        if (uvs.Length > 0) uv.Add(uvs[i]);
                    }
                    list.Add(k);
                }
                subs.Add(list);
                mats.Add(used[s]);
            }
            var mesh = new Mesh { name = source.name, indexFormat = v.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(v);
            mesh.SetNormals(n);
            if (uv.Count > 0) mesh.SetUVs(0, uv);
            mesh.subMeshCount = subs.Count;
            for (int s = 0; s < subs.Count; s++) mesh.SetTriangles(subs[s], s);
            filter.sharedMesh = mesh;
            renderer.sharedMaterials = mats.ToArray();
        }

        // --- modelde olmayan ön ve sağ duvar ---------------------------------

        const float DoorX = 5.7f, DoorHalf = 1.2f, Thick = 0.18f;

        void BuildFront(Wall wall)
        {
            Glazing(wall, false, -8.2f, -4.4f, DoorX - DoorHalf);
            Glazing(wall, false, -8.2f, DoorX + DoorHalf, 12.8f);
            Box(wall, "SG_Panel", false, -8.2f, DoorX - DoorHalf, DoorX + DoorHalf, 2.5f, 2.8f, Thick);      // kapının üstü
            Box(wall, "SG_Black", false, -8.2f, DoorX - DoorHalf, DoorX + DoorHalf, 2.8f, 2.86f, 0.22f);
        }

        void BuildRight(Wall wall)
        {
            Glazing(wall, true, 12.7f, -8.1f, -4.2f);                                                        // lobi
            Box(wall, "SG_Panel", true, 12.7f, -4.2f, 4.2f, 0, 2.8f, Thick);                                 // karşı ofisler
            Box(wall, "SG_Black", true, 12.7f, -4.2f, 4.2f, 2.8f, 2.86f, 0.22f);
            Box(wall, "SG_WallDark", true, 12.7f, 4.2f, 13, 0, 3.2f, Thick);                                 // amfi
            Box(wall, "SG_Black", true, 12.7f, 4.2f, 13, 3.2f, 3.26f, 0.22f);
        }

        /// <summary>Lobinin sol cephesiyle aynı: siyah çerçeveli cam, üstünde panel.</summary>
        void Glazing(Wall wall, bool alongZ, float at, float from, float to)
        {
            Box(wall, "SG_Black", alongZ, at, from, to, 0, 0.12f, Thick);
            Box(wall, "SG_Glass", alongZ, at, from, to, 0.12f, 2.4f, 0.03f);
            Box(wall, "SG_Black", alongZ, at, from, to, 2.4f, 2.5f, Thick);
            Box(wall, "SG_Panel", alongZ, at, from, to, 2.5f, 2.8f, Thick);
            Box(wall, "SG_Black", alongZ, at, from, to, 2.8f, 2.86f, 0.22f);
            int n = Mathf.Max(1, Mathf.RoundToInt((to - from) / 1.3f));
            for (int i = 0; i <= n; i++)
            {
                float c = Mathf.Lerp(from + 0.045f, to - 0.045f, i / (float)n);
                Box(wall, "SG_Black", alongZ, at, c - 0.045f, c + 0.045f, 0.12f, 2.4f, 0.14f);
            }
        }

        static Mesh cube;

        void Box(Wall wall, string material, bool alongZ, float at, float from, float to, float bottom, float top, float thick)
        {
            if (cube == null) cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            var go = new GameObject(material);
            go.transform.SetParent(wall.Root, false);
            float middle = (from + to) / 2, length = to - from;
            go.transform.localPosition = alongZ ? new Vector3(at, (bottom + top) / 2, middle) : new Vector3(middle, (bottom + top) / 2, at);
            go.transform.localScale = alongZ ? new Vector3(thick, top - bottom, length) : new Vector3(length, top - bottom, thick);
            go.AddComponent<MeshFilter>().sharedMesh = cube;
            var r = go.AddComponent<MeshRenderer>();
            if (materials.TryGetValue(material, out var m)) r.sharedMaterial = m; else Debug.LogError("Malzeme bulunamadı: " + material);
            r.shadowCastingMode = ShadowCastingMode.Off;                             // içerinin ışığı kamera döndükçe değişmesin
        }
    }
}
