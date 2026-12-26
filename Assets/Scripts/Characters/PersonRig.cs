using System.Collections.Generic;
using UnityEngine;

namespace StartGate
{
    public enum Move { Idle, Talk, Walk, Sit, SitTalk, Type }

    /// <summary>Kemikli karakterin hareketleri: Anim_M / Anim_F içindeki klipleri yumuşak geçişle oynatır.</summary>
    public class PersonRig : MonoBehaviour
    {
        static readonly Dictionary<bool, AnimationClip[]> clips = new Dictionary<bool, AnimationClip[]>();

        const float ClipRate = 1.25f;                     // klipler 24 kareyle yazıldı, aslı 30

        Animation player;
        Move? current;

        public void Init(GameObject body, bool female)
        {
            // Klipler kemikleri "root/..." diye arar, modelde iskelet "Rig" altında durur
            var bones = body.transform.Find("Rig");
            if (bones != null) body = bones.gameObject;
            var old = body.GetComponent<Animation>();                            // FBX'in boş oynatıcısı
            if (old != null) old.enabled = false;
            player = Armature(body.transform).gameObject.AddComponent<Animation>(); // klip yolları iskeletten başlar
            player.playAutomatically = false;
            player.cullingType = AnimationCullingType.AlwaysAnimate;
            if (!clips.TryGetValue(female, out var list) || list.Length == 0 || list[0] == null)
                clips[female] = list = Resources.LoadAll<AnimationClip>("Models/People/Anim_" + (female ? "F" : "M"));
            foreach (var c in list)
            {
                string name = c.name.Substring(c.name.LastIndexOf('|') + 1);      // Blender "Rig|Walk" yazar
                player.AddClip(c, name);
                player[name].wrapMode = WrapMode.Loop;
            }
        }

        // İskelet nesnesi: "root" kemiğinin üstü. Adı dosyadan dosyaya değişebilir
        static Transform Armature(Transform t)
        {
            if (t.Find("root") != null) return t;
            foreach (Transform c in t) { var r = Armature(c); if (r != null) return r; }
            return null;
        }

        public void Play(Move move, float fade = 0.35f, float speed = 1)
        {
            string name = move.ToString();
            if (player[name] == null) return;
            player[name].speed = speed * ClipRate;
            if (current == move) return;
            if (current == null) { player.Play(name); player[name].time = Random.value * player[name].length; } // herkes aynı anda kıpırdamasın
            else player.CrossFade(name, fade);
            current = move;
        }
    }
}
