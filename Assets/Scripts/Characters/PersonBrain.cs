using System.Collections.Generic;
using UnityEngine;

namespace StartGate
{
    /// <summary>
    /// Ofisteki bir kişinin davranışı. OfficeView "şuraya git, orada şunu yap" der (Go / Place),
    /// kişi yolu bulur, yürür, oturur. Masadayken arada düşünür ya da kısa mola verir.
    /// </summary>
    public class PersonBrain : MonoBehaviour
    {
        public enum Task { Work, Wait, Meeting, Stage, Leave }

        const float Pace = 1.9f, DoorPace = 1.2f, TurnSpeed = 540, StepRate = 1.35f;
        static PersonBrain onBreak;                       // aynı anda tek kişi mola verir

        readonly Queue<Vector3> path = new Queue<Vector3>();
        PersonRig rig;
        Pose seat;
        bool sits = true;
        Task task;
        float delay, timer, breakLeft, pace = Pace;
        bool walking, away, entering;

        public bool Arrived => !walking && delay <= 0;

        public void Init(PersonRig r) { rig = r; timer = Random.Range(6f, 16f); }

        /// <summary>Yürümeden yerleştirir: oyun başı ve Demo Day.</summary>
        public void Place(Pose spot, Task t, bool sitting = true)
        {
            EndBreak();
            path.Clear(); walking = false; delay = 0; entering = false;
            seat = spot; task = t; sits = sitting;
            transform.SetPositionAndRotation(spot.position, spot.rotation);
            Act(0);
        }

        /// <summary>Dışarıdan gelir: kapı, turnike, koridor, ofis kapısı, sonra yeri.</summary>
        public void Enter(Pose spot, Task t, float wait, bool sitting = true) => Enter(OfficePaths.Street, OfficePaths.FromStreet, spot, t, wait, sitting);

        /// <summary>Verilen yerden başlar, route ile ofis kapısına kadar yürür, sonra yerine geçer.</summary>
        public void Enter(Vector3 start, IEnumerable<Vector3> route, Pose spot, Task t, float wait, bool sitting = true)
        {
            transform.position = start;
            seat = spot; task = t; sits = sitting; delay = wait;
            path.Clear();
            foreach (var p in route) path.Enqueue(p);
            AddPath(OfficeSpots.OfficeDoor, spot.position);
            walking = true; entering = true;
            rig.Play(Move.Idle);
        }

        /// <summary>Bulunduğu yerden yeni yerine yürür.</summary>
        public void Go(Pose spot, Task t, float wait = 0, bool sitting = true)
        {
            bool same = seat.position == spot.position && !away;
            EndBreak();
            seat = spot; task = t; sits = sitting;
            if (same) { if (!walking) Act(0.4f); return; }     // yeri değişmedi, sadece işi değişti
            if (!entering) delay = wait;                       // sokakta sırasını bekleyen sırasını kaybetmesin
            bool outside = transform.position.x > 4.2f || transform.position.z < -4;
            if (outside) { AddToQueueEnd(spot.position); }
            else { path.Clear(); AddPath(transform.position, spot.position); }
            walking = true;
        }

        /// <summary>Ekipten ayrılır: kapıdan çıkar ve kaybolur.</summary>
        public void Leave()
        {
            EndBreak();
            task = Task.Leave; entering = false;
            path.Clear();
            AddPath(transform.position, OfficeSpots.OfficeDoor);
            foreach (var p in OfficePaths.ToStreet) path.Enqueue(p);
            path.Enqueue(OfficePaths.Street);
            walking = true; delay = 0;
        }

        // Daha koridordayken hedefi değişti: koridoru bitirsin, ofis kapısından yeni yerine dönsün
        void AddToQueueEnd(Vector3 target)
        {
            var keep = new List<Vector3>();
            foreach (var p in path) { keep.Add(p); if (p == OfficeSpots.OfficeDoor) break; }
            path.Clear();
            foreach (var p in keep) path.Enqueue(p);
            if (!keep.Contains(OfficeSpots.OfficeDoor)) path.Enqueue(OfficeSpots.OfficeDoor);
            AddPath(OfficeSpots.OfficeDoor, target);
        }

        void AddPath(Vector3 from, Vector3 to) { foreach (var p in OfficePaths.Find(from, to)) path.Enqueue(p); }

        void Update()
        {
            float dt = Time.deltaTime;
            if (delay > 0) { delay -= dt; return; }
            if (walking) { Step(dt); return; }
            if (away)
            {
                if ((breakLeft -= dt) <= 0) { AddPath(transform.position, seat.position); EndBreak(); walking = true; }
                return;
            }
            transform.rotation = Quaternion.RotateTowards(transform.rotation, seat.rotation, TurnSpeed * dt);
            if (task == Task.Work || task == Task.Wait) Live(dt);
        }

        void Step(float dt)
        {
            pace = Mathf.MoveTowards(pace, RevolvingDoor.IsInside(transform.position) ? DoorPace : Pace, 4 * dt);
            rig.Play(Move.Walk, 0.25f, StepRate * pace / Pace);
            var before = transform.position;
            float left = pace * dt;
            while (left > 0 && path.Count > 0)
            {
                var to = path.Peek() - transform.position;
                if (to.magnitude <= left) { left -= to.magnitude; transform.position = path.Dequeue(); continue; }
                transform.position += to.normalized * left;
                left = 0;
                to.y = 0;
                if (to.sqrMagnitude > 1e-4f)
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), TurnSpeed * dt);
            }
            RevolvingDoor.Pass(this, before, transform.position);
            if (entering && transform.position.z > OfficePaths.DoorZ)
            {
                entering = false;
                var game = GameManager.Instance;
                if (game != null && game.View != null) game.View.FollowInside(this);      // kamera dışarıdaysa onunla içeri girer
            }
            if (path.Count > 0) return;
            walking = false;
            if (task == Task.Leave) { Destroy(gameObject); return; }
            if (away) rig.Play(Random.value < 0.5f ? Move.Talk : Move.Idle); else Act(0.45f);
        }

        void Act(float fade)
        {
            if (!sits) rig.Play(task == Task.Stage ? Move.Talk : Move.Idle, fade);
            else if (task == Task.Work) rig.Play(Move.Type, fade);
            else if (task == Task.Meeting) rig.Play(Random.value < 0.5f ? Move.SitTalk : Move.Sit, fade);
            else rig.Play(Move.Sit, fade);
            timer = task == Task.Meeting ? Random.Range(2f, 5f) : Random.Range(8f, 20f);
        }

        // Masadaki küçük hayat: çoğunlukla çalış, arada arkana yaslan, bazen kahveye ya da tahtaya git
        void Live(float dt)
        {
            if ((timer -= dt) > 0) return;
            var game = GameManager.Instance;
            bool tired = game != null && game.State.Energy < 45;
            if (onBreak == null && Random.value < (task == Task.Wait || tired ? 0.45f : 0.2f))
            {
                onBreak = this; away = true;
                breakLeft = Random.Range(3f, 6f);
                bool coffee = game != null && game.State.HasCoffee;
                AddPath(transform.position, coffee ? OfficePaths.Coffee : OfficePaths.Board);
                walking = true;
                return;
            }
            bool quiet = Random.value < 0.7f;
            rig.Play(sits ? quiet ? Move.Sit : Move.SitTalk : quiet ? Move.Idle : Move.Talk, 0.4f);
            timer = Random.Range(2f, 4f);
            thinking = !thinking;
            if (!thinking) Act(0.4f);
        }
        bool thinking;

        void EndBreak() { away = false; thinking = false; if (onBreak == this) onBreak = null; }
        void OnDestroy() { if (onBreak == this) onBreak = null; }

        void LateUpdate()
        {
            if (task == Task.Meeting && !walking && delay <= 0 && (timer -= Time.deltaTime) <= 0) Act(0.4f); // sırayla konuşurlar
        }
    }

    /// <summary>Ofisin yürüyüş yolları. Oda içinde eşyaların etrafından geçen en kısa yol her seferinde yeniden bulunur.</summary>
    public static class OfficePaths
    {
        public static readonly Vector3 Street = new Vector3(5.7f, -0.21f, -10.7f);
        public const float DoorZ = -8.5f;                 // binanın ön cephesi, bunu geçen içeridedir
        public static readonly Vector3[] FromStreet = Join(RevolvingDoor.Arc(-75, 75), OfficeSpots.Walk[0], OfficeSpots.Walk[1], OfficeSpots.Walk[2], OfficeSpots.OfficeDoor);
        public static readonly Vector3[] ToStreet = Join(new[] { OfficeSpots.OfficeDoor, OfficeSpots.Walk[2], OfficeSpots.Walk[1], OfficeSpots.Walk[0] }, new List<Vector3>(RevolvingDoor.Arc(105, 255)).ToArray());
        public static readonly Vector3 Coffee = new Vector3(-3.35f, 0, 2.95f), Board = new Vector3(-0.95f, 0, 3.1f);

        static Vector3[] Join(IEnumerable<Vector3> first, params Vector3[] rest)
        {
            var all = new List<Vector3>(first);
            all.AddRange(rest);
            return all.ToArray();
        }

        // Oda 8 x 8 m, çeyrek metrelik kareler
        const int Size = 32;
        const float Step = 0.25f;
        static readonly bool[] blocked = new bool[Size * Size];
        static readonly float[] cost = new float[Size * Size];
        static readonly int[] back = new int[Size * Size];
        static readonly Queue<int> open = new Queue<int>();

        static Vector3 Center(int cell) => new Vector3((cell % Size + 0.5f) * Step - 4, 0, (cell / Size + 0.5f) * Step - 4);

        /// <summary>
        /// from'dan to'ya yol. İkisi de sandalye gibi dolu bir yer olabilir: en yakın boş kareden başlar, hedefe en çok yaklaşan karede biter.
        /// Son nokta tam hedeftir. Yol kapalıysa kişi son kısmı düz yürür, takılıp kalmaz.
        /// </summary>
        public static List<Vector3> Find(Vector3 from, Vector3 to)
        {
            for (int i = 0; i < blocked.Length; i++)
            {
                blocked[i] = Physics.CheckBox(Center(i) + Vector3.up * 0.5f, new Vector3(0.2f, 0.3f, 0.2f), Quaternion.identity, Physics.AllLayers, QueryTriggerInteraction.Ignore);
                cost[i] = float.MaxValue;
                back[i] = -1;
            }
            int start = Nearest(from, false);
            if (start < 0) return new List<Vector3> { to };

            cost[start] = 0;
            open.Clear();
            open.Enqueue(start);
            while (open.Count > 0)
            {
                int cell = open.Dequeue(), x = cell % Size, z = cell / Size;
                for (int dz = -1; dz <= 1; dz++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx, nz = z + dz;
                        if (nx < 0 || nz < 0 || nx >= Size || nz >= Size) continue;
                        int next = nz * Size + nx;
                        if (blocked[next] || blocked[z * Size + nx] || blocked[nz * Size + x]) continue;    // köşeden kesmesin
                        float c = cost[cell] + (dx != 0 && dz != 0 ? 1.414f : 1);
                        if (c >= cost[next] - 0.001f) continue;
                        cost[next] = c;
                        back[next] = cell;
                        open.Enqueue(next);
                    }
            }

            var cells = new List<Vector3>();
            for (int i = Nearest(to, true); i >= 0; i = back[i]) cells.Insert(0, Center(i));

            // Arası boş olan noktaları atla ki zikzak yürümesin
            var path = new List<Vector3> { cells[0] };
            for (int i = 0; i < cells.Count - 1;)
            {
                int far = cells.Count - 1;
                while (far > i + 1 && !IsClear(cells[i], cells[far])) far--;
                path.Add(cells[far]);
                i = far;
            }
            path.Add(to);
            return path;
        }

        static int Nearest(Vector3 p, bool reached)
        {
            int best = -1;
            float distance = float.MaxValue;
            for (int i = 0; i < blocked.Length; i++)
            {
                if (blocked[i] || reached && cost[i] == float.MaxValue) continue;
                var d = Center(i) - p;
                d.y = 0;
                if (d.sqrMagnitude >= distance) continue;
                distance = d.sqrMagnitude;
                best = i;
            }
            return best;
        }

        static bool IsClear(Vector3 a, Vector3 b)
        {
            int steps = Mathf.CeilToInt(Vector3.Distance(a, b) / (Step * 0.4f));
            for (int i = 0; i <= steps; i++)
            {
                var p = Vector3.Lerp(a, b, (float)i / steps);
                int x = Mathf.Clamp(Mathf.FloorToInt((p.x + 4) / Step), 0, Size - 1), z = Mathf.Clamp(Mathf.FloorToInt((p.z + 4) / Step), 0, Size - 1);
                if (blocked[z * Size + x]) return false;
            }
            return true;
        }
    }
}
