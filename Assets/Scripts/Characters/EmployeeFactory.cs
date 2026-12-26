using System;
using System.Collections.Generic;
using UnityEngine;

namespace StartGate
{
    public enum Role { Kurucu, Programci, Tasarimci }
    public enum BodyPose { Sit, Stand }

    /// <summary>Bir çalışanın adı ve görünüşü. Düz veri: saklanabilir, aynı kişi hep aynı görünür.</summary>
    [Serializable]
    public class EmployeeLook
    {
        public string name;
        public Role role;
        public bool female;
        public string outfit, hair;
        public bool glasses, headphones, beard;
        public Color shirt, jacket, skin, hairColor, pants;
    }

    /// <summary>
    /// İşe alırken:  var look = EmployeeFactory.Roll(Role.Programci, ekip);
    ///               var go = EmployeeFactory.Spawn(look, masaYeri, BodyPose.Sit);
    /// Demo Day'de kurucu için BodyPose.Stand ile yeniden Spawn edin.
    /// </summary>
    public static class EmployeeFactory
    {
        /// <summary>true: Quaternius karakterleri (CC0). false: ilk yaptığımız köşeli karakterler. Oyun başlamadan seçilir.</summary>
        public static bool UseQuaternius = true;

        const string Path = "Models/Characters/", KitPath = "Models/People/";
        const float SitDrop = -0.42f;        // build_quaternius_people.py içindeki SIT_DROP ile aynı
        const float StandHeadOffset = 0.36f; // build_people_city.py içindeki STAND ile aynı

        static readonly string[] MaleNames = { "Emre", "Mert", "Can", "Kerem", "Ozan", "Deniz", "Burak", "Arda", "Barış", "Tolga", "Kaan", "Onur", "Umut", "Selim", "Yiğit" };
        static readonly string[] FemaleNames = { "Zeynep", "Elif", "Defne", "Ece", "Selin", "Ada", "Melis", "İrem", "Derya", "Naz", "Ceren", "Asya", "Buse", "Lara", "Pelin" };
        static readonly string[] Surnames = { "Yılmaz", "Kaya", "Demir", "Şahin", "Çelik", "Aydın", "Arslan", "Koç", "Kurt", "Özkan", "Polat", "Aksoy", "Güneş", "Tekin", "Erdem", "Bulut" };

        static readonly string[] Outfits = { "Hoodie", "Tee", "Blazer" };
        static readonly string[] MaleHair = { "Spiky", "SidePart", "Buzz", "Curly", "Afro" };
        static readonly string[] FemaleHair = { "Long", "Bob", "Bun", "Ponytail", "Afro" };
        static readonly string[] KitMaleHair = { "SimpleParted", "SimpleParted", "Buzzed", "Buns" }; // iki kez yazılan daha sık çıkar
        static readonly string[] KitFemaleHair = { "Long", "Long", "Buns", "SimpleParted", "BuzzedFemale" };

        // Renk tonu rolü anlatır: sarı kurucu, mavi programcı, pembe tasarımcı
        static readonly string[][] Shirts =
        {
            new[] { "F2C230", "E0A81E" }, new[] { "3F7FD0", "2F62AE", "55A0DD" }, new[] { "E667A8", "C94A8B", "F08CBE" },
        };
        static readonly string[] Jackets = { "3A3A42", "233F6B", "7E2C5C" };
        static readonly string[] Skins = { "F3C9A8", "E0A583", "C68A62", "9A6242", "6B4330" };
        static readonly string[] HairColors = { "2A1D1A", "4A2E22", "7A4526", "B5793A", "D9B36A", "A83F2A", "8C8C92", "6A3A8C" };
        static readonly string[] Pants = { "2F3850", "3A3A42", "5B6B8C", "6B5B4A" };

        /// <summary>Rastgele çalışan. Ekipteki isimleri ve aynı saç + kıyafet ikilisini tekrar etmemeye çalışır.</summary>
        public static EmployeeLook Roll(Role role, IEnumerable<EmployeeLook> team = null)
        {
            var names = new HashSet<string>();
            var styles = new HashSet<string>();
            if (team != null)
                foreach (var e in team) { names.Add(e.name); styles.Add(e.female + e.hair + e.outfit); }

            EmployeeLook look = null;
            for (int i = 0; i < 50; i++)
            {
                look = RollOnce(role);
                if (!names.Contains(look.name) && !styles.Contains(look.female + look.hair + look.outfit)) break;
            }
            return look;
        }

        static EmployeeLook RollOnce(Role role)
        {
            bool f = UnityEngine.Random.value < 0.5f;
            return new EmployeeLook
            {
                name = Pick(f ? FemaleNames : MaleNames) + " " + Pick(Surnames),
                role = role,
                female = f,
                outfit = Outfits[UnityEngine.Random.Range(0, role == Role.Kurucu ? 2 : 3)], // kurucunun sarısı ceketle kapanmasın
                hair = UseQuaternius ? Pick(f ? KitFemaleHair : KitMaleHair) : Pick(f ? FemaleHair : MaleHair),
                glasses = UnityEngine.Random.value < 0.4f,
                headphones = UnityEngine.Random.value < 0.35f,
                beard = !f && UnityEngine.Random.value < 0.35f,
                shirt = Hex(Pick(Shirts[(int)role])),
                jacket = Hex(Jackets[(int)role]),
                skin = Hex(Pick(Skins)),
                hairColor = Hex(Pick(HairColors)),
                pants = Hex(Pick(Pants)),
            };
        }

        public static GameObject Spawn(EmployeeLook look, Transform parent, BodyPose pose)
        {
            var root = new GameObject(look.name);
            root.transform.SetParent(parent, false);
            if (UseQuaternius)
            {
                string sex = look.female ? "F_" : "M_";
                float drop = pose == BodyPose.Sit ? SitDrop : 0f;
                Part(root, look, $"Body_{sex}{look.outfit}_{pose}", 0f);
                Part(root, look, "Hair_" + sex + look.hair, drop);
                if (look.glasses) Part(root, look, $"Extra_{sex}Glasses", drop);
                if (look.headphones) Part(root, look, $"Extra_{sex}Headphones", drop);
                if (look.beard) Part(root, look, $"Extra_{sex}Beard", drop);
                return root;
            }
            float head = pose == BodyPose.Stand ? StandHeadOffset : 0f;
            Part(root, look, $"Body_{(look.female ? "F" : "M")}_{look.outfit}_{pose}", 0f);
            Part(root, look, "Hair_" + look.hair, head);
            if (look.glasses) Part(root, look, "Extra_Glasses", head);
            if (look.headphones) Part(root, look, "Extra_Headphones", head);
            if (look.beard) Part(root, look, "Extra_Beard", head);
            return root;
        }

        /// <summary>Kemikli, yürüyebilen kişi. Hareketleri PersonRig oynatır, ne yapacağına PersonBrain karar verir.</summary>
        public static PersonRig SpawnRig(EmployeeLook look, Transform parent)
        {
            var root = new GameObject(look.name);
            root.transform.SetParent(parent, false);
            string sex = look.female ? "F_" : "M_";
            var body = Part(root, look, $"Rig_{sex}{look.outfit}", 0f);
            if (body == null) return null;
            var head = FindDeep(body.transform, "Head");
            Attach(Part(root, look, "Hair_" + sex + look.hair, 0f), head);
            if (look.glasses) Attach(Part(root, look, $"Extra_{sex}Glasses", 0f), head);
            if (look.headphones) Attach(Part(root, look, $"Extra_{sex}Headphones", 0f), head);
            if (look.beard) Attach(Part(root, look, $"Extra_{sex}Beard", 0f), head);
            var rig = root.AddComponent<PersonRig>();
            rig.Init(body, look.female);
            return rig;
        }

        static void Attach(GameObject part, Transform head)
        {
            if (part != null && head != null) part.transform.SetParent(head, true);
        }

        static Transform FindDeep(Transform t, string name)
        {
            if (t.name == name) return t;
            foreach (Transform c in t) { var r = FindDeep(c, name); if (r != null) return r; }
            return null;
        }

        static GameObject Part(GameObject root, EmployeeLook look, string model, float y)
        {
            string path = (UseQuaternius ? KitPath : Path) + model;
            var prefab = Resources.Load<GameObject>(path);
            if (prefab == null) { Debug.LogError("Model bulunamadı: " + path); return null; }
            var go = UnityEngine.Object.Instantiate(prefab, root.transform);
            go.name = model;
            go.transform.localPosition = Vector3.up * y;
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    Color c;
                    string texture = null;
                    switch (mats[i].name)
                    {
                        case "Shirt": c = look.shirt; break;
                        case "SG_Jacket": c = look.jacket; break;
                        case "SG_Skin": c = look.skin; if (UseQuaternius) texture = look.female ? "Skin_F" : "Skin_M"; break;
                        case "SG_Eyes": c = Color.white; texture = "Eyes"; break;
                        case "SG_Hair": c = look.hairColor; break;
                        case "SG_Pants": c = look.pants; break;
                        default: continue;
                    }
                    var block = new MaterialPropertyBlock();
                    block.SetColor("_BaseColor", c);
                    if (texture != null) block.SetTexture("_BaseMap", Resources.Load<Texture2D>(KitPath + texture));
                    r.SetPropertyBlock(block, i);
                }
            }
            return go;
        }

        static string Pick(string[] a) => a[UnityEngine.Random.Range(0, a.Length)];
        static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }
    }
}
