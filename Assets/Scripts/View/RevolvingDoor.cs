using System.Collections.Generic;
using UnityEngine;

namespace StartGate
{
    /// <summary>
    /// Döner kapı. Kişi ortadaki direğin içinden değil, iki kanadın arasından yay çizerek geçer; kapı da onunla döner.
    /// Giren sağdan, çıkan soldan geçer, böylece kapı hep aynı yöne döner.
    /// </summary>
    public class RevolvingDoor : MonoBehaviour
    {
        public static readonly Vector3 Center = new Vector3(5.7f, -0.16f, -8.55f);   // office_layout.json ile aynı yer

        const float PathRadius = 0.62f, WingRadius = 1.05f, SlowRadius = 1.2f, NoticeRadius = 2;
        const float WingAngle = 35;                       // startgate_building.py: kanatlar 35, 125, 215, 305 derecede
        const float MaxTurn = 260;

        static RevolvingDoor instance;
        PersonBrain user;

        void Awake() => instance = this;

        /// <summary>Kapının içindeki yol. Açılar derece: 0 = +X, 90 = içerisi (+Z).</summary>
        public static IEnumerable<Vector3> Arc(float from, float to)
        {
            const int steps = 8;
            for (int i = 0; i <= steps; i++)
            {
                float a = Mathf.Lerp(from, to, i / (float)steps) * Mathf.Deg2Rad;
                yield return Center + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * PathRadius;
            }
        }

        static float Distance(Vector3 p) => new Vector2(p.x - Center.x, p.z - Center.z).magnitude;

        /// <summary>Kapının içinde küçük adımlarla yürünür.</summary>
        public static bool IsInside(Vector3 p) => Distance(p) < SlowRadius;

        /// <summary>Yürüyen kişi her karede çağırır. Kapı, kişi iki kanadın tam ortasında kalacak şekilde döner.</summary>
        public static void Pass(PersonBrain person, Vector3 before, Vector3 now)
        {
            var door = instance;
            if (door == null) return;
            float distance = Distance(now);
            bool leaving = distance > Distance(before);
            if (door.user == null && !leaving && distance < NoticeRadius) door.user = person;
            if (door.user != person) return;
            if (leaving && distance > WingRadius) { door.user = null; return; }

            float angle = Mathf.Atan2(now.z - Center.z, now.x - Center.x) * Mathf.Rad2Deg;
            float gap = WingAngle + 45 - door.transform.eulerAngles.y;               // Unity'de +Y dönüşü bu açıyı azaltır
            float turn = Mathf.Repeat(angle - gap, 90);
            if (turn > 80) turn -= 90;                                               // ufak fazlalık için tam tur atmasın
            float limit = MaxTurn * Time.deltaTime;
            door.transform.Rotate(0, -Mathf.Clamp(turn, -limit, limit), 0, Space.World);
        }
    }
}
